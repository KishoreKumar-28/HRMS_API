using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Helpers;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Biometric;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Services.Biometric;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp.Drawing;
using System.Net;

namespace HRMS_Application.Services.Attendance
{
    /// <inheritdoc />
    public sealed class AttendancePunchService : IAttendancePunchService
    {
        private readonly IAttendancePunchRepository _repo;
        private readonly IAttendanceLocationRepository _locationRepository;
        private readonly AttendanceRulesOptions _rules;
        private readonly ICompOffRepository _compOffRepository;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly IUserManagement _userManagementService;
        private readonly IBiometricRepository _biometricRepository;

        public AttendancePunchService(
            IAttendancePunchRepository repo,
            IOptions<AttendanceRulesOptions> rules,
            IAttendanceLocationRepository locationRepository,
            ICompOffRepository compOffrepository,
            ILeavePolicyService leavePolicyService,
            IUserManagement userManagement,
            IBiometricRepository biometricRepository)
        {
            _repo = repo;
            _rules = rules.Value;
            _locationRepository = locationRepository;
            _compOffRepository = compOffrepository;
            _leavePolicyService = leavePolicyService;
            _userManagementService = userManagement;
            _biometricRepository = biometricRepository;
        }

        /// <inheritdoc />
        public Task<PunchResultDto> CheckInAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.CheckInAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTCheckIn, dto, ct);
        }

        /// <inheritdoc />
        public Task<PunchResultDto> BreakOutAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.BreakOutAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTBreakOut, dto, ct);
        }

        /// <inheritdoc />
        public Task<PunchResultDto> BreakInAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.BreakInAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTBreakIn, dto, ct);
        }

        /// <inheritdoc />
        public Task<PunchResultDto> CheckOutAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.CheckOutAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTCheckOut, dto, ct);
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(int userId, DateOnly d, CancellationToken ct)
        {
            if (userId <= 0)
                throw new UnauthorizedAccessException("Invalid user.");

            AppLogger.Info($"[Timeline] Start | User={userId} Date={d}");

            // get employee and code
            var users = await _userManagementService.GetUserListAsync(userId: userId);
            var emp = users.FirstOrDefault();
            if (emp == null)
            {
                AppLogger.Warn($"[Timeline] Employee not found | User={userId}");
                return Array.Empty<PunchOutDto>();
            }

            var empCode = emp.EmployeeCode;
            if (string.IsNullOrWhiteSpace(empCode))
            {
                AppLogger.Warn($"[Timeline] EmployeeCode missing | User={userId}");
                return Array.Empty<PunchOutDto>();
            }

            var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);

            DateTime windowStart;
            DateTime windowEnd;
            DateTime WindowStartIST;
            DateTime WindowEndIST;

            if (shift == null)
            {
                // STRICT day-only window for users with NO SHIFT
                AppLogger.Warn($"[Timeline] No shift found → Using strict date window | User={userId}");

                // Local date boundaries
                var startLocal = d.ToDateTime(new TimeOnly(0, 0));
                var endLocal = d.ToDateTime(new TimeOnly(23, 59, 59));

                // Convert to UTC because PunchDateTime is stored in UTC
                windowStart = ToUtc(startLocal);
                windowEnd = ToUtc(endLocal);
                WindowStartIST = startLocal;
                WindowEndIST = endLocal;
            }
            else
            {
                // Use shift-based calculation
                bool crossMidnight = shift.CrossMidnight;
                (windowStart, windowEnd) = GetShiftWindowUtc(d, crossMidnight);
                (WindowStartIST, WindowEndIST) = GetShiftWindow(d, crossMidnight);
            }

            AppLogger.Info(
                $"[TimelineWindow] User={userId} | Local={WindowStartIST}->{WindowEndIST} | UTC={windowStart}->{windowEnd}");

            // web punches in window (uses repo helper that returns all user punches then filter)
            var webPunches = await _repo.ListPunchesBetweenAsync(userId,WindowStartIST,WindowEndIST, ct);
            // biometric punches in window
            List<BiometricPunchDto>? bioPunches = await _biometricRepository.GetLogsBetween(empCode, WindowStartIST, WindowEndIST, ct);
            // HARD SAFETY: enforce window again (defensive)
            bioPunches = bioPunches
                .Where(p => p.LogDate >= windowStart && p.LogDate <= windowEnd)
                .OrderBy(p => p.LogDate)
                .ToList();

            // HARD SAFETY: reject absurd biometric spans
            if (bioPunches.Count > 1)
            {
                var spanMinutes =
                    (bioPunches.Last().LogDate - bioPunches.First().LogDate).TotalMinutes;

                if (spanMinutes > 24 * 60)
                {
                    AppLogger.Error(
                        $"[Recalc] Invalid biometric span {spanMinutes} mins | User={userId} Date={d} → skipping day");
                }
            }

            // merge
            var unified = new List<PunchOutDto>();

            foreach (var p in webPunches)
            {
                unified.Add(new PunchOutDto(
                    p.PunchId,
                    p.UserId,
                    ToUtc(p.PunchDateTime),
                    p.PunchType!.PunchTypeCode,
                    p.PunchMode!.PunchModeCode
                ));
            }

            foreach (var bio in bioPunches)
            {
                var code = string.Equals(bio.Direction, "in", StringComparison.OrdinalIgnoreCase)
                    ? AttendanceConstants.PTCheckIn
                    : AttendanceConstants.PTCheckOut;

                unified.Add(new PunchOutDto(
                    0,
                    userId,
                    ToUtc(bio.LogDate),
                    code,
                    "BIOMETRIC"
                ));
            }

            if (!unified.Any())
            {
                AppLogger.Info($"[Timeline] No punches found | User={userId} | Window={windowStart}->{windowEnd}");
                return Array.Empty<PunchOutDto>();
            }

            // order by timestamp then remove duplicates (same time + same type)
            var ordered = unified
                .OrderBy(x => x.PunchDateTime)
                .GroupBy(x => new { x.PunchDateTime, x.PunchTypeCode })
                .Select(g => g.First())
                .ToList();

            AppLogger.Info($"[Timeline] Final Count={ordered.Count} | User={userId}");
            return ordered;
        }

        /// <inheritdoc />
        public async Task<bool> RecalculateAttendanceAsync(
            int userId, DateOnly fromDate, DateOnly toDate, CancellationToken ct)
        {
            AppLogger.Info($"[Recalc][START] User={userId} | Range={fromDate} → {toDate}");

            Guard.Positive(userId, nameof(userId));
            if (fromDate > toDate)
                throw new ArgumentException("FromDate cannot be later than ToDate.");

            // Fetch employee once
            AppLogger.Info($"[Recalc] Fetching employee record for user {userId}");
            var users = await _userManagementService.GetUserListAsync(userId: userId);
            var emp = users.FirstOrDefault();
            if (emp == null)
            {
                AppLogger.Error($"[Recalc] Employee not found | User={userId}");
                throw new InvalidOperationException("Employee not found for recalculation.");
            }
            string empCode = emp.EmployeeCode ?? "";
            AppLogger.Info($"[Recalc] Employee resolved | EmpCode={empCode} | Company={emp.CompanyId} | Branch={emp.BranchId}");

            // Loop dates
            for (var d = fromDate; d <= toDate; d = d.AddDays(1))
            {
                AppLogger.Info("--------------------------------------------------------------");
                AppLogger.Info($"[Recalc][DAY-START] User={userId} | Date={d}");
                AppLogger.Info("--------------------------------------------------------------");

                try
                {
                    // SHIFT
                    var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
                    if(shift == null)
                    {
                        AppLogger.Warn("[Recalc] No shift assigned → Skipping recalculation for this date.");
                        continue;
                    }
                    bool crossMidnight = shift?.CrossMidnight ?? false;
                    AppLogger.Info($"[Recalc] ShiftId={shift?.ShiftId} | Start={shift?.StartTime} | End={shift?.EndTime} | CrossMidnight={crossMidnight}");

                    var (windowStart, windowEnd) = GetShiftWindow(d, crossMidnight);
                    AppLogger.Info($"[Recalc] Shift Window Start={windowStart} End={windowEnd}");

                    // WEB PUNCHES (all then filter)
                    var webPunches = await _repo.ListPunchesBetweenAsync(userId, windowStart, windowEnd, ct);
                    AppLogger.Info($"[Recalc] Web Punches In Window={webPunches.Count}");

                    foreach (var p in webPunches) AppLogger.Info($"[Recalc][WebPunch] {p.PunchDateTime} | Type={p.PunchType}");

                    // BIOMETRIC PUNCHES
                    var bioPunches = await _biometricRepository.GetLogsBetween(empCode, windowStart, windowEnd, ct);
                    // HARD SAFETY: enforce window again (defensive)
                    bioPunches = bioPunches
                        .Where(p => p.LogDate >= windowStart && p.LogDate <= windowEnd)
                        .OrderBy(p => p.LogDate)
                        .ToList();

                    // HARD SAFETY: reject absurd biometric spans
                    if (bioPunches.Count > 1)
                    {
                        var spanMinutes =
                            (bioPunches.Last().LogDate - bioPunches.First().LogDate).TotalMinutes;

                        if (spanMinutes > 24 * 60)
                        {
                            AppLogger.Error(
                                $"[Recalc] Invalid biometric span {spanMinutes} mins | User={userId} Date={d} → skipping day");
                            continue;
                        }
                    }
                    AppLogger.Info($"[Recalc] Biometric Punches In Window={bioPunches.Count}");
                    foreach (var p in bioPunches) AppLogger.Info($"[Recalc][BioPunch] {p.LogDate}");

                    // MERGE (local timestamps)
                    var events = MergePunchEvents(webPunches, bioPunches);
                    AppLogger.Info($"[Recalc] Total Unified Events={events.Count}");
                    foreach (var ev in events) AppLogger.Info($"[Recalc][Event] {ev.Timestamp} | Type={ev.Type}");
                    bool isWeekOff = await _repo.IsWeeklyOffAsync(userId, d, ct);
                    bool isHoliday = await _repo.IsHolidayAsync(userId, d, ct);

                    // ZERO punches => Absent
                    if (events.Count == 0)
                    {
                        if (isHoliday || isWeekOff)
                        {
                            AppLogger.Info(
                                $"[Recalc] {d} is {(isHoliday ? "HOLIDAY" : "WEEKOFF")} with no punches → skipping DailyAttendance");
                            // No comp-off possible without punches
                            continue;
                        }

                        AppLogger.Info("[Recalc] ZERO punches → Marking ABSENT");

                        var absent = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            CreatedBy = userId,
                            IsActive = true
                        };

                        var absentStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
                        absent.AttendanceStatusId = absentStatusId;
                        absent.TotalHours = 0;
                        absent.WorkingHours = 0;
                        absent.BreakHours = 0;

                        await _repo.UpsertDailyAsync(absent, ct);
                        AppLogger.Info("[Recalc] ABSENT updated successfully.");
                        continue;
                    }

                    // IN / OUT detection (LOCAL)
                    DateTime? firstIn = events
                        .Where(e => e.Type == AttendanceConstants.PTCheckIn)
                        .Select(e => (DateTime?)e.Timestamp)
                        .FirstOrDefault();
                    DateTime? lastOut = events
                        .Where(e => e.Type == AttendanceConstants.PTCheckOut)
                        .Select(e => (DateTime?)e.Timestamp)
                        .LastOrDefault();

                    if (firstIn == DateTime.MinValue)
                        firstIn = null;

                    AppLogger.Info($"[Recalc] FirstIn={firstIn} | LastOut={lastOut}");

                    if (!firstIn.HasValue)
                    {
                        if (isHoliday || isWeekOff)
                        {
                            AppLogger.Info(
                                $"[Recalc] {d} is {(isHoliday ? "HOLIDAY" : "WEEKOFF")} with no CHECK-IN → skipping DailyAttendance");
                            // No comp-off possible without punches
                            continue;
                        }

                        AppLogger.Warn(
                            $"[Recalc] No CHECK-IN found | User={userId} Date={d} → Marking ABSENT");

                        var absent = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            CreatedBy = userId,
                            IsActive = true
                        };

                        absent.AttendanceStatusId =
                            await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
                        absent.TotalHours = 0;
                        absent.WorkingHours = 0;
                        absent.BreakHours = 0;

                        await _repo.UpsertDailyAsync(absent, ct);
                        continue;
                    }

                    // BREAKS calculation
                    var breakPairs = new List<(DateTime start, DateTime end)>();
                    DateTime? openOut = null;
                    foreach (var ev in events)
                    {
                        if (ev.Type == AttendanceConstants.PTCheckOut && openOut is null)
                        {
                            openOut = ev.Timestamp;
                        }
                        else if (ev.Type == AttendanceConstants.PTCheckIn && openOut is not null)
                        {
                            breakPairs.Add((openOut.Value, ev.Timestamp));
                            AppLogger.Info($"[Recalc][Break] OUT→IN pair: {openOut} → {ev.Timestamp}");
                            openOut = null;
                        }
                    }

                    decimal breakMinutes = (decimal)breakPairs.Sum(b => (b.end - b.start).TotalMinutes);

                    // WORKING / TOTAL minutes (LOCAL)
                    decimal workMinutes = 0m;
                    decimal totalMinutes = 0m;
                    decimal? workingHours = 0m;
                    decimal? totalHours = 0m;

                    if (firstIn.HasValue && lastOut.HasValue)
                    {
                        var end = lastOut.Value;
                        if (end < firstIn.Value) end = end.AddDays(1);

                        totalMinutes = (decimal)(end - firstIn.Value).TotalMinutes;
                        if (totalMinutes < 0) totalMinutes = 0m;

                        workMinutes = totalMinutes - breakMinutes;
                        if (workMinutes < 0) workMinutes = 0m;
                        // HARD CLAMP – never allow more than 24h
                        workMinutes = Math.Min(workMinutes, 24 * 60);
                        totalMinutes = Math.Min(totalMinutes, 24 * 60);

                        totalHours = TimeConversionHelper.MinutesToDecimalHHmm(totalMinutes);
                        workingHours = TimeConversionHelper.MinutesToDecimalHHmm(workMinutes);

                        AppLogger.Info($"[Recalc] TotalMin={totalMinutes} | WorkMin={workMinutes} | Work(HH.mm)={workingHours}");
                    }
                    else
                    {
                        AppLogger.Warn("[Recalc] Missing IN or OUT → No working calculation.");
                        workMinutes = 0m;
                        totalHours = 0m;
                        workingHours = 0m;
                    }
                    // ----------------------------------------------------------
                    // AUTO COMP-OFF CREATION (Using policy.MinWorkingHours)
                    // ----------------------------------------------------------
                    if (isHoliday || isWeekOff)
                    {
                        AppLogger.Info($"[Recalc][AUTO-COMPOFF] {d}: {(isHoliday ? "HOLIDAY" : "WEEKOFF")}");

                        try
                        {
                            // Get attendance policy for that date
                            var policy = await _repo.GetPolicyConfigForUserOnDateAsync(userId, d, ct);

                            if (policy == null)
                            {
                                AppLogger.Warn("[Recalc][AUTO-COMPOFF] No policy found → skipping comp-off creation");
                            }
                            else
                            {
                                decimal minHoursDecimal = policy.MinWorkingHours;              // HH.mm
                                decimal graceMinutes = policy.GracePeriodMinutes;             // minutes

                                // Convert hours → minutes
                                decimal minRequiredMinutes =
                                    TimeConversionHelper.DecimalHHmmToMinutes(minHoursDecimal);

                                // Reduce grace minutes
                                decimal effectiveRequiredMinutes =
                                    Math.Max(0, minRequiredMinutes - graceMinutes);

                                // Convert worked hours → minutes
                                decimal workedMinutes =
                                    TimeConversionHelper.DecimalHHmmToMinutes(workingHours ?? 0m);
                                decimal requiredHours = TimeConversionHelper.MinutesToDecimalHHmm(effectiveRequiredMinutes);

                                AppLogger.Info(
                                    $"[Recalc][AUTO-COMPOFF] RequiredMin={effectiveRequiredMinutes} | WorkedMin={workedMinutes}"
                                );

                                if (workedMinutes <= 0 || workedMinutes > 24 * 60)
                                {
                                    AppLogger.Warn(
                                        $"[AUTO-COMPOFF] Invalid workedMinutes={workedMinutes} → skipping comp-off");
                                    continue;
                                }

                                if (workedMinutes >= effectiveRequiredMinutes)
                                {
                                    var existing = await _compOffRepository.GetByUserAndDateAsync(userId, d, ct);

                                    if (existing == null)
                                    {
                                        var entity = new CompOffMaster
                                        {
                                            UserId = userId,
                                            WorkDate = d,
                                            CompanyId = emp.CompanyId,
                                            BranchId = emp.BranchId ?? 0,
                                            WorkedHours = workingHours ?? 0m,
                                            RequiredHours = requiredHours,
                                            CreatedBy = userId,
                                            CreatedAt = DateTime.UtcNow,
                                            StatusId = await _compOffRepository.GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct),
                                            IsActive = true
                                        };

                                        await _compOffRepository.CreateAsync(entity,
                                            "Auto-generated from attendance recalculation",
                                            userId,
                                            ct);
                                        AppLogger.Info($"[Recalc][AUTO-COMPOFF] Created CompOff Record for userId {userId}");
                                    }
                                    else
                                    {
                                        AppLogger.Info("[Recalc][AUTO-COMPOFF] Already exists → Skipped");
                                    }
                                }
                                else
                                {
                                    AppLogger.Info("[Recalc][AUTO-COMPOFF] Working hours insufficient → No Comp-Off");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[Recalc][AUTO-COMPOFF-ERROR] {ex.Message}");
                        }
                        continue;
                    }

                    // STATUS DECISION (minutes-based)
                    AppLogger.Info($"[Recalc] Fetching policy for {d}");
                    string statusCode = await DetermineStatusCodeForRecalc(userId, d, shift, firstIn, lastOut, workMinutes, ct);
                    AppLogger.Info($"[Recalc] StatusCode={statusCode}");
                    var statusId = await _repo.GetStatusIdByCodeAsync(statusCode, ct);

                    // UPSERT Daily (store UTC timestamps)
                    var daily = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                    {
                        UserId = userId,
                        AttendanceDate = d,
                        CreatedBy = userId,
                        IsActive = true
                    };

                    daily.CheckInTime = firstIn.HasValue ? TimeConversionHelper.ToUtcFromLocal(firstIn.Value) : null;
                    daily.CheckOutTime = lastOut.HasValue ? TimeConversionHelper.ToUtcFromLocal(lastOut.Value) : null;
                    daily.TotalHours = totalHours;
                    daily.WorkingHours = workingHours;
                    daily.BreakHours = ConvertMinutesToHHmm(breakMinutes);
                    daily.AttendanceStatusId = statusId;

                    await _repo.UpsertDailyAsync(daily, ct);

                    AppLogger.Info($"[Recalc][DAY-END] Saved | WorkHr={workingHours} | Status={statusCode}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[Recalc][DAY-ERROR] User={userId} | Date={d} | {ex}");
                }
            }

            AppLogger.Info($"[Recalc][COMPLETE] Completed | User={userId}");
            return true;
        }

        /// <inheritdoc />
        // convenience: recalc for day shift users (scheduler)
        public async Task RecalculateAttendanceForDayShiftAsync(DateOnly date, CancellationToken ct)
        {
            var users = await _repo.GetUsersByShiftTypeAsync(crossMidnight: false, date, ct);
            foreach (var uid in users)
            {
                await RecalculateAttendanceAsync(uid, date, date, ct);
            }
        }

        /// <inheritdoc />
        // convenience: recalc for night shift users (scheduler)
        public async Task RecalculateAttendanceForNightShiftAsync(DateOnly date, CancellationToken ct)
        {
            var users = await _repo.GetUsersByShiftTypeAsync(crossMidnight: true, date, ct);
            foreach (var uid in users)
            {
                await RecalculateAttendanceAsync(uid, date, date, ct);
            }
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

            // --- Pre-checks: block duplicate checkin if web/biometric already exists ---
            if (punchTypeCode == AttendanceConstants.PTCheckIn)
            {
                var existingWebIn = (await _repo.ListDayPunchesAsync(uid, today, null, null, null, ct))
                    .Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn);
                if (existingWebIn)
                    throw new InvalidOperationException("Already checked-in (Web).");

                // biometric check - employee code required
                var users = await _userManagementService.GetUserListAsync(userId: uid);
                var emp = users.FirstOrDefault();
                var empCode = emp?.EmployeeCode;
                if (!string.IsNullOrWhiteSpace(empCode))
                {
                    var hasBio = await _biometricRepository.HasCheckInAsync(empCode, today, ct);
                    if (hasBio)
                        throw new InvalidOperationException("Already checked-in (Biometric).");
                }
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
                        throw new InvalidOperationException("You are outside the office location. WFH approval required for Check-In/Check-Out.");

                    AppLogger.Info($"WFH approved — outside punch allowed for User={uid} on {today}");
                }
            }
            else
            {
                throw new InvalidOperationException("Geo-coordinates missing for Check-In/Check-Out.");
            }

            // --- Flow validation (sequence rules) ---
            await ValidateFlowAsync(uid, punchTypeCode, today, ct);

            // --- Strict shift checks for checkout (cross-midnight allowed to next day) ---
            if (punchTypeCode == AttendanceConstants.PTCheckOut)
            {
                var shift = await _repo.GetAssignedShiftAsync(uid, today, ct);
                if (shift is not null && shift.CrossMidnight)
                {
                    var todayLocal = DateOnly.FromDateTime(DateTime.UtcNow);
                    if (todayLocal != today && todayLocal != today.AddDays(1))
                        throw new InvalidOperationException("Night shift checkout allowed only on the shift date or next morning.");
                }
                else
                {
                    var todayLocal = DateOnly.FromDateTime(DateTime.UtcNow);
                    if (todayLocal != today)
                        throw new InvalidOperationException("Day shift checkout must happen on the same day.");
                }
            }

            // --- Create punch record (no recompute) ---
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

            AppLogger.Info($"PunchAndProcessAsync completed | User={uid} PunchId={entity.PunchId}");

            return new PunchResultDto(
                new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime), punchTypeCode, AttendanceConstants.ModeWeb),
                new DailySummaryDto(DateOnly.FromDateTime(DateTime.UtcNow), null, null, null,null,null,0)
            );
        }

        private async Task ValidateFlowAsync(int uid, string typeCode, DateOnly date, CancellationToken ct)
        {
            // Fetch all WEB punches for the date
            var punches = await _repo.ListDayPunchesAsync(uid, date, null, null, null, ct);

            bool hasWebIn = punches.Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn);
            bool hasWebOut = punches.Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckOut);
            bool openBreak = IsOpenBreak(punches);

            // Fetch EMPLOYEE for biometric validation
            var users = await _userManagementService.GetUserListAsync(userId: uid);
            var emp = users.FirstOrDefault();
            var empCode = emp?.EmployeeCode;

            // NEW: Check biometric check-in
            bool hasBioIn = false;

            if (!string.IsNullOrWhiteSpace(empCode))
            {
                hasBioIn = await _biometricRepository.HasCheckInAsync(empCode, date, ct);
            }

            // Combined check-in (web or biometric)
            bool hasAnyCheckIn = hasWebIn || hasBioIn;

            AppLogger.Info(
                $"ValidateFlowAsync | User={uid} | Type={typeCode} | " +
                $"WebIn={hasWebIn} BioIn={hasBioIn} AnyIn={hasAnyCheckIn} " +
                $"WebOut={hasWebOut} OpenBreak={openBreak}"
            );

            // FLOW RULES
            switch (typeCode)
            {
                // CHECK-IN
                case AttendanceConstants.PTCheckIn:
                    if (hasWebIn)
                        throw new InvalidOperationException("Already checked in (Web).");

                    if (hasBioIn)
                        throw new InvalidOperationException("Already checked in (Biometric).");

                    break;

                // CHECK-OUT
                case AttendanceConstants.PTCheckOut:
                    {
                        // Must have check-in from ANY source
                        if (!hasAnyCheckIn)
                            throw new InvalidOperationException("Check-out not allowed before check-in.");

                        if (openBreak)
                            throw new InvalidOperationException("Close the open break before check-out.");

                        // Shift rules
                        var shift = await _repo.GetAssignedShiftAsync(uid, date, ct);

                        var today = DateOnly.FromDateTime(DateTime.UtcNow);

                        if (shift is not null && shift.CrossMidnight)
                        {
                            if (today != date && today != date.AddDays(1))
                                throw new InvalidOperationException("Night-shift checkout allowed only on shift date or next day morning.");
                        }
                        else
                        {
                            if (today != date)
                                throw new InvalidOperationException("Day-shift checkout must happen on the same day.");
                        }

                        break;
                    }

                // BREAK-IN
                case AttendanceConstants.PTBreakIn:
                    if (!openBreak)
                        throw new InvalidOperationException("No open break to close.");
                    break;

                // BREAK-OUT
                case AttendanceConstants.PTBreakOut:
                    if (!hasAnyCheckIn)
                        throw new InvalidOperationException("Break-out not allowed before check-in.");

                    if (hasWebOut)
                        throw new InvalidOperationException("Already checked out.");

                    if (openBreak)
                        throw new InvalidOperationException("Close the open break before starting another break-out.");

                    break;
            }
        }

        private static bool IsOpenBreak(IEnumerable<AttendancePunch> punches)
        {
            var outs = punches.Count(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTBreakOut);
            var ins = punches.Count(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTBreakIn);
            return outs > ins;
        }

        private List<PunchEvent> MergePunchEvents(List<AttendancePunch> webPunches, List<BiometricPunchDto> bioPunches)
        {
            var list = new List<PunchEvent>();
            // Defensive: biometric must already be window-filtered
            bioPunches = bioPunches
                .Where(b => b.LogDate.Year >= 2000 && b.LogDate <= DateTime.Now.AddDays(1))
                .ToList();

            // Convert web punches (stored UTC) to LOCAL for calculation
            foreach (var p in webPunches)
            {
                var localTs = TimeConversionHelper.ToLocal(p.PunchDateTime);
                list.Add(new PunchEvent
                {
                    Timestamp = localTs,
                    Type = p.PunchType!.PunchTypeCode,
                    Source = p.PunchMode!.PunchModeCode
                });
            }

            // Convert biometric logs (assumed stored with their Kind; ToLocal will normalize)
            foreach (var b in bioPunches)
            {
                var localTs = TimeConversionHelper.ToLocal(b.LogDate);
                list.Add(new PunchEvent
                {
                    Timestamp = localTs,
                    Type = string.Equals(b.Direction, "in", StringComparison.OrdinalIgnoreCase)
                        ? AttendanceConstants.PTCheckIn
                        : AttendanceConstants.PTCheckOut,
                    Source = "BIOMETRIC"
                });
            }

            return list.OrderBy(e => e.Timestamp).ToList();
        }

        // -------------------- GetShiftWindow (returns LOCAL DateTime window) --------------------
        private (DateTime start, DateTime end) GetShiftWindow(DateOnly d, bool crossMidnight)
        {
            // Use local "now" to pick noon boundary logic for cross-midnight shifts.
            DateTime nowLocal = DateTime.Now;

            if (crossMidnight)
            {
                // If currently before noon, treat the date as the "morning side" of a cross-midnight shift.
                if (nowLocal.TimeOfDay < new TimeSpan(12, 0, 0))
                {
                    // yesterday 12:00 (local) -> today 12:00 (local)
                    return (d.AddDays(-1).ToDateTime(new TimeOnly(12, 0)), d.ToDateTime(new TimeOnly(12, 0)));
                }
                else
                {
                    // today 12:00 -> tomorrow 12:00
                    return (d.ToDateTime(new TimeOnly(12, 0)), d.AddDays(1).ToDateTime(new TimeOnly(12, 0)));
                }
            }

            // normal day windows (local)
            return (d.ToDateTime(TimeOnly.MinValue), d.ToDateTime(new TimeOnly(23, 59, 59)));
        }
        private (DateTime startUtc, DateTime endUtc) GetShiftWindowUtc(DateOnly d, bool crossMidnight)
        {
            // Use local "now" to pick noon boundary logic for cross-midnight shifts.
            DateTime nowLocal = DateTime.Now;

            DateTime startLocal;
            DateTime endLocal;

            if (crossMidnight)
            {
                if (nowLocal.TimeOfDay < new TimeSpan(12, 0, 0))
                {
                    // yesterday 12:00 (local) -> today 12:00 (local)
                    startLocal = d.AddDays(-1).ToDateTime(new TimeOnly(12, 0));
                    endLocal = d.ToDateTime(new TimeOnly(12, 0));
                }
                else
                {
                    // today 12:00 -> tomorrow 12:00
                    startLocal = d.ToDateTime(new TimeOnly(12, 0));
                    endLocal = d.AddDays(1).ToDateTime(new TimeOnly(12, 0));
                }
            }
            else
            {
                // normal day windows (local)
                startLocal = d.ToDateTime(TimeOnly.MinValue);
                endLocal = d.ToDateTime(new TimeOnly(23, 59, 59));
            }

            // Make explicit that these are local DateTimes then convert to UTC
            var startLocalWithKind = DateTime.SpecifyKind(startLocal, DateTimeKind.Local);
            var endLocalWithKind = DateTime.SpecifyKind(endLocal, DateTimeKind.Local);

            return (startLocalWithKind.ToUniversalTime(), endLocalWithKind.ToUniversalTime());
        }

        // -------------------- RecalculateAttendanceForShiftAssignmentAsync --------------------
        public async Task<bool> RecalculateAttendanceForShiftAssignmentAsync(
            int userId,
            List<DateOnly> dates,
            CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            if (dates == null || dates.Count == 0)
                throw new ArgumentException("Date list cannot be empty.");

            AppLogger.Info($"[RecalcShift] Starting assigned-shift attendance recalculation | User={userId} | Dates={dates.Count}");

            var users = await _userManagementService.GetUserListAsync(userId: userId);
            var emp = users.FirstOrDefault();
            if (emp == null) throw new InvalidOperationException("Employee not found.");

            string empCode = emp.EmployeeCode ?? "";
            foreach (var d in dates.OrderBy(x => x))
            {
                try
                {
                    AppLogger.Info($"[RecalcShift] Processing | User={userId} Date={d}");

                    var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
                    bool crossMidnight = shift?.CrossMidnight ?? false;

                    var (windowStart, windowEnd) = GetShiftWindow(d, crossMidnight);

                    // filter web punches by local timestamp in window
                    var webPunches = await _repo.ListPunchesBetweenAsync(userId, windowStart, windowEnd, ct);

                    var bioPunches = await _biometricRepository.GetLogsBetween(empCode, windowStart, windowEnd, ct);
                    // HARD SAFETY: enforce window again (defensive)
                    bioPunches = bioPunches
                        .Where(p => p.LogDate >= windowStart && p.LogDate <= windowEnd)
                        .OrderBy(p => p.LogDate)
                        .ToList();

                    // HARD SAFETY: reject absurd biometric spans
                    if (bioPunches.Count > 1)
                    {
                        var spanMinutes =
                            (bioPunches.Last().LogDate - bioPunches.First().LogDate).TotalMinutes;

                        if (spanMinutes > 24 * 60)
                        {
                            AppLogger.Error(
                                $"[Recalc] Invalid biometric span {spanMinutes} mins | User={userId} Date={d} → skipping day");
                            continue;
                        }
                    }

                    var events = MergePunchEvents(webPunches, bioPunches);

                    // ZERO punches => Absent
                    if (events.Count == 0)
                    {
                        var absent = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            CreatedBy = userId,
                            IsActive = true
                        };

                        var absentStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
                        absent.AttendanceStatusId = absentStatusId;
                        absent.TotalHours = 0;
                        absent.WorkingHours = 0;
                        absent.BreakHours = 0;
                        await _repo.UpsertDailyAsync(absent, ct);

                        AppLogger.Info($"[RecalcShift] Absent | User={userId} | Date={d}");
                        continue;
                    }

                    // Extract proper IN and OUT punch events
                    var inEvents = events
                        .Where(x => x.Type == AttendanceConstants.PTCheckIn)
                        .OrderBy(x => x.Timestamp)
                        .ToList();

                    var outEvents = events
                        .Where(x => x.Type == AttendanceConstants.PTCheckOut)
                        .OrderBy(x => x.Timestamp)
                        .ToList();

                    // VALIDATION: ensure a proper IN and OUT exist
                    if (inEvents.Count == 0 || outEvents.Count == 0)
                    {
                        AppLogger.Info($"[RecalcShift] Missing IN/OUT | User={userId} | Date={d} → Marking Absent");

                        var absent = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            CreatedBy = userId,
                            IsActive = true
                        };

                        var absentStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
                        absent.AttendanceStatusId = absentStatusId;
                        absent.TotalHours = 0;
                        absent.WorkingHours = 0;
                        absent.BreakHours = 0;

                        await _repo.UpsertDailyAsync(absent, ct);
                        continue;
                    }

                    // KEEP THEM AS NULLABLE TYPES
                    DateTime? firstIn = inEvents.First().Timestamp;
                    DateTime? lastOut = outEvents.Last().Timestamp;

                    // Cross-midnight fix
                    if (lastOut < firstIn)
                        lastOut = lastOut.Value.AddDays(1);


                    // Breaks
                    var breakPairs = new List<(DateTime start, DateTime end)>();
                    DateTime? openOut = null;
                    foreach (var ev in events)
                    {
                        if (ev.Type == AttendanceConstants.PTCheckOut && openOut == null)
                            openOut = ev.Timestamp;
                        else if (ev.Type == AttendanceConstants.PTCheckIn && openOut != null)
                        {
                            breakPairs.Add((openOut.Value, ev.Timestamp));
                            openOut = null;
                        }
                    }

                    decimal breakMinutes = (decimal)breakPairs.Sum(x => (x.end - x.start).TotalMinutes);

                    // working / total minutes
                    decimal workMinutes = 0m;
                    decimal totalMinutes = 0m;
                    decimal? workingHours = 0m;
                    decimal? totalHours = 0m;

                    if (firstIn.HasValue && lastOut.HasValue)
                    {
                        var end = lastOut.Value;
                        if (end < firstIn.Value) end = end.AddDays(1);

                        totalMinutes = (decimal)(end - firstIn.Value).TotalMinutes;
                        if (totalMinutes < 0) totalMinutes = 0m;

                        workMinutes = totalMinutes - breakMinutes;
                        if (workMinutes < 0) workMinutes = 0m;

                        // HARD CLAMP – never allow more than 24h
                        workMinutes = Math.Min(workMinutes, 24 * 60);
                        totalMinutes = Math.Min(totalMinutes, 24 * 60);

                        totalHours = TimeConversionHelper.MinutesToDecimalHHmm(totalMinutes);
                        workingHours = TimeConversionHelper.MinutesToDecimalHHmm(workMinutes);

                        AppLogger.Info($"[RecalcShift] IN={firstIn} OUT={lastOut} TotalMin={totalMinutes} BreakMin={breakMinutes} Working(HH.mm)={workingHours}");
                    }
                    else
                    {
                        workMinutes = 0m;
                        workingHours = 0m;
                        totalHours = 0m;
                    }

                    // Determine status
                    string statusCode = await DetermineStatusCodeForRecalc(userId, d, shift, firstIn, lastOut, workMinutes, ct);
                    var statusId = await _repo.GetStatusIdByCodeAsync(statusCode, ct);

                    // Upsert daily (store UTC times)
                    var daily = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                    {
                        UserId = userId,
                        AttendanceDate = d,
                        CreatedBy = userId,
                        IsActive = true
                    };

                    daily.CheckInTime = firstIn.HasValue ? TimeConversionHelper.ToUtcFromLocal(firstIn.Value) : null;
                    daily.CheckOutTime = lastOut.HasValue ? TimeConversionHelper.ToUtcFromLocal(lastOut.Value) : null;
                    daily.TotalHours = totalHours;
                    daily.WorkingHours = workingHours;
                    daily.BreakHours = ConvertMinutesToHHmm(breakMinutes);
                    daily.AttendanceStatusId = statusId;

                    await _repo.UpsertDailyAsync(daily, ct);
                    AppLogger.Info($"[RecalcShift] Updated | User={userId} | Date={d} | WorkHr={workingHours} | Status={statusCode}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[RecalcShift] Error processing {userId} on {d}: {ex}");
                }
            }

            AppLogger.Info($"[RecalcShift] Completed attendance recalculation | User={userId}");
            return true;
        }

        private async Task<string> DetermineStatusCodeForRecalc(
            int uid, DateOnly date, AssignedShiftDto? shift,
            DateTime? checkInLocal, DateTime? checkOutLocal,
            decimal? workingMinutesNullable, CancellationToken ct)
        {
            // workingMinutesNullable is in minutes
            if (!checkInLocal.HasValue || !checkOutLocal.HasValue || workingMinutesNullable is null || workingMinutesNullable <= 0m)
                return AttendanceConstants.Absent;

            // FETCH POLICY
            var policyCfg = await _repo.GetPolicyConfigForUserOnDateAsync(uid, date, ct);

            // Policy min working hours stored as decimal HH.mm -> convert to minutes
            decimal minFullDayHoursDecimal = policyCfg?.MinWorkingHours ?? _rules.DefaultRequiredHours;
            decimal minFullDayMinutes = TimeConversionHelper.DecimalHHmmToMinutes(minFullDayHoursDecimal);

            // Grace minutes
            decimal graceMinutes = policyCfg?.GracePeriodMinutes ?? _rules.GraceMinutes;

            // Half-day threshold (HH.mm -> minutes)
            decimal halfDayThresholdHoursDecimal = policyCfg?.HalfDayThresholdHours ?? _rules.MinHalfDayHours;
            decimal halfDayThresholdMinutes = TimeConversionHelper.DecimalHHmmToMinutes(halfDayThresholdHoursDecimal);

            decimal workingMinutes = workingMinutesNullable.Value;

            // FULL DAY: working + grace >= required
            if (workingMinutes + graceMinutes >= minFullDayMinutes)
                return AttendanceConstants.Present;

            // HALF DAY: only if workingMinutes >= halfDayThresholdMinutes
            if (workingMinutes >= halfDayThresholdMinutes)
            {
                // half-day calculation requires a shift to determine mid-point
                if (shift is null)
                    return AttendanceConstants.Absent; // cannot determine FH/SH without shift

                // Build local shift start/end using TimeSpan from shift
                var startLocal = TimeConversionHelper.CombineLocal(date, shift.StartTime);
                var endLocal = TimeConversionHelper.CombineLocal(date, shift.EndTime);
                if (shift.CrossMidnight || endLocal <= startLocal) endLocal = endLocal.AddDays(1);

                // midpoint local
                var mid = startLocal + TimeSpan.FromTicks((endLocal - startLocal).Ticks / 2);

                // grace as TimeSpan
                var grace = TimeSpan.FromMinutes((double)graceMinutes);

                // FIRST HALF: OUT before (mid + grace)
                if (checkOutLocal.Value <= mid + grace)
                    return AttendanceConstants.FirstHalf;

                // SECOND HALF: IN after (mid - grace)
                if (checkInLocal.Value >= mid - grace)
                    return AttendanceConstants.SecondHalf;

                // doesn't align -> absent
                return AttendanceConstants.Absent;
            }

            // less than half-day threshold -> absent
            return AttendanceConstants.Absent;
        }
        private static DateTime ToUtc(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Utc) return dt;
            if (dt.Kind == DateTimeKind.Unspecified) return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
            return dt.ToUniversalTime();
        }

        /// <summary>
        /// Converts total minutes to HH.mm clock-style decimal (e.g., 7h30m → 7.30).
        /// </summary>
        private static decimal ConvertMinutesToHHmm(decimal totalMinutes)
        {
            if (totalMinutes <= 0) return 0m;
            int hours = (int)(totalMinutes / 60);
            int minutes = (int)(totalMinutes % 60);
            decimal formatted = hours + (minutes / 100m);
            return Math.Round(formatted, 2, MidpointRounding.AwayFromZero);
        }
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
    }
}
