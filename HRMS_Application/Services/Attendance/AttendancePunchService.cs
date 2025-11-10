using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.Extensions.Options;
using System.Net;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendancePunchService : IAttendancePunchService
    {
        private readonly IAttendancePunchRepository _repo;
        private readonly IAttendanceLocationRepository _locationRepository;
        private readonly AttendanceRulesOptions _rules;
        private readonly ICompOffService _compOffService;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly IUserManagement _userManagementService;

        public AttendancePunchService(
            IAttendancePunchRepository repo,
            IOptions<AttendanceRulesOptions> rules,
            IAttendanceLocationRepository locationRepository,
            ICompOffService compOffService, ILeavePolicyService leavePolicyService,
            IUserManagement userManagement)
        {
            _repo = repo;
            _rules = rules.Value;
            _locationRepository = locationRepository;
            _compOffService = compOffService;
            _leavePolicyService = leavePolicyService;
            _userManagementService = userManagement;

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

        public async Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(int userId, DateOnly d, CancellationToken ct)
        {
            if (userId <= 0) throw new UnauthorizedAccessException("Invalid user.");
            AppLogger.Info($"AttendancePunchService.GetMyDayTimelineAsync | User={userId} Date={d}");

            var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);

            List<AttendancePunch> punches;

            if (shift == null)
            {
                punches = await _repo.ListDayPunchesAsync(userId, d, null, null, null, ct);
                AppLogger.Info($"[Timeline] No shift assigned | Using fallback simple punch listing for User={userId} Date={d}");
            }
            else
            {
                bool crossMidnight = shift.CrossMidnight;
                var shiftStart = shift.StartTime;
                var shiftEnd = shift.EndTime;
                const int toleranceHours = 2;

                var shiftStartTimeOnly = TimeOnly.FromTimeSpan(shiftStart);
                var shiftEndTimeOnly = TimeOnly.FromTimeSpan(shiftEnd);

                punches = await _repo.ListDayPunchesAsync(userId, d, crossMidnight, shiftStartTimeOnly, shiftEndTimeOnly, ct);

                var cutoff = crossMidnight
                    ? ToUtc(d.AddDays(1).ToDateTime(shiftEndTimeOnly).AddHours(toleranceHours))
                    : ToUtc(d.ToDateTime(shiftEndTimeOnly).AddHours(toleranceHours));

                punches = punches.Where(p => p.PunchDateTime <= cutoff).ToList();
            }

            if (punches == null || punches.Count == 0)
            {
                AppLogger.Info($"[Timeline] No punches found | User={userId} | Date={d}");
                return Array.Empty<PunchOutDto>();
            }

            return punches.Select(p => new PunchOutDto(
                p.PunchId, p.UserId, ToUtc(p.PunchDateTime),
                p.PunchType!.PunchTypeCode, p.PunchMode!.PunchModeCode
            )).ToList();
        }
        public async Task<bool> RecalculateAttendanceAsync(int userId, DateOnly fromDate, DateOnly toDate, CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            if (fromDate > toDate)
                throw new ArgumentException("FromDate cannot be later than ToDate.");

            AppLogger.Info($"[Recalc] Starting attendance recalculation | User={userId} | Range={fromDate}→{toDate}");

            for (var d = fromDate; d <= toDate; d = d.AddDays(1))
            {
                // Get assigned shift
                var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
                bool crossMidnight = shift?.CrossMidnight ?? false;
                var shiftStart = shift?.StartTime ?? TimeSpan.Zero;
                var shiftEnd = shift?.EndTime ?? new TimeSpan(23, 59, 0);

                var shiftStartTimeOnly = TimeOnly.FromTimeSpan(shiftStart);
                var shiftEndTimeOnly = TimeOnly.FromTimeSpan(shiftEnd);

                // Get punches with shift context
                var punches = await _repo.ListDayPunchesAsync(userId, d, crossMidnight, shiftStartTimeOnly, shiftEndTimeOnly, ct);

                if (punches == null || punches.Count == 0)
                {
                    var absent = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                    {
                        UserId = userId,
                        AttendanceDate = d,
                        CreatedBy = userId,
                        IsActive = true
                    };

                    var attStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
                    absent.AttendanceStatusId = attStatusId;
                    absent.TotalHours = 0;
                    absent.WorkingHours = 0;
                    absent.BreakHours = 0;

                    await _repo.UpsertDailyAsync(absent, ct);
                    AppLogger.Info($"[Recalc] Absent | User={userId} | Date={d}");
                    continue;
                }

                // Identify Check-In & Check-Out
                DateTime? checkIn = punches
                    .Where(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn)
                    .OrderBy(p => p.PunchDateTime)
                    .Select(p => (DateTime?)ToUtc(p.PunchDateTime))
                    .FirstOrDefault();

                DateTime? checkOut = punches
                    .Where(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckOut)
                    .OrderByDescending(p => p.PunchDateTime)
                    .Select(p => (DateTime?)ToUtc(p.PunchDateTime))
                    .FirstOrDefault();

                if (!checkIn.HasValue || !checkOut.HasValue)
                {
                    AppLogger.Warn($"[Recalc] Incomplete punches | User={userId} | Date={d}");
                    continue;
                }

                // Calculate total & break minutes
                var breakPairs = new List<(DateTime start, DateTime end)>();
                DateTime? openBreak = null;
                foreach (var p in punches.OrderBy(p => p.PunchDateTime))
                {
                    var code = p.PunchType!.PunchTypeCode;
                    if (code == AttendanceConstants.PTBreakOut && openBreak is null)
                        openBreak = ToUtc(p.PunchDateTime);
                    else if (code == AttendanceConstants.PTBreakIn && openBreak is not null)
                    {
                        breakPairs.Add((openBreak.Value, ToUtc(p.PunchDateTime)));
                        openBreak = null;
                    }
                }

                var breakMinutes = (decimal)breakPairs.Sum(b => (b.end - b.start).TotalMinutes);
                var totalMinutes = (decimal)(checkOut.Value - checkIn.Value).TotalMinutes;
                var workMinutes = totalMinutes - breakMinutes;

                var workingHours = ConvertMinutesToHHmm(workMinutes);
                var totalHours = ConvertMinutesToHHmm(totalMinutes);

                var policyConfig = await _repo.GetPolicyConfigForUserOnDateAsync(userId, d, ct);
                string statusCode;

                if (shift == null)
                {
                    statusCode = AttendanceConstants.Absent;
                }
                else
                {
                    var requiredHours = shift.RequiredHours > 0
                        ? shift.RequiredHours
                        : (await _repo.GetRequiredHoursFromPolicyOnDateAsync(userId, d, ct)) ?? _rules.DefaultRequiredHours;

                    var graceHrs = (policyConfig?.GracePeriodMinutes ?? _rules.GraceMinutes) / 60m;
                    var effectiveRequired = requiredHours - graceHrs;

                    statusCode =
                        workingHours >= effectiveRequired ? AttendanceConstants.Present :
                        workingHours >= (effectiveRequired / 2) ? AttendanceConstants.HalfDay :
                        AttendanceConstants.Absent;
                }

                var statusId = await _repo.GetStatusIdByCodeAsync(statusCode, ct);

                var dailyRec = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                {
                    UserId = userId,
                    AttendanceDate = d,
                    CreatedBy = userId,
                    IsActive = true
                };

                dailyRec.CheckInTime = checkIn;
                dailyRec.CheckOutTime = checkOut;
                dailyRec.TotalHours = totalHours;
                dailyRec.WorkingHours = workingHours;
                dailyRec.BreakHours = ConvertMinutesToHHmm(breakMinutes);
                dailyRec.AttendanceStatusId = statusId;

                await _repo.UpsertDailyAsync(dailyRec, ct);
                AppLogger.Info($"[Recalc] Updated | User={userId} | Date={d} | WorkHr={workingHours} | Status={statusCode}");
            }

            AppLogger.Info($"[Recalc] Completed attendance recalculation | User={userId}");
            return true;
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

            // --- Mandatory Latitude/Longitude ---
            if (punchTypeCode == AttendanceConstants.PTCheckIn || punchTypeCode == AttendanceConstants.PTCheckOut)
            {
                if (dto.Latitude is null || dto.Longitude is null)
                    throw new InvalidOperationException("Latitude and Longitude are mandatory for Check-In and Check-Out.");
            }

            // --- Location and WFH Validation ---
            int? resolvedLocId = null;
            bool isWithinLocation = false;

            if (dto.Latitude.HasValue && dto.Longitude.HasValue)
            {
                var allLocations = await _locationRepository.ListAsync(true, null, ct);
                foreach (var loc in allLocations.Where(l => l.IsGeoFencingEnabled && l.Latitude != null && l.Longitude != null))
                {
                    var distanceMeters = HaversineMeters(
                        (double)dto.Latitude.Value, (double)dto.Longitude.Value,
                        (double)loc.Latitude!.Value, (double)loc.Longitude!.Value);

                    if (distanceMeters <= (double)loc.RadiusMeters)
                    {
                        isWithinLocation = true;
                        resolvedLocId = loc.LocationId;
                        break;
                    }
                }

                if (!isWithinLocation)
                {
                    bool hasWfh = await _repo.HasApprovedWfhAsync(uid, today, ct);
                    if (!hasWfh)
                        throw new InvalidOperationException("You are outside the attendance location. WFH approval required for Check-In/Check-Out.");

                    AppLogger.Info($"WFH approved — outside punch allowed for User={uid} on {today}");
                }
            }
            else
            {
                throw new InvalidOperationException("Geo-coordinates missing for Check-In/Check-Out.");
            }


            // --- Flow validation (sequence rules) ---
            await ValidateFlowAsync(uid, punchTypeCode, today, ct);

            // --- Get user policy + shift configuration ---
            var shift = await _repo.GetShiftForDateAsync(uid, today, ct);
            var policyConfig = await _repo.GetPolicyConfigForUserOnDateAsync(uid, today, ct);
            var leaveType = await _repo.GetHalfDayLeaveTypeAsync(uid, today, ct);

            // --- Policy + Shift strictness validation ---
            if (shift is not null && policyConfig is not null)
            {
                var now = DateTime.UtcNow;
                var currentTimeDec = now.Hour + (now.Minute / 60m);

                // --- Late Check-In ---
                if (punchTypeCode == AttendanceConstants.PTCheckIn)
                {
                    var allowedLatest = shift.StartTime + (policyConfig.MaxLateAllowedMinutes / 60m);

                    if (currentTimeDec > allowedLatest)
                    {
                        if (policyConfig.EnforceLateCheckinStrictly)
                        {
                            if (!string.Equals(leaveType, AttendanceConstants.FirstHalf, StringComparison.OrdinalIgnoreCase))
                            {
                                AppLogger.Warn($"[Strict] Late check-in blocked | User={uid} | Current={currentTimeDec:F2} > Allowed={allowedLatest:F2}");
                                throw new InvalidOperationException("Late check-in beyond allowed window. Apply first-half leave or permission.");
                            }
                            else
                            {
                                AppLogger.Info($"User={uid} has FirstHalf leave. Late check-in allowed.");
                            }
                        }
                        else
                        {
                            AppLogger.Warn($"[Non-Strict] Late check-in recorded | User={uid} | Current={currentTimeDec:F2} > Allowed={allowedLatest:F2}");
                        }
                    }
                }

                // --- Early Check-Out ---
                if (punchTypeCode == AttendanceConstants.PTCheckOut)
                {
                    var allowedEarliest = shift.EndTime - (policyConfig.EarlyGoingAllowedMinutes / 60m);

                    if (currentTimeDec < allowedEarliest)
                    {
                        if (policyConfig.EnforceEarlyCheckoutStrictly)
                        {
                            if (!string.Equals(leaveType, AttendanceConstants.SecondHalf, StringComparison.OrdinalIgnoreCase))
                            {
                                AppLogger.Warn($"[Strict] Early checkout blocked | User={uid} | Current={currentTimeDec:F2} < Allowed={allowedEarliest:F2}");
                                throw new InvalidOperationException("Early checkout before allowed window. Apply second-half leave or permission.");
                            }
                            else
                            {
                                AppLogger.Info($"User={uid} has SecondHalf leave. Early checkout allowed.");
                            }
                        }
                        else
                        {
                            AppLogger.Warn($"[Non-Strict] Early checkout recorded | User={uid} | Current={currentTimeDec:F2} < Allowed={allowedEarliest:F2}");
                        }
                    }
                }
            }

            // --- Resolve location and save punch ---
            var typeId = await _repo.GetPunchTypeIdByCodeAsync(punchTypeCode, ct);
            var modeId = await _repo.GetPunchModeIdByCodeAsync(AttendanceConstants.ModeWeb, ct);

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

            // --- Recompute daily totals ---
            var summary = await RecomputeDailyAsync(uid, today, ct);

            // --- CompOff logic after checkout ---
            if (punchTypeCode == AttendanceConstants.PTCheckOut)
            {
                var daily = await _repo.GetDailyAsync(uid, today, ct);
                var isHoliday = await _repo.IsHolidayAsync(uid, today, ct);
                var isWeeklyOff = await _repo.IsWeeklyOffAsync(uid, today, ct);

                if ((isHoliday || isWeeklyOff) && daily?.WorkingHours is not null)
                {
                    var policyHours = policyConfig?.MinWorkingHours ?? _rules.DefaultRequiredHours;
                    if (shift == null)
                    {
                        AppLogger.Info($"[CompOff] Skipped — No shift assigned for User={uid} on {today}");
                        return new PunchResultDto(
                            new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime),
                                punchTypeCode, AttendanceConstants.ModeWeb),
                            summary);
                    }

                    if (daily.CheckInTime == null || daily.CheckOutTime == null)
                    {
                        AppLogger.Warn($"[CompOff] Skipped — Missing check-in/out for User={uid} on {today}");
                        return new PunchResultDto(
                            new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime),
                                punchTypeCode, AttendanceConstants.ModeWeb),
                            summary);
                    }

                    decimal checkInDec = daily.CheckInTime.Value.Hour + daily.CheckInTime.Value.Minute / 60m;
                    decimal checkOutDec = daily.CheckOutTime.Value.Hour + daily.CheckOutTime.Value.Minute / 60m;
                    decimal shiftStart = shift.StartTime;
                    decimal shiftEnd = shift.EndTime;
                    decimal graceHours = Math.Round((decimal)_rules.GraceMinutes / 60m, 2);

                    if (shift.CrossMidnight || shiftEnd <= shiftStart)
                        shiftEnd += 24;
                    if (checkOutDec < checkInDec)
                        checkOutDec += 24;

                    bool withinShift = (checkInDec >= (shiftStart - graceHours)) &&
                                       (checkOutDec <= (shiftEnd + graceHours));

                    if (!withinShift)
                    {
                        AppLogger.Warn($"[CompOff] Skipped — Out of shift range | User={uid}");
                        return new PunchResultDto(
                            new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime),
                                punchTypeCode, AttendanceConstants.ModeWeb),
                            summary);
                    }

                    decimal shiftRequired = shift.MinHours > 0 ? shift.MinHours : 0m;
                    decimal requiredHours = Math.Max(policyHours, shiftRequired);

                    // Fetch employee details using UserId from compOff
                    IEnumerable<UserDto>? employeeList = (IEnumerable<UserDto>?)await _userManagementService.GetUserListAsync(userId: entity.UserId);
                    UserDto? employee = employeeList.FirstOrDefault() ?? throw new Exception("Employee not found.");

                    IEnumerable<LeavePolicyDto>? leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(companyId: employee.CompanyId, branchId: employee.BranchId, empTypeId: employee.EmpTypeId ?? 0);
                    LeavePolicyDto? leavePolicy = leavePolicies?.FirstOrDefault(lp => lp.LeaveShortCode == LeaveConstants.LeaveTypeCodeCompOff) ?? new();

                    if (daily.WorkingHours.Value >= requiredHours && leavePolicy.LeavePolicyId != 0)
                    {
                        await _compOffService.CreateAsync(uid, today, daily.WorkingHours.Value, requiredHours, ct);
                        AppLogger.Info($"[CompOff] Auto-created pending Comp-Off | User={uid} | Date={today} | Worked={daily.WorkingHours} hrs");
                    }
                    else
                    {
                        AppLogger.Info($"[CompOff] Not eligible or policy not defined for this employee | Worked={daily.WorkingHours} hrs < {requiredHours} hrs");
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
            var punches = await _repo.ListDayPunchesAsync(uid, date, null, null, null, ct);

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

            var punches = await _repo.ListDayPunchesAsync(uid, date, null, null, null, ct);

            // --- Identify first check-in and last check-out ---
            DateTime? checkIn = punches
                .Where(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn)
                .OrderBy(p => p.PunchDateTime)
                .Select(p => (DateTime?)ToUtc(p.PunchDateTime))
                .FirstOrDefault();

            DateTime? checkOut = punches
                .Where(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckOut)
                .OrderByDescending(p => p.PunchDateTime)
                .Select(p => (DateTime?)ToUtc(p.PunchDateTime))
                .FirstOrDefault();

            // --- Calculate total break minutes ---
            var breakPairs = new List<(DateTime start, DateTime end)>();
            DateTime? openBreak = null;
            foreach (var p in punches.OrderBy(p => p.PunchDateTime))
            {
                var code = p.PunchType!.PunchTypeCode;
                if (code == AttendanceConstants.PTBreakOut && openBreak is null)
                    openBreak = ToUtc(p.PunchDateTime);
                else if (code == AttendanceConstants.PTBreakIn && openBreak is not null)
                {
                    breakPairs.Add((openBreak.Value, ToUtc(p.PunchDateTime)));
                    openBreak = null;
                }
            }

            var breakMinutes = (decimal)breakPairs.Sum(b => (b.end - b.start).TotalMinutes);

            decimal? totalHours = null;
            decimal? workingHours = null;

            if (checkIn.HasValue && checkOut.HasValue)
            {
                // Handle cross-midnight
                var end = checkOut.Value;
                if (end < checkIn.Value)
                    end = end.AddDays(1);

                var totalMinutes = (decimal)(end - checkIn.Value).TotalMinutes;
                var workMinutes = totalMinutes - breakMinutes;

                totalHours = ConvertMinutesToHHmm(totalMinutes);
                workingHours = ConvertMinutesToHHmm(workMinutes);

                AppLogger.Info($"[DailyHours] User={uid} | IN={checkIn} | OUT={checkOut} | TotalMin={totalMinutes} | BreakMin={breakMinutes} | Work(HH.mm)={workingHours}");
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
            daily.BreakHours = ConvertMinutesToHHmm(breakMinutes);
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

            // Pull policy that’s valid on this date
            var policyMin = await _repo.GetRequiredHoursFromPolicyOnDateAsync(uid, date, ct);
            var required = (shift is not null && shift.RequiredHours > 0m)
                ? shift.RequiredHours
                : (policyMin ?? _rules.DefaultRequiredHours);

            if (workingHours >= required)
                return AttendanceConstants.Present;

            // Half-day logic (still grace aware)
            var policyCfg = await _repo.GetPolicyConfigForUserOnDateAsync(uid, date, ct);
            var grace = TimeSpan.FromMinutes(policyCfg?.GracePeriodMinutes ?? _rules.GraceMinutes);

            DateTime mid;
            if (shift is not null)
            {
                var start = ToUtc(Combine(date, shift.StartTime));
                var end = ToUtc(Combine(date, shift.EndTime));
                if (shift.CrossMidnight || end <= start) end = end.AddDays(1);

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
                if (checkOut.Value <= mid + grace) return AttendanceConstants.FirstHalf;
                if (checkIn.Value >= mid - grace) return AttendanceConstants.SecondHalf;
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
        /// <summary>
        /// Converts total minutes to HH.mm clock-style decimal (e.g., 7h30m → 7.30).
        /// </summary>
        private static decimal ConvertMinutesToHHmm(decimal totalMinutes)
        {
            if (totalMinutes <= 0)
                return 0m;

            int hours = (int)(totalMinutes / 60);
            int minutes = (int)(totalMinutes % 60);

            // Convert minutes into 2-digit clock-style fraction (e.g. 30 -> .30)
            decimal formatted = hours + (minutes / 100m);
            return Math.Round(formatted, 2, MidpointRounding.AwayFromZero);
        }

    }
}
