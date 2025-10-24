using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.Extensions.Options;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendancePunchService : IAttendancePunchService
    {
        private readonly IAttendancePunchRepository _repo;
        private readonly IAttendanceLocationRepository _locationRepository;
        private readonly AttendanceRulesOptions _rules;
        private readonly ICompOffService _compOffService;

        public AttendancePunchService(
            IAttendancePunchRepository repo,
            IOptions<AttendanceRulesOptions> rules,
            IAttendanceLocationRepository locationRepository,
            ICompOffService compOffService)
        {
            _repo = repo;
            _rules = rules.Value;
            _locationRepository = locationRepository;
            _compOffService = compOffService;
        }

        public Task<PunchResultDto> CheckInAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.CheckInAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTCheckIn, dto, ct);
        }

        public Task<PunchResultDto> BreakOutAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.BreakOutAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTBreakOut, dto, ct);
        }

        public Task<PunchResultDto> BreakInAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.BreakInAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTBreakIn, dto, ct);
        }

        public Task<PunchResultDto> CheckOutAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.CheckOutAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTCheckOut, dto, ct);
        }

        public async Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(int uid, DateOnly date, CancellationToken ct)
        {
            if (uid <= 0) throw new UnauthorizedAccessException("Invalid user.");
            AppLogger.Info($"AttendancePunchService.GetMyDayTimelineAsync | User={uid} Date={date}");
            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);
            return punches.Select(p => new PunchOutDto(
                p.PunchId, p.UserId, ToUtc(p.PunchDateTime),
                p.PunchType!.PunchTypeCode, p.PunchMode!.PunchModeCode
            )).ToList();
        }

        // ---- helpers ----
        private async Task<PunchResultDto> PunchAndProcessAsync(int uid, string punchTypeCode, PunchRequestDto dto, CancellationToken ct)
        {
            if (uid <= 0) throw new UnauthorizedAccessException("Invalid user.");
            if (dto is null) throw new ArgumentNullException(nameof(dto));

            AppLogger.Info($"PunchAndProcessAsync started | User={uid} Type={punchTypeCode}");

            if (dto.Latitude is not null && (dto.Latitude < -90m || dto.Latitude > 90m))
                throw new ArgumentException("Latitude must be between -90 and 90.");
            if (dto.Longitude is not null && (dto.Longitude < -180m || dto.Longitude > 180m))
                throw new ArgumentException("Longitude must be between -180 and 180.");
            if (!string.IsNullOrWhiteSpace(dto.IpAddress) && !IPAddress.TryParse(dto.IpAddress, out _))
                throw new ArgumentException("IpAddress is invalid.");

            var nowUtc = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(nowUtc);

            await ValidateFlowAsync(uid, punchTypeCode, today, ct);

            var typeId = await _repo.GetPunchTypeIdByCodeAsync(punchTypeCode, ct);
            var modeId = await _repo.GetPunchModeIdByCodeAsync(AttendanceConstants.ModeWeb, ct);

            var resolvedLocId = await ResolveAndValidateLocationAsync(dto.LocationId, dto.Latitude, dto.Longitude, ct);

            var entity = new AttendancePunch
            {
                UserId = uid,
                PunchDate = today,
                PunchDateTime = ToUtc(nowUtc),
                PunchTypeId = typeId,
                PunchModeId = modeId,
                LocationId = resolvedLocId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Ipaddress = string.IsNullOrWhiteSpace(dto.IpAddress) ? null : IPAddress.Parse(dto.IpAddress),
                IsProcessed = false,
                IsActive = true,
                CreatedBy = uid
            };

            entity = await _repo.InsertPunchAsync(entity, ct);

            var summary = await RecomputeDailyAsync(uid, today, ct);
            if (punchTypeCode == AttendanceConstants.PTCheckOut)
            {
                var daily = await _repo.GetDailyAsync(uid, today, ct);

                var isHoliday = await _repo.IsHolidayAsync(uid, today, ct);
                var isWeeklyOff = await _repo.IsWeeklyOffAsync(uid, today, ct);

                if ((isHoliday || isWeeklyOff) && daily?.WorkingHours is not null)
                {
                    var policyHours = await _repo.GetRequiredHoursFromPolicyAsync(uid, ct);
                    var shift = await _repo.GetShiftForDateAsync(uid, today, ct);

                    if (shift == null)
                    {
                        AppLogger.Info($"[CompOff] Skipped — No shift assigned for User={uid} on {today}");
                        return new PunchResultDto(
                            new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime),
                                punchTypeCode, AttendanceConstants.ModeWeb),
                            await RecomputeDailyAsync(uid, today, ct));
                    }

                    if (daily.CheckInTime == null || daily.CheckOutTime == null)
                    {
                        AppLogger.Warn($"[CompOff] Skipped — Missing check-in/out for User={uid} on {today}");
                        return new PunchResultDto(
                            new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime),
                                punchTypeCode, AttendanceConstants.ModeWeb),
                            await RecomputeDailyAsync(uid, today, ct));
                    }

                    // Convert actual check-in/out times to decimal for comparison (HH.mm)
                    decimal checkInDec = daily.CheckInTime.Value.Hour + daily.CheckInTime.Value.Minute / 60m;
                    decimal checkOutDec = daily.CheckOutTime.Value.Hour + daily.CheckOutTime.Value.Minute / 60m;

                    // Define grace in hours
                    decimal graceHours = Math.Round((decimal)_rules.GraceMinutes / 60m, 2);

                    // Shift decimal range
                    decimal shiftStart = shift.StartTime; // e.g. 9.5 for 9:30
                    decimal shiftEnd = shift.EndTime;     // e.g. 18.0 for 6 PM

                    if (shift.CrossMidnight || shiftEnd <= shiftStart)
                        shiftEnd += 24; // handle overnight shifts (e.g., 22:00–06:00)

                    // Adjust check-out if crosses midnight
                    if (checkOutDec < checkInDec)
                        checkOutDec += 24;

                    // Compare within grace window
                    bool withinShift =
                        (checkInDec >= (shiftStart - graceHours)) &&
                        (checkOutDec <= (shiftEnd + graceHours));

                    if (!withinShift)
                    {
                        AppLogger.Warn($"[CompOff] Skipped — CheckIn/Out outside shift range | User={uid} | " +
                                       $"Shift={shiftStart:F2}-{shiftEnd:F2} | Actual={checkInDec:F2}-{checkOutDec:F2} | " +
                                       $"Grace={_rules.GraceMinutes} mins");
                        return new PunchResultDto(
                            new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime),
                                punchTypeCode, AttendanceConstants.ModeWeb),
                            await RecomputeDailyAsync(uid, today, ct));
                    }

                    decimal shiftRequiredHours = shift.MinHours > 0 ? shift.MinHours : 0m;
                    decimal policyRequiredHours = policyHours ?? (_rules.DefaultRequiredHours > 0 ? _rules.DefaultRequiredHours : 4m);
                    decimal minRequiredHours = Math.Max(policyRequiredHours, shiftRequiredHours);

                    AppLogger.Info($"[CompOff] Validation | User={uid} | PolicyReq={policyRequiredHours} | ShiftReq={shiftRequiredHours} | FinalReq={minRequiredHours}");

                    if (daily.WorkingHours.Value >= minRequiredHours)
                    {
                        await _compOffService.CreateAsync(uid, today, daily.WorkingHours.Value, minRequiredHours, ct);
                        AppLogger.Info($"[CompOff] Auto-created pending Comp-Off | User={uid} | Date={today} | Worked={daily.WorkingHours} hrs");
                    }
                    else
                    {
                        AppLogger.Info($"[CompOff] Not eligible (worked {daily.WorkingHours} hrs < {minRequiredHours}) | User={uid} | Date={today}");
                    }
                }
            }


            AppLogger.Info($"PunchAndProcessAsync completed | User={uid} PunchId={entity.PunchId}");

            return new PunchResultDto(
                new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime), punchTypeCode, AttendanceConstants.ModeWeb),
                summary
            );
        }

        private async Task ValidateFlowAsync(int uid, string typeCode, DateOnly date, CancellationToken ct)
        {
            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);

            bool hasIn = punches.Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn);
            bool hasOut = punches.Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckOut);
            bool openBreak = IsOpenBreak(punches);

            AppLogger.Info($"ValidateFlowAsync | User={uid} Type={typeCode} HasIn={hasIn} HasOut={hasOut} OpenBreak={openBreak}");

            switch (typeCode)
            {
                case AttendanceConstants.PTCheckIn:
                    if (hasIn) throw new InvalidOperationException("Already checked in. Check out before another check-in.");
                    break;
                case AttendanceConstants.PTCheckOut:
                    {
                        if (!hasIn)
                            throw new InvalidOperationException("Check-out not allowed before check-in.");

                        if (openBreak)
                            throw new InvalidOperationException("Close the open break before check-out.");

                        var shift = await _repo.GetAssignedShiftAsync(uid, date, ct);
                        if (shift is not null && shift.CrossMidnight)
                        {
                            var today = DateOnly.FromDateTime(DateTime.UtcNow);
                            if (today != date && today != date.AddDays(1))
                                throw new InvalidOperationException("Night shift checkout must happen on same or next day.");
                        }
                        else
                        {
                            var today = DateOnly.FromDateTime(DateTime.UtcNow);
                            if (today != date)
                                throw new InvalidOperationException("Day shift checkout must happen on the same day.");
                        }

                        break;
                    }
                case AttendanceConstants.PTBreakIn:
                    if (!openBreak) throw new InvalidOperationException("No open break to close.");
                    break;
                case AttendanceConstants.PTBreakOut:
                    if (!hasIn) throw new InvalidOperationException("Break-out not allowed before check-in.");
                    if (hasOut) throw new InvalidOperationException("Already checked out.");
                    if (openBreak) throw new InvalidOperationException("Close the open break before new break-out.");
                    break;
            }
        }

        private static bool IsOpenBreak(IEnumerable<AttendancePunch> punches)
        {
            var outs = punches.Count(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTBreakOut);
            var ins = punches.Count(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTBreakIn);
            return outs > ins;
        }

        private async Task<DailySummaryDto> RecomputeDailyAsync(int uid, DateOnly date, CancellationToken ct)
        {
            AppLogger.Info($"RecomputeDailyAsync | User={uid} Date={date}");

            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);

            DateTime? checkIn = punches.Where(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn)
                                       .OrderBy(p => p.PunchDateTime)
                                       .Select(p => (DateTime?)ToUtc(p.PunchDateTime))
                                       .FirstOrDefault();

            DateTime? checkOut = punches.Where(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckOut)
                                        .OrderByDescending(p => p.PunchDateTime)
                                        .Select(p => (DateTime?)ToUtc(p.PunchDateTime))
                                        .FirstOrDefault();

            var breakPairs = new List<(DateTime start, DateTime end)>();
            DateTime? open = null;
            foreach (var p in punches.OrderBy(p => p.PunchDateTime))
            {
                var code = p.PunchType!.PunchTypeCode;
                if (code == AttendanceConstants.PTBreakOut && open is null) open = ToUtc(p.PunchDateTime);
                else if (code == AttendanceConstants.PTBreakIn && open is not null)
                {
                    breakPairs.Add((open.Value, ToUtc(p.PunchDateTime)));
                    open = null;
                }
            }
            var breakHours = Math.Round((decimal)breakPairs.Sum(b => (b.end - b.start).TotalMinutes) / 60m, 2);

            decimal? totalHours = null;
            decimal? workingHours = null;
            if (checkIn.HasValue && checkOut.HasValue && checkOut > checkIn)
            {
                totalHours = Math.Round((decimal)(checkOut.Value - checkIn.Value).TotalHours, 2);
                workingHours = Math.Round(totalHours.Value - breakHours, 2);
            }

            var statusCode = await DetermineStatusCodeAsync(uid, date, checkIn, checkOut, workingHours, ct);
            var statusId = await _repo.GetStatusIdByCodeAsync(statusCode, ct);

            var daily = await _repo.GetDailyAsync(uid, date, ct) ?? new DailyAttendance
            {
                UserId = uid,
                AttendanceDate = date,
                CreatedBy = uid,
                IsActive = true
            };

            daily.CheckInTime = checkIn.HasValue ? ToUtc(checkIn.Value) : null;
            daily.CheckOutTime = checkOut.HasValue ? ToUtc(checkOut.Value) : null;
            daily.TotalHours = totalHours;
            daily.WorkingHours = workingHours;
            daily.BreakHours = breakHours;
            daily.AttendanceStatusId = statusId;
            daily.IsActive = true;

            await _repo.UpsertDailyAsync(daily, ct);

            return new DailySummaryDto(
                date,
                daily.CheckInTime,
                daily.CheckOutTime,
                daily.TotalHours,
                daily.WorkingHours,
                daily.BreakHours,
                daily.AttendanceStatusId
            );
        }

        private async Task<int?> ResolveAndValidateLocationAsync(
            int? locationId, decimal? lat, decimal? lon, CancellationToken ct)
        {
            if (locationId is not null)
            {
                var loc = await _repo.GetLocationAsync(locationId.Value, ct);
                if (loc is null) throw new InvalidOperationException("Location not found or inactive.");

                if (loc.IsGeoFencingEnabled)
                {
                    if (lat is null || lon is null)
                        throw new InvalidOperationException("Latitude/Longitude are required for geo-fenced locations.");

                    var distanceMeters = HaversineMeters(
                        (double)lat.Value, (double)lon.Value,
                        (double)loc.Latitude!.Value, (double)loc.Longitude!.Value);

                    if (distanceMeters > (double)loc.RadiusMeters)
                        throw new InvalidOperationException("Outside the allowed geo-fence radius.");
                }

                return loc.LocationId;
            }

            if (lat is null || lon is null)
                return null;

            var allLocations = await _locationRepository.ListAsync(true, null, ct);
            foreach (var loc in allLocations.Where(l => l.IsGeoFencingEnabled && l.Latitude != null && l.Longitude != null))
            {
                var distanceMeters = HaversineMeters(
                    (double)lat.Value, (double)lon.Value,
                    (double)loc.Latitude!.Value, (double)loc.Longitude!.Value);

                if (distanceMeters <= (double)loc.RadiusMeters)
                {
                    AppLogger.Info($"Auto-resolved LocationId={loc.LocationId} for punch at {lat},{lon}");
                    return loc.LocationId;
                }
            }

            throw new InvalidOperationException("No valid attendance location found for given coordinates.");
        }

        // helper
        private static double HaversineMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371000.0; // meters
            static double ToRad(double d) => d * Math.PI / 180.0;

            var dLat = ToRad(lat2 - lat1);
            var dLon = ToRad(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                    + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
                    * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private async Task<string> DetermineStatusCodeAsync(
            int uid, DateOnly date,
            DateTime? checkIn, DateTime? checkOut, decimal? workingHours,
            CancellationToken ct)
        {
            if (!checkIn.HasValue || !checkOut.HasValue || workingHours is null || workingHours <= 0m)
                return AttendanceConstants.Absent;

            var shift = await _repo.GetAssignedShiftAsync(uid, date, ct);

            var required = (shift is not null && shift.RequiredHours > 0m)
                ? shift.RequiredHours
                : _rules.DefaultRequiredHours;

            if (workingHours >= required)
                return AttendanceConstants.Present;

            var grace = TimeSpan.FromMinutes(_rules.GraceMinutes);
            DateTime mid;

            if (shift is not null)
            {
                var start = ToUtc(Combine(date, shift.StartTime));
                var end = ToUtc(Combine(date, shift.EndTime));

                if (shift.CrossMidnight || end <= start)
                    end = end.AddDays(1);

                var dur = end - start;
                mid = start + TimeSpan.FromTicks(dur.Ticks / 2);
            }
            else
            {
                var dur = checkOut.Value - checkIn.Value;
                mid = checkIn.Value + TimeSpan.FromTicks(dur.Ticks / 2);
            }

            if (workingHours >= Math.Max(1m, _rules.MinHalfDayHours))
            {
                if (checkOut.Value <= mid + grace)
                    return AttendanceConstants.FirstHalf;

                if (checkIn.Value >= mid - grace)
                    return AttendanceConstants.SecondHalf;
            }

            return AttendanceConstants.Absent;
        }

        private static DateTime Combine(DateOnly d, TimeSpan t) =>
            DateTime.SpecifyKind(new DateTime(d.Year, d.Month, d.Day, t.Hours, t.Minutes, t.Seconds), DateTimeKind.Utc);
        private static DateTime ToUtc(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Utc) return dt;
            if (dt.Kind == DateTimeKind.Unspecified) return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
            return dt.ToUniversalTime();
        }
    }
}
