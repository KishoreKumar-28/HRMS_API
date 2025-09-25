using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using HRMS_Application.Interfaces.Attendance;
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

        private const string ModeWeb = "WEB_PORTAL";
        private const string PTCheckIn = "CHECK_IN";
        private const string PTCheckOut = "CHECK_OUT";
        private const string PTBreakOut = "BREAK_OUT";
        private const string PTBreakIn = "BREAK_IN";

        public AttendancePunchService(
            IAttendancePunchRepository repo,
            IOptionsSnapshot<AttendanceRulesOptions> rules,
            IAttendanceLocationRepository locationRepository)
        {
            _repo = repo;
            _rules = rules.Value;
            _locationRepository = locationRepository;
        }

        public Task<PunchResultDto> CheckInAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.CheckInAsync | User={uid}");
            return PunchAndProcessAsync(uid, PTCheckIn, dto, ct);
        }

        public Task<PunchResultDto> BreakOutAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.BreakOutAsync | User={uid}");
            return PunchAndProcessAsync(uid, PTBreakOut, dto, ct);
        }

        public Task<PunchResultDto> BreakInAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.BreakInAsync | User={uid}");
            return PunchAndProcessAsync(uid, PTBreakIn, dto, ct);
        }

        public Task<PunchResultDto> CheckOutAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.CheckOutAsync | User={uid}");
            return PunchAndProcessAsync(uid, PTCheckOut, dto, ct);
        }

        public async Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(int uid, DateOnly date, CancellationToken ct)
        {
            if (uid <= 0) throw new UnauthorizedAccessException("Invalid user.");
            AppLogger.Info($"AttendancePunchService.GetMyDayTimelineAsync | User={uid} Date={date}");
            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);
            return punches.Select(p => new PunchOutDto(
                p.PunchId, p.UserId, p.PunchDateTime,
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
            var modeId = await _repo.GetPunchModeIdByCodeAsync(ModeWeb, ct);

            var resolvedLocId = await ResolveAndValidateLocationAsync(dto.LocationId, dto.Latitude, dto.Longitude, ct);

            var entity = new AttendancePunch
            {
                UserId = uid,
                PunchDate = today,
                PunchDateTime = nowUtc,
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

            AppLogger.Info($"PunchAndProcessAsync completed | User={uid} PunchId={entity.PunchId}");

            return new PunchResultDto(
                new PunchOutDto(entity.PunchId, entity.UserId, entity.PunchDateTime, punchTypeCode, ModeWeb),
                summary
            );
        }

        private async Task ValidateFlowAsync(int uid, string typeCode, DateOnly date, CancellationToken ct)
        {
            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);

            bool hasIn = punches.Any(x => x.PunchType!.PunchTypeCode == PTCheckIn);
            bool hasOut = punches.Any(x => x.PunchType!.PunchTypeCode == PTCheckOut);
            bool openBreak = IsOpenBreak(punches);

            AppLogger.Info($"ValidateFlowAsync | User={uid} Type={typeCode} HasIn={hasIn} HasOut={hasOut} OpenBreak={openBreak}");

            switch (typeCode)
            {
                case PTCheckIn:
                    if (hasIn) throw new InvalidOperationException("Already checked in. Check out before another check-in.");
                    break;
                case PTBreakOut:
                    if (!hasIn) throw new InvalidOperationException("Break out not allowed before check-in.");
                    if (openBreak) throw new InvalidOperationException("Break already open. Do break-in first.");
                    break;
                case PTBreakIn:
                    if (!openBreak) throw new InvalidOperationException("No open break to close.");
                    break;
                case PTCheckOut:
                    if (!hasIn) throw new InvalidOperationException("Check-out not allowed before check-in.");
                    if (hasOut) throw new InvalidOperationException("Already checked out.");
                    if (openBreak) throw new InvalidOperationException("Close the open break before check-out.");
                    break;
            }
        }

        private static bool IsOpenBreak(IEnumerable<AttendancePunch> punches)
        {
            var outs = punches.Count(p => p.PunchType!.PunchTypeCode == PTBreakOut);
            var ins = punches.Count(p => p.PunchType!.PunchTypeCode == PTBreakIn);
            return outs > ins;
        }

        private async Task<DailySummaryDto> RecomputeDailyAsync(int uid, DateOnly date, CancellationToken ct)
        {
            AppLogger.Info($"RecomputeDailyAsync | User={uid} Date={date}");

            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);

            DateTime? checkIn = punches.Where(p => p.PunchType!.PunchTypeCode == PTCheckIn)
                                       .OrderBy(p => p.PunchDateTime)
                                       .Select(p => (DateTime?)p.PunchDateTime)
                                       .FirstOrDefault();

            DateTime? checkOut = punches.Where(p => p.PunchType!.PunchTypeCode == PTCheckOut)
                                        .OrderByDescending(p => p.PunchDateTime)
                                        .Select(p => (DateTime?)p.PunchDateTime)
                                        .FirstOrDefault();

            var breakPairs = new List<(DateTime start, DateTime end)>();
            DateTime? open = null;
            foreach (var p in punches.OrderBy(p => p.PunchDateTime))
            {
                var code = p.PunchType!.PunchTypeCode;
                if (code == PTBreakOut && open is null) open = p.PunchDateTime;
                else if (code == PTBreakIn && open is not null) { breakPairs.Add((open.Value, p.PunchDateTime)); open = null; }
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
                CreatedBy = uid
            };

            daily.CheckInTime = checkIn;
            daily.CheckOutTime = checkOut;
            daily.TotalHours = totalHours;
            daily.WorkingHours = workingHours;
            daily.BreakHours = breakHours;
            daily.AttendanceStatusId = statusId;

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

            var allLocations = await _locationRepository.ListAsync(true,null,ct);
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
                return _rules.StatusCodeMap["Absent"];

            var shift = await _repo.GetAssignedShiftAsync(uid, date, ct);

            var required = (shift is not null && shift.RequiredHours > 0m)
                ? shift.RequiredHours
                : _rules.DefaultRequiredHours;

            if (workingHours >= required)
                return _rules.StatusCodeMap["Present"];

            var grace = TimeSpan.FromMinutes(_rules.GraceMinutes);
            DateTime mid;

            if (shift is not null)
            {
                var start = Combine(date, shift.StartTime);
                var end = Combine(date, shift.EndTime);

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
                    return _rules.StatusCodeMap["FirstHalf"];

                if (checkIn.Value >= mid - grace)
                    return _rules.StatusCodeMap["SecondHalf"];
            }

            return _rules.StatusCodeMap["Absent"];
        }

        private static DateTime Combine(DateOnly d, TimeSpan t) =>
            new DateTime(d.Year, d.Month, d.Day, t.Hours, t.Minutes, t.Seconds, DateTimeKind.Utc);

    }
}
