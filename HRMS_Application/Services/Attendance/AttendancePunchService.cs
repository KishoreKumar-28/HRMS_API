using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.CompanyConfiguration;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Helpers;
using HRMS_Domain.Utilities.JWT;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        private readonly CurrentUserAccessor _me;
        private readonly ICompanyConfigService _companyConfigService;

        public AttendancePunchService(
            IAttendancePunchRepository repo,
            IOptions<AttendanceRulesOptions> rules,
            IAttendanceLocationRepository locationRepository,
            ICompOffRepository compOffrepository,
            ILeavePolicyService leavePolicyService,
            IUserManagement userManagement,
            IBiometricRepository biometricRepository,
            CurrentUserAccessor me,
            ICompanyConfigService companyConfigService)
        {
            _repo = repo;
            _rules = rules.Value;
            _locationRepository = locationRepository;
            _compOffRepository = compOffrepository;
            _leavePolicyService = leavePolicyService;
            _userManagementService = userManagement;
            _biometricRepository = biometricRepository;
            _me = me;
            _companyConfigService = companyConfigService;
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
                $"[TimelineWindow] User={userId} | Local={WindowStartIST}->{WindowEndIST}");

            var attendanceSource = await _me.GetAttendanceSourceAsync(ct);

            var webPunches = new List<AttendancePunch>();
            var bioPunches = new List<BiometricPunchDto>();

            if (attendanceSource == AttendanceSource.WebOnly ||
                attendanceSource == AttendanceSource.Hybrid)
            {
                webPunches =
                    await _repo.ListPunchesBetweenAsync(userId, WindowStartIST, WindowEndIST, ct);
            }

            if ((attendanceSource == AttendanceSource.BiometricOnly ||
                 attendanceSource == AttendanceSource.Hybrid) &&
                !string.IsNullOrWhiteSpace(empCode))
            {
                try
                {
                    bioPunches =  await _biometricRepository.GetLogsBetween(
                                        emp.CompanyId,
                                        emp.BranchId,
                                        empCode,
                                        WindowStartIST,
                                        WindowEndIST,
                                        ct);

                }
                catch (Exception ex)
                {
                    AppLogger.Error("[Timeline] Biometric fetch error", ex);
                }
            }

            // HARD SAFETY: enforce window again (defensive)
            bioPunches = bioPunches
                .Where(p => p.LogDate >= WindowStartIST && p.LogDate <= WindowEndIST)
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
                AppLogger.Info($"[Timeline] No punches found | User={userId} | Window={WindowStartIST}->{WindowEndIST}");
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
        public async Task<LiveWorkSummaryDto> GetMyLiveWorkSummaryAsync(
            int userId,
            DateOnly d,
            CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));

            var emp = (await _userManagementService.GetUserListAsync(userId: userId))
                .FirstOrDefault()
                ?? throw new InvalidOperationException("Employee not found.");

            var empCode = emp.EmployeeCode ?? "";

            var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
            if (shift == null)
                return new LiveWorkSummaryDto { Date = d };

            // same window logic as recalculation
            var (windowStart, windowEnd) = GetShiftWindow(d, shift.CrossMidnight);
            var attendanceSource =
                await _me.GetAttendanceSourceAsync(ct);

            var webPunches = new List<AttendancePunch>();
            var bioPunches = new List<BiometricPunchDto>();

            if (attendanceSource == AttendanceSource.WebOnly ||
                attendanceSource == AttendanceSource.Hybrid)
            {
                webPunches =
                    await _repo.ListPunchesBetweenAsync(userId, windowStart, windowEnd, ct);
            }

            if ((attendanceSource == AttendanceSource.BiometricOnly ||
                 attendanceSource == AttendanceSource.Hybrid) &&
                !string.IsNullOrWhiteSpace(empCode))
            {
                try
                {
                    bioPunches = await _biometricRepository.GetLogsBetween(
                                            emp.CompanyId,
                                            emp.BranchId,
                                            empCode,
                                            windowStart,
                                            windowEnd,
                                            ct);
                }
                catch (Exception ex)
                {
                    AppLogger.Error("[LiveSummary] Biometric fetch error", ex);
                }
            }
            if (!webPunches.Any() && !bioPunches.Any())
            {
                return new LiveWorkSummaryDto { Date = d };
            }

            bioPunches = bioPunches
                .Where(p => p.LogDate >= windowStart && p.LogDate <= windowEnd)
                .OrderBy(p => p.LogDate)
                .ToList();

            var events = MergePunchEvents(webPunches, bioPunches)
                .OrderBy(e => e.Timestamp)
                .ToList();

            if (!events.Any())
                return new LiveWorkSummaryDto { Date = d };

            var inEvents = events
                .Where(e => e.Type == AttendanceConstants.PTCheckIn)
                .Select(e => e.Timestamp)
                .ToList();

            var outEvents = events
                .Where(e => e.Type == AttendanceConstants.PTCheckOut)
                .Select(e => e.Timestamp)
                .ToList();

            DateTime? firstIn = inEvents.Any() ? inEvents.Min() : null;
            DateTime? lastOut = outEvents.Any() ? outEvents.Max() : null;

            bool isLive = false;

            // Live fallback (LOCAL time only)
            if (firstIn.HasValue &&
                (!lastOut.HasValue || lastOut < inEvents.Last()))
            {
                lastOut = DateTime.Now;
                isLive = true;
            }

            decimal totalMinutes = 0m;
            decimal breakMinutes = 0m;

            if (firstIn.HasValue && lastOut.HasValue && lastOut > firstIn)
            {
                totalMinutes = (decimal)(lastOut.Value - firstIn.Value).TotalMinutes;

                DateTime? openOut = null;

                foreach (var ev in events)
                {
                    if (ev.Type == AttendanceConstants.PTCheckOut && openOut == null)
                    {
                        openOut = ev.Timestamp;
                    }
                    else if (ev.Type == AttendanceConstants.PTCheckIn && openOut != null)
                    {
                        breakMinutes +=
                            (decimal)(ev.Timestamp - openOut.Value).TotalMinutes;
                        openOut = null;
                    }
                }

                // open break till now
                if (openOut != null && isLive)
                {
                    breakMinutes +=
                        (decimal)(lastOut.Value - openOut.Value).TotalMinutes;
                }
            }

            totalMinutes = Math.Clamp(totalMinutes, 0, 1440);
            breakMinutes = Math.Clamp(breakMinutes, 0, 1440);

            var workMinutes = Math.Max(0, totalMinutes - breakMinutes);

            // ============================================================
            // ✅ MINIMUM WORKING HOURS CHECK (NEW)
            // ============================================================
            bool isMinimumHoursAttained = false;

            var policy =
                await _repo.GetPolicyConfigForUserOnDateAsync(userId, d, ct);

            if (policy != null)
            {
                var minRequiredMinutes =
                    TimeConversionHelper.DecimalHHmmToMinutes(policy.MinWorkingHours);

                isMinimumHoursAttained =
                    workMinutes >= minRequiredMinutes;
            }

            return new LiveWorkSummaryDto
            {
                Date = d,
                FirstIn = firstIn,
                LastOut = isLive ? null : lastOut,

                TotalHours =
                    TimeConversionHelper.MinutesToDecimalHHmm(totalMinutes),
                BreakHours =
                    TimeConversionHelper.MinutesToDecimalHHmm(breakMinutes),
                WorkingHours =
                    TimeConversionHelper.MinutesToDecimalHHmm(workMinutes),

                IsLive = isLive,

                IsMinimumHoursAttained = isMinimumHoursAttained
            };
        }

        /// <inheritdoc />
        public async Task<bool> RecalculateAttendanceAsync(
            int userId,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken ct)
        {
            AppLogger.Info($"[Recalc][START] User={userId} | Range={fromDate} → {toDate}");

            Guard.Positive(userId, nameof(userId));
            if (fromDate > toDate)
                throw new ArgumentException("FromDate cannot be later than ToDate.");

            var emp = (await _userManagementService.GetUserListAsync(userId: userId))
                .FirstOrDefault()
                ?? throw new InvalidOperationException("Employee not found.");
            var attendanceSource = await _companyConfigService.GetAttendanceSourceAsync(emp.CompanyId, ct);
            string empCode = emp.EmployeeCode ?? "";

            // -------- CACHE STATUS IDS --------
            int presentId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Present, ct);
            int absentId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
            int leaveId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Leave, ct);
            int halfDayId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.HalfDay, ct);
            int wfhId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.WorkFromHome, ct);
            int holidayId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Holiday, ct);
            int weekOffId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.WeekOff, ct);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            for (var d = fromDate; d <= toDate; d = d.AddDays(1))
            {
                List<LeaveTransaction> leaves;
                LeaveTransaction? leave = null;

                int fhStatusId = absentId;
                int shStatusId = absentId;
                int finalStatusId;

                DailyAttendance daily;
                string fhCode;
                string shCode;

                try
                {
                    if (d >= today)
                    {
                        AppLogger.Info(
                            $"[Recalc][SKIP] Non-past date | User={userId} Date={d}");
                        continue;
                    }
                    AppLogger.Info($"[Recalc][DAY] User={userId} | Date={d}");

                    var dailyAtt = await _repo.GetDailyAsync(userId, d, ct);
                    if (dailyAtt?.IsManuallyOverridden == true)
                    {
                        AppLogger.Info(
                            $"[Recalc][SKIP] Manual override | User={userId} Date={d}");
                        continue;
                    }
                    if (dailyAtt?.IsFreezed == true)
                    {
                        AppLogger.Info(
                            $"[Recalc][SKIP] Frozen attendance | User={userId} Date={d}");
                        continue;
                    }
                    var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
                    if (shift == null)
                    {
                        AppLogger.Warn("[Recalc] No shift assigned → skipping day");
                        continue;
                    }

                    bool isHoliday = await _repo.IsHolidayAsync(userId, d, ct);
                    bool isWeekOff = await _repo.IsWeeklyOffAsync(userId, d, ct);
                    bool hasWfh = await _repo.HasApprovedWfhAsync(userId, d, ct);

                    // ============================================================
                    // 1️⃣ PUNCHES → HOURS (ALWAYS)
                    // ============================================================
                    var (windowStart, windowEnd) = GetShiftWindow(d, shift.CrossMidnight);

                    var webPunches = new List<AttendancePunch>();
                    var bioPunches = new List<BiometricPunchDto>();

                    if (attendanceSource == AttendanceSource.WebOnly ||
                        attendanceSource == AttendanceSource.Hybrid)
                    {
                        webPunches =
                            await _repo.ListPunchesBetweenAsync(userId, windowStart, windowEnd, ct);
                    }

                    if ((attendanceSource == AttendanceSource.BiometricOnly ||
                         attendanceSource == AttendanceSource.Hybrid) &&
                        !string.IsNullOrWhiteSpace(empCode))
                    {
                        try
                        {
                            bioPunches = await _biometricRepository.GetLogsBetween(
                                                    emp.CompanyId,
                                                    emp.BranchId,
                                                    empCode,
                                                    windowStart,
                                                    windowEnd,
                                                    ct);
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error("[LiveSummary] Biometric fetch error", ex);
                        }
                    }

                    bioPunches = bioPunches
                        .Where(p => p.LogDate >= windowStart && p.LogDate <= windowEnd)
                        .OrderBy(p => p.LogDate)
                        .ToList();

                    if (bioPunches.Count > 1 &&
                        (bioPunches.Last().LogDate - bioPunches.First().LogDate).TotalMinutes > 1440)
                    {
                        AppLogger.Warn("[Recalc] Invalid biometric span → skipping day");
                        continue;
                    }

                    var events = MergePunchEvents(webPunches, bioPunches);

                    var inEvents = events.Where(e => e.Type == AttendanceConstants.PTCheckIn).Select(e => e.Timestamp).ToList();
                    var outEvents = events.Where(e => e.Type == AttendanceConstants.PTCheckOut).Select(e => e.Timestamp).ToList();

                    DateTime? firstIn = inEvents.Any() ? inEvents.Min() : null;
                    DateTime? lastOut = outEvents.Any() ? outEvents.Max() : null;

                    decimal totalMinutes = 0m;
                    decimal breakMinutes = 0m;
                    decimal workMinutes = 0m;

                    if (firstIn.HasValue && lastOut.HasValue)
                    {
                        var end = lastOut.Value;
                        if (shift.CrossMidnight && end < firstIn.Value)
                            end = end.AddDays(1);

                        if (end > firstIn.Value)
                        {
                            totalMinutes = (decimal)(end - firstIn.Value).TotalMinutes;

                            DateTime? openOut = null;
                            foreach (var ev in events)
                            {
                                if (ev.Type == AttendanceConstants.PTCheckOut && openOut == null)
                                    openOut = ev.Timestamp;
                                else if (ev.Type == AttendanceConstants.PTCheckIn && openOut != null)
                                {
                                    breakMinutes += (decimal)(ev.Timestamp - openOut.Value).TotalMinutes;
                                    openOut = null;
                                }
                            }
                        }
                    }

                    totalMinutes = Math.Clamp(totalMinutes, 0, 1440);
                    breakMinutes = Math.Clamp(breakMinutes, 0, 1440);
                    workMinutes = Math.Max(0, totalMinutes - breakMinutes);

                    // ============================================================
                    // 2️⃣ BASE STATUS FROM WORK HOURS
                    // ============================================================
                    fhStatusId = absentId;
                    shStatusId = absentId;

                    var policy = await _repo.GetPolicyConfigForUserOnDateAsync(userId, d, ct);
                    // ============================================================
                    // ⭐ AUTO-PRESENT (WORKING DAYS ONLY, LEAVE-AWARE)
                    // ============================================================
                    if (IsAutoPresentPolicy(policy) && !isHoliday && !isWeekOff)
                    {
                        leaves = await _repo.GetLeavesForUserOnDateAsync(userId, d, ct);
                        leave = leaves.FirstOrDefault(l =>
                            l.LeaveStatus == LeaveStatusConstants.Approved);

                        if (leave == null)
                        {
                            // No leave → full present
                            fhStatusId = presentId;
                            shStatusId = presentId;
                        }
                        else
                        {
                            // FULL day leave → skip auto-present
                            if (leave.FromDate == leave.ToDate &&
                                leave.FromLeaveDayPart == LeaveDayPartConstants.FullDay)
                            {
                                goto NORMAL_PROCESSING;
                            }

                            // HALF day leave
                            fhStatusId = presentId;
                            shStatusId = presentId;

                            var leaveStatusId =
                                await _repo.GetStatusIdByShortCodeAsync(
                                    leave.LeaveType.ShortCode, ct);

                            if (leave.FromDate == d)
                            {
                                if (leave.FromLeaveDayPart == LeaveDayPartConstants.FirstHalf)
                                    fhStatusId = leaveStatusId;
                                else if (leave.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                                    shStatusId = leaveStatusId;
                            }

                            if (leave.ToDate == d && leave.ToLeaveDayPart.HasValue)
                            {
                                if (leave.ToLeaveDayPart == LeaveDayPartConstants.FirstHalf)
                                    fhStatusId = leaveStatusId;
                                else if (leave.ToLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                                    shStatusId = leaveStatusId;
                            }
                        }

                        finalStatusId =
                            fhStatusId == presentId && shStatusId == presentId
                                ? presentId
                                : fhStatusId == shStatusId
                                    ? fhStatusId
                                    : halfDayId;

                        daily = await _repo.GetDailyAsync(userId, d, ct)
                            ?? new DailyAttendance
                            {
                                UserId = userId,
                                AttendanceDate = d,
                                CreatedBy = userId,
                                IsActive = true
                            };

                        daily.FirstHalfStatusId = fhStatusId;
                        daily.SecondHalfStatusId = shStatusId;
                        daily.AttendanceStatusId = finalStatusId;

                        fhCode = await _repo.GetStatusShortCodeByIdAsync(fhStatusId, ct);
                        shCode = await _repo.GetStatusShortCodeByIdAsync(shStatusId, ct);
                        daily.AttendanceStatusCode = $"{fhCode}{shCode}";

                        daily.CheckInTime = null;
                        daily.CheckOutTime = null;
                        daily.TotalHours = policy!.MinWorkingHours;
                        daily.WorkingHours = policy.MinWorkingHours;
                        daily.BreakHours = 0;
                        daily.IsAutoMarked = true;

                        await _repo.UpsertDailyAsync(daily, ct);
                        continue;
                    }

                NORMAL_PROCESSING:

                    if (policy != null && workMinutes > 0)
                    {
                        decimal fullMin =
                            TimeConversionHelper.DecimalHHmmToMinutes(policy.MinWorkingHours);

                        decimal halfMin =
                            TimeConversionHelper.DecimalHHmmToMinutes(policy.HalfDayThresholdHours);
                        decimal graceMinutes = policy.GracePeriodMinutes;

                        if (workMinutes + graceMinutes >= fullMin)
                        {
                            fhStatusId = presentId;
                            shStatusId = presentId;
                        }
                        else if (workMinutes >= halfMin)
                        {
                            var shiftStart = d.ToDateTime(TimeOnly.FromTimeSpan(shift.StartTime));
                            var shiftEnd = d.ToDateTime(TimeOnly.FromTimeSpan(shift.EndTime));
                            if (shift.CrossMidnight || shiftEnd <= shiftStart)
                                shiftEnd = shiftEnd.AddDays(1);

                            var mid = shiftStart + (shiftEnd - shiftStart) / 2;

                            if (lastOut.HasValue && lastOut.Value <= mid)
                                fhStatusId = presentId;
                            else
                                shStatusId = presentId;
                        }
                    }

                    // ============================================================
                    // 3️⃣ LEAVE OVERRIDE
                    // ============================================================
                    leaves = await _repo.GetLeavesForUserOnDateAsync(userId, d, ct);
                    leave = leaves.FirstOrDefault(l => l.LeaveStatus == LeaveStatusConstants.Approved);

                    if (leave != null)
                    {
                        int leaveStatusId;
                        try
                        {
                            leaveStatusId =
                                await _repo.GetStatusIdByShortCodeAsync(
                                    leave.LeaveType.ShortCode, ct);
                        }
                        catch (InvalidOperationException ex)
                        {
                            AppLogger.Error(
                                $"[Recalc] Leave ShortCode missing in AttendanceStatusMaster | " +
                                $"User={userId} Date={d} Code={leave.LeaveType.ShortCode}", ex);

                            // fallback → mark as Absent or skip leave override
                            leaveStatusId = absentId;
                        }

                        if (leave.FromDate == leave.ToDate &&
                            leave.FromLeaveDayPart == LeaveDayPartConstants.FullDay)
                        {
                            fhStatusId = leaveStatusId;
                            shStatusId = leaveStatusId;
                        }
                        else
                        {
                            if (leave.FromDate == d)
                            {
                                if (leave.FromLeaveDayPart == LeaveDayPartConstants.FirstHalf)
                                    fhStatusId = leaveStatusId;
                                else if (leave.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                                    shStatusId = leaveStatusId;
                            }

                            if (leave.ToDate == d && leave.ToLeaveDayPart.HasValue)
                            {
                                if (leave.ToLeaveDayPart == LeaveDayPartConstants.FirstHalf)
                                    fhStatusId = leaveStatusId;
                                else if (leave.ToLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                                    shStatusId = leaveStatusId;
                            }
                        }
                    }
                    // ============================================================
                    // 3️⃣.5 REGULARIZATION OVERRIDE (APPROVED)
                    // ============================================================
                    var regularization =
                        await _repo.GetApprovedRegularizationAsync(userId, d, ct);

                    if (regularization != null)
                    {
                        // Full day regularization → force PRESENT
                        fhStatusId = presentId;
                        shStatusId = presentId;

                        AppLogger.Info(
                            $"[Recalc] Regularization approved → Marking PRESENT | User={userId} Date={d}");
                    }

                    // ============================================================
                    // 4️⃣ HOLIDAY / WEEKOFF OVERRIDE (STATUS ONLY)
                    // ============================================================
                    if (isHoliday || isWeekOff)
                    {
                        int sid = isHoliday ? holidayId : weekOffId;
                        fhStatusId = sid;
                        shStatusId = sid;
                    }

                    // ============================================================
                    // 5️⃣ WFH OVERRIDE (STATUS ONLY)
                    // ============================================================
                    if (hasWfh)
                    {
                        fhStatusId = wfhId;
                        shStatusId = wfhId;
                    }

                    // ============================================================
                    // 6️⃣ FINAL STATUS
                    // ============================================================

                    // 1️⃣ Holiday
                    if (fhStatusId == holidayId && shStatusId == holidayId)
                    {
                        finalStatusId = holidayId;
                    }
                    // 2️⃣ WeekOff
                    else if (fhStatusId == weekOffId && shStatusId == weekOffId)
                    {
                        finalStatusId = weekOffId;
                    }
                    // 3️⃣ WFH
                    else if (fhStatusId == wfhId && shStatusId == wfhId)
                    {
                        finalStatusId = wfhId;
                    }
                    // 4️⃣ Full Present
                    else if (fhStatusId == presentId && shStatusId == presentId)
                    {
                        finalStatusId = presentId;
                    }
                    // 5️⃣ Full Absent
                    else if (fhStatusId == absentId && shStatusId == absentId)
                    {
                        finalStatusId = absentId;
                    }
                    // 6️⃣ Full Leave (CL+CL, SL+SL, etc.)
                    else if (fhStatusId == shStatusId &&
                             fhStatusId != presentId &&
                             fhStatusId != absentId)
                    {
                        finalStatusId = leaveId;
                    }
                    // 7️⃣ EVERYTHING ELSE → Half Day (STANDARD)
                    else
                    {
                        finalStatusId = halfDayId;
                    }


                    // ============================================================
                    // 7️⃣ AUTO COMP-OFF (HOLIDAY / WEEKOFF WORK)
                    // ============================================================
                    if ((isHoliday || isWeekOff) && workMinutes > 0 && policy != null)
                    {
                        decimal minReq =
                            TimeConversionHelper.DecimalHHmmToMinutes(policy.MinWorkingHours)
                            - policy.GracePeriodMinutes;

                        if (minReq < 0) minReq = 0;

                        if (workMinutes >= minReq)
                        {
                            var existing =
                                await _compOffRepository.GetByUserAndDateAsync(userId, d, ct);

                            if (existing == null)
                            {
                                await _compOffRepository.CreateAsync(
                                    new CompOffMaster
                                    {
                                        UserId = userId,
                                        WorkDate = d,
                                        CompanyId = emp.CompanyId,
                                        BranchId = emp.BranchId ?? 0,
                                        WorkedHours =
                                            TimeConversionHelper.MinutesToDecimalHHmm(workMinutes),
                                        RequiredHours =
                                            TimeConversionHelper.MinutesToDecimalHHmm(minReq),
                                        CreatedBy = userId,
                                        CreatedAt = DateTime.UtcNow,
                                        StatusId =
                                            await _compOffRepository.GetStatusIdByCodeAsync(
                                                AttendanceConstants.Pending, ct),
                                        IsActive = true
                                    },
                                    "Auto-generated from attendance recalculation",
                                    userId,
                                    ct);
                            }
                        }
                    }

                    // ============================================================
                    // 8️⃣ UPSERT DAILY
                    // ============================================================
                    daily = await _repo.GetDailyAsync(userId, d, ct)
                        ?? new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            CreatedBy = userId,
                            IsActive = true
                        };

                    daily.CheckInTime = firstIn.HasValue ? TimeConversionHelper.ToUtcFromLocal(firstIn.Value) : null;
                    daily.CheckOutTime = lastOut.HasValue ? TimeConversionHelper.ToUtcFromLocal(lastOut.Value) : null;
                    daily.TotalHours = TimeConversionHelper.MinutesToDecimalHHmm(totalMinutes);
                    daily.WorkingHours = TimeConversionHelper.MinutesToDecimalHHmm(workMinutes);
                    daily.BreakHours = TimeConversionHelper.MinutesToDecimalHHmm(breakMinutes);
                    daily.FirstHalfStatusId = fhStatusId;
                    daily.SecondHalfStatusId = shStatusId;
                    daily.AttendanceStatusId = finalStatusId;

                    fhCode = await _repo.GetStatusShortCodeByIdAsync(fhStatusId, ct);
                    shCode = await _repo.GetStatusShortCodeByIdAsync(shStatusId, ct);
                    daily.AttendanceStatusCode = $"{fhCode}{shCode}";

                    await _repo.UpsertDailyAsync(daily, ct);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[Recalc][ERROR] User={userId} | Date={d}", ex);
                }
            }

            AppLogger.Info($"[Recalc][COMPLETE] User={userId}");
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
            var attendanceSource = await _me.GetAttendanceSourceAsync(ct);

            if (attendanceSource == AttendanceSource.BiometricOnly)
            {
                throw new InvalidOperationException(
                    "Web attendance is disabled for your company. Please use biometric device.");
            }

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
            var policy = await GetPolicyForTodayAsync(uid, today, ct);

            // Default behavior: location restricted
            bool isLocationRestricted = policy?.IsLocationRestricted ?? true;

            // --- Location enforcement only if restricted ---
            if (isLocationRestricted &&
                (punchTypeCode == AttendanceConstants.PTCheckIn ||
                 punchTypeCode == AttendanceConstants.PTCheckOut))
            {
                if (dto.Latitude is null || dto.Longitude is null)
                    throw new InvalidOperationException(
                        "Latitude and Longitude are mandatory for Check-In and Check-Out.");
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
                    try
                    {
                        var hasBio = await _biometricRepository.HasCheckInAsync(
                                                emp.CompanyId,
                                                emp.BranchId,
                                                empCode,
                                                today,
                                                ct);

                        if (hasBio)
                            throw new InvalidOperationException("Already checked-in (Biometric).");
                    }
                    catch
                    {
                        AppLogger.Error("Biometric database connection error so allowing to web checkin");
                    }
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

                if (isLocationRestricted)
                {
                    if (!isWithinLocation)
                    {
                        bool hasWfh = await _repo.HasApprovedWfhAsync(uid, today, ct);
                        if (!hasWfh)
                            throw new InvalidOperationException(
                                "You are outside the office location. WFH approval required.");
                    }
                }
                else
                {
                    AppLogger.Info(
                        $"[Punch] Location validation skipped (Policy.IsLocationRestricted = false) | User={uid}");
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
                new DailySummaryDto(DateOnly.FromDateTime(DateTime.UtcNow), null, null, null, null, null, 0)
            );
        }

        private async Task ValidateFlowAsync(int uid, string typeCode, DateOnly date, CancellationToken ct)
        {
            var attendanceSource = await _me.GetAttendanceSourceAsync(ct);

            bool biometricAllowed =
                attendanceSource == AttendanceSource.BiometricOnly ||
                attendanceSource == AttendanceSource.Hybrid;

            // Fetch all WEB punches for the date
            var punches = await _repo.ListDayPunchesAsync(uid, date, null, null, null, ct);

            bool hasWebIn = punches.Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn);
            bool hasWebOut = punches.Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckOut);
            bool openBreak = IsOpenBreak(punches);

            // Fetch EMPLOYEE for biometric validation
            var users = await _userManagementService.GetUserListAsync(userId: uid);
            var emp = users.FirstOrDefault();
            var empCode = emp?.EmployeeCode;

            bool hasBioIn = false;

            if (biometricAllowed && !string.IsNullOrWhiteSpace(empCode))
            {
                try
                {
                    var hasBio = await _biometricRepository.HasCheckInAsync(
                        emp.CompanyId,
                        emp.BranchId,
                        empCode,
                        date,
                        ct);
                }
                catch
                {
                    AppLogger.Error("Biometric DB error");
                }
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

            AppLogger.Info($"[RecalcShift] Start | User={userId} | Dates={dates.Count}");

            var emp = (await _userManagementService.GetUserListAsync(userId: userId))
                .FirstOrDefault()
                ?? throw new InvalidOperationException("Employee not found.");
            var attendanceSource = await _companyConfigService.GetAttendanceSourceAsync(emp.CompanyId, ct);
            string empCode = emp.EmployeeCode ?? "";

            // -------- CACHE STATUS IDS --------
            int presentId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Present, ct);
            int absentId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
            int leaveId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Leave, ct);
            int halfDayId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.HalfDay, ct);
            int wfhId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.WorkFromHome, ct);
            int holidayId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Holiday, ct);
            int weekOffId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.WeekOff, ct);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            foreach (var d in dates.OrderBy(x => x))
            {
                List<LeaveTransaction> leaves;
                LeaveTransaction? leave = null;

                int fhStatusId = absentId;
                int shStatusId = absentId;
                int finalStatusId;

                DailyAttendance daily;
                string fhCode;
                string shCode;

                if (d >= today)
                {
                    AppLogger.Info(
                        $"[Recalc][SKIP] Non-past date | User={userId} Date={d}");
                    continue;
                }
                try
                {
                    AppLogger.Info($"[RecalcShift] Processing | User={userId} | Date={d}");

                    var dailyAtt = await _repo.GetDailyAsync(userId, d, ct);
                    if (dailyAtt?.IsManuallyOverridden == true)
                    {
                        AppLogger.Info(
                            $"[Recalc][SKIP] Manual override | User={userId} Date={d}");
                        continue;
                    }

                    if (dailyAtt?.IsFreezed == true)
                    {
                        AppLogger.Info(
                            $"[Recalc][SKIP] Frozen attendance | User={userId} Date={d}");
                        continue;
                    }
                    var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
                    if (shift == null)
                    {
                        AppLogger.Warn("[RecalcShift] No shift → skipping");
                        continue;
                    }

                    bool isHoliday = await _repo.IsHolidayAsync(userId, d, ct);
                    bool isWeekOff = await _repo.IsWeeklyOffAsync(userId, d, ct);
                    bool hasWfh = await _repo.HasApprovedWfhAsync(userId, d, ct);

                    // ============================================================
                    // 1️⃣ PUNCHES → HOURS (ALWAYS)
                    // ============================================================
                    var (windowStart, windowEnd) = GetShiftWindow(d, shift.CrossMidnight);

                    var webPunches = new List<AttendancePunch>();
                    var bioPunches = new List<BiometricPunchDto>();

                    if (attendanceSource == AttendanceSource.WebOnly ||
                        attendanceSource == AttendanceSource.Hybrid)
                    {
                        webPunches =
                            await _repo.ListPunchesBetweenAsync(userId, windowStart, windowEnd, ct);
                    }

                    if ((attendanceSource == AttendanceSource.BiometricOnly ||
                         attendanceSource == AttendanceSource.Hybrid) &&
                        !string.IsNullOrWhiteSpace(empCode))
                    {
                        try
                        {
                            bioPunches = await _biometricRepository.GetLogsBetween(
                                                    emp.CompanyId,
                                                    emp.BranchId,
                                                    empCode,
                                                    windowStart,
                                                    windowEnd,
                                                    ct);
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error("[LiveSummary] Biometric fetch error", ex);
                        }
                    }

                    bioPunches = bioPunches
                        .Where(p => p.LogDate >= windowStart && p.LogDate <= windowEnd)
                        .OrderBy(p => p.LogDate)
                        .ToList();

                    if (bioPunches.Count > 1 &&
                        (bioPunches.Last().LogDate - bioPunches.First().LogDate).TotalMinutes > 1440)
                    {
                        AppLogger.Warn("[RecalcShift] Invalid biometric span → skip");
                        continue;
                    }

                    var events = MergePunchEvents(webPunches, bioPunches);

                    var inEvents = events.Where(e => e.Type == AttendanceConstants.PTCheckIn)
                                          .Select(e => e.Timestamp).ToList();
                    var outEvents = events.Where(e => e.Type == AttendanceConstants.PTCheckOut)
                                          .Select(e => e.Timestamp).ToList();

                    DateTime? firstIn = inEvents.Any() ? inEvents.Min() : null;
                    DateTime? lastOut = outEvents.Any() ? outEvents.Max() : null;

                    decimal totalMinutes = 0m;
                    decimal breakMinutes = 0m;
                    decimal workMinutes = 0m;

                    if (firstIn.HasValue && lastOut.HasValue)
                    {
                        var end = lastOut.Value;
                        if (shift.CrossMidnight && end < firstIn.Value)
                            end = end.AddDays(1);

                        if (end > firstIn.Value)
                        {
                            totalMinutes = (decimal)(end - firstIn.Value).TotalMinutes;

                            DateTime? openOut = null;
                            foreach (var ev in events)
                            {
                                if (ev.Type == AttendanceConstants.PTCheckOut && openOut == null)
                                    openOut = ev.Timestamp;
                                else if (ev.Type == AttendanceConstants.PTCheckIn && openOut != null)
                                {
                                    breakMinutes += (decimal)(ev.Timestamp - openOut.Value).TotalMinutes;
                                    openOut = null;
                                }
                            }
                        }
                    }

                    totalMinutes = Math.Clamp(totalMinutes, 0, 1440);
                    breakMinutes = Math.Clamp(breakMinutes, 0, 1440);
                    workMinutes = Math.Max(0, totalMinutes - breakMinutes);

                    // ============================================================
                    // 2️⃣ BASE STATUS FROM WORKING HOURS
                    // ============================================================
                    fhStatusId = absentId;
                    shStatusId = absentId;

                    var policy = await _repo.GetPolicyConfigForUserOnDateAsync(userId, d, ct);
                    // ============================================================
                    // ⭐ AUTO-PRESENT (WORKING DAYS ONLY, LEAVE-AWARE)
                    // ============================================================
                    if (IsAutoPresentPolicy(policy) && !isHoliday && !isWeekOff)
                    {
                        leaves = await _repo.GetLeavesForUserOnDateAsync(userId, d, ct);
                        leave = leaves.FirstOrDefault(l =>
                            l.LeaveStatus == LeaveStatusConstants.Approved);

                        if (leave == null)
                        {
                            // No leave → full present
                            fhStatusId = presentId;
                            shStatusId = presentId;
                        }
                        else
                        {
                            // FULL day leave → skip auto-present
                            if (leave.FromDate == leave.ToDate &&
                                leave.FromLeaveDayPart == LeaveDayPartConstants.FullDay)
                            {
                                goto NORMAL_PROCESSING;
                            }

                            // HALF day leave
                            fhStatusId = presentId;
                            shStatusId = presentId;

                            var leaveStatusId =
                                await _repo.GetStatusIdByShortCodeAsync(
                                    leave.LeaveType.ShortCode, ct);

                            if (leave.FromDate == d)
                            {
                                if (leave.FromLeaveDayPart == LeaveDayPartConstants.FirstHalf)
                                    fhStatusId = leaveStatusId;
                                else if (leave.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                                    shStatusId = leaveStatusId;
                            }

                            if (leave.ToDate == d && leave.ToLeaveDayPart.HasValue)
                            {
                                if (leave.ToLeaveDayPart == LeaveDayPartConstants.FirstHalf)
                                    fhStatusId = leaveStatusId;
                                else if (leave.ToLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                                    shStatusId = leaveStatusId;
                            }
                        }

                        finalStatusId =
                            fhStatusId == presentId && shStatusId == presentId
                                ? presentId
                                : fhStatusId == shStatusId
                                    ? fhStatusId
                                    : halfDayId;

                        daily = await _repo.GetDailyAsync(userId, d, ct)
                            ?? new DailyAttendance
                            {
                                UserId = userId,
                                AttendanceDate = d,
                                CreatedBy = userId,
                                IsActive = true
                            };

                        daily.FirstHalfStatusId = fhStatusId;
                        daily.SecondHalfStatusId = shStatusId;
                        daily.AttendanceStatusId = finalStatusId;

                        fhCode = await _repo.GetStatusShortCodeByIdAsync(fhStatusId, ct);
                        shCode = await _repo.GetStatusShortCodeByIdAsync(shStatusId, ct);
                        daily.AttendanceStatusCode = $"{fhCode}{shCode}";

                        daily.CheckInTime = null;
                        daily.CheckOutTime = null;
                        daily.TotalHours = policy!.MinWorkingHours;
                        daily.WorkingHours = policy.MinWorkingHours;
                        daily.BreakHours = 0;
                        daily.IsAutoMarked = true;

                        await _repo.UpsertDailyAsync(daily, ct);
                        continue;
                    }

                NORMAL_PROCESSING:

                    if (policy != null && workMinutes > 0)
                    {
                        decimal fullMin =
                            TimeConversionHelper.DecimalHHmmToMinutes(policy.MinWorkingHours);

                        decimal halfMin =
                            TimeConversionHelper.DecimalHHmmToMinutes(policy.HalfDayThresholdHours);
                        decimal graceMinutes = policy.GracePeriodMinutes;
                        if (workMinutes + graceMinutes >= fullMin)
                        {
                            fhStatusId = presentId;
                            shStatusId = presentId;
                        }
                        else if (workMinutes >= halfMin)
                        {
                            var shiftStart = d.ToDateTime(TimeOnly.FromTimeSpan(shift.StartTime));
                            var shiftEnd = d.ToDateTime(TimeOnly.FromTimeSpan(shift.EndTime));
                            if (shift.CrossMidnight || shiftEnd <= shiftStart)
                                shiftEnd = shiftEnd.AddDays(1);

                            var mid = shiftStart + (shiftEnd - shiftStart) / 2;

                            if (lastOut.HasValue && lastOut.Value <= mid)
                                fhStatusId = presentId;
                            else
                                shStatusId = presentId;
                        }
                    }

                    // ============================================================
                    // 3️⃣ LEAVE OVERRIDE
                    // ============================================================
                    leaves = await _repo.GetLeavesForUserOnDateAsync(userId, d, ct);
                    leave = leaves.FirstOrDefault(l => l.LeaveStatus == LeaveStatusConstants.Approved);

                    if (leave != null)
                    {
                        int leaveStatusId;
                        try
                        {
                            leaveStatusId =
                                await _repo.GetStatusIdByShortCodeAsync(
                                    leave.LeaveType.ShortCode, ct);
                        }
                        catch (InvalidOperationException ex)
                        {
                            AppLogger.Error(
                                $"[Recalc] Leave ShortCode missing in AttendanceStatusMaster | " +
                                $"User={userId} Date={d} Code={leave.LeaveType.ShortCode}", ex);

                            // fallback → mark as Absent or skip leave override
                            leaveStatusId = absentId;
                        }


                        if (leave.FromDate == leave.ToDate &&
                            leave.FromLeaveDayPart == LeaveDayPartConstants.FullDay)
                        {
                            fhStatusId = leaveStatusId;
                            shStatusId = leaveStatusId;
                        }
                        else
                        {
                            if (leave.FromDate == d)
                            {
                                if (leave.FromLeaveDayPart == LeaveDayPartConstants.FirstHalf)
                                    fhStatusId = leaveStatusId;
                                else if (leave.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                                    shStatusId = leaveStatusId;
                            }

                            if (leave.ToDate == d && leave.ToLeaveDayPart.HasValue)
                            {
                                if (leave.ToLeaveDayPart == LeaveDayPartConstants.FirstHalf)
                                    fhStatusId = leaveStatusId;
                                else if (leave.ToLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                                    shStatusId = leaveStatusId;
                            }
                        }
                    }

                    // ============================================================
                    // 3️⃣.5 REGULARIZATION OVERRIDE (APPROVED)
                    // ============================================================
                    var regularization =
                        await _repo.GetApprovedRegularizationAsync(userId, d, ct);

                    if (regularization != null)
                    {
                        // Full day regularization → force PRESENT
                        fhStatusId = presentId;
                        shStatusId = presentId;

                        AppLogger.Info(
                            $"[Recalc] Regularization approved → Marking PRESENT | User={userId} Date={d}");
                    }

                    // ============================================================
                    // 4️⃣ HOLIDAY / WEEKOFF OVERRIDE (STATUS ONLY)
                    // ============================================================
                    if (isHoliday || isWeekOff)
                    {
                        int sid = isHoliday ? holidayId : weekOffId;
                        fhStatusId = sid;
                        shStatusId = sid;
                    }

                    // ============================================================
                    // 5️⃣ WFH OVERRIDE
                    // ============================================================
                    if (hasWfh)
                    {
                        fhStatusId = wfhId;
                        shStatusId = wfhId;
                    }

                    // ============================================================
                    // 6️⃣ FINAL STATUS ID (NO MIXED)
                    // ============================================================
                    finalStatusId =
                        fhStatusId == presentId && shStatusId == presentId ? presentId :
                        fhStatusId == absentId && shStatusId == absentId ? absentId :
                        fhStatusId == shStatusId &&
                        fhStatusId != presentId &&
                        fhStatusId != absentId ? leaveId :
                        halfDayId;

                    // ============================================================
                    // 7️⃣ AUTO COMP-OFF (HOLIDAY / WEEKOFF)
                    // ============================================================
                    if ((isHoliday || isWeekOff) && workMinutes > 0 && policy != null)
                    {
                        decimal minReq =
                            TimeConversionHelper.DecimalHHmmToMinutes(policy.MinWorkingHours)
                            - policy.GracePeriodMinutes;

                        if (minReq < 0) minReq = 0;

                        if (workMinutes >= minReq)
                        {
                            var existing =
                                await _compOffRepository.GetByUserAndDateAsync(userId, d, ct);

                            if (existing == null)
                            {
                                await _compOffRepository.CreateAsync(
                                    new CompOffMaster
                                    {
                                        UserId = userId,
                                        WorkDate = d,
                                        CompanyId = emp.CompanyId,
                                        BranchId = emp.BranchId ?? 0,
                                        WorkedHours =
                                            TimeConversionHelper.MinutesToDecimalHHmm(workMinutes),
                                        RequiredHours =
                                            TimeConversionHelper.MinutesToDecimalHHmm(minReq),
                                        CreatedBy = userId,
                                        CreatedAt = DateTime.UtcNow,
                                        StatusId =
                                            await _compOffRepository.GetStatusIdByCodeAsync(
                                                AttendanceConstants.Pending, ct),
                                        IsActive = true
                                    },
                                    "Auto-generated from shift reassignment",
                                    userId,
                                    ct);
                            }
                        }
                    }

                    // ============================================================
                    // 8️⃣ UPSERT DAILY
                    // ============================================================
                    daily = await _repo.GetDailyAsync(userId, d, ct)
                        ?? new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            CreatedBy = userId,
                            IsActive = true
                        };

                    daily.CheckInTime = firstIn.HasValue ? TimeConversionHelper.ToUtcFromLocal(firstIn.Value) : null;
                    daily.CheckOutTime = lastOut.HasValue ? TimeConversionHelper.ToUtcFromLocal(lastOut.Value) : null;
                    daily.TotalHours = TimeConversionHelper.MinutesToDecimalHHmm(totalMinutes);
                    daily.WorkingHours = TimeConversionHelper.MinutesToDecimalHHmm(workMinutes);
                    daily.BreakHours = TimeConversionHelper.MinutesToDecimalHHmm(breakMinutes);
                    daily.FirstHalfStatusId = fhStatusId;
                    daily.SecondHalfStatusId = shStatusId;
                    daily.AttendanceStatusId = finalStatusId;

                    fhCode = await _repo.GetStatusShortCodeByIdAsync(fhStatusId, ct);
                    shCode = await _repo.GetStatusShortCodeByIdAsync(shStatusId, ct);
                    daily.AttendanceStatusCode = $"{fhCode}{shCode}";

                    await _repo.UpsertDailyAsync(daily, ct);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[RecalcShift][ERROR] User={userId} | Date={d}", ex);
                }
            }

            AppLogger.Info($"[RecalcShift] Completed | User={userId}");
            return true;
        }
        public async Task ManualUpdateAttendanceAsync(
    ManualAttendanceUpdateDto dto,
    CancellationToken ct)
        {
            Guard.Positive(dto.UserId, nameof(dto.UserId));

            var daily = await _repo.GetDailyAsync(dto.UserId, dto.AttendanceDate, ct)
                ?? new DailyAttendance
                {
                    UserId = dto.UserId,
                    AttendanceDate = dto.AttendanceDate,
                    CreatedBy = dto.UserId,
                    IsActive = true
                };

            if (daily.IsFreezed)
                throw new InvalidOperationException("Attendance is frozen and cannot be modified.");

            int finalStatusId =
                await ResolveFinalAttendanceStatusAsync(
                    dto.FirstHalfStatusId,
                    dto.SecondHalfStatusId,
                    ct);

            var fhCode =
                await _repo.GetStatusShortCodeByIdAsync(dto.FirstHalfStatusId, ct);
            var shCode =
                await _repo.GetStatusShortCodeByIdAsync(dto.SecondHalfStatusId, ct);
            var editedBy = _me.UserIdInt();

            if (editedBy <= 0)
                throw new UnauthorizedAccessException("User claim is missing");
            daily.FirstHalfStatusId = dto.FirstHalfStatusId;
            daily.SecondHalfStatusId = dto.SecondHalfStatusId;
            daily.AttendanceStatusId = finalStatusId;
            daily.AttendanceStatusCode = $"{fhCode}{shCode}";

            daily.IsManuallyOverridden = true;
            daily.ManualOverrideRemarks = dto.Remarks;
            daily.EditedBy = editedBy;
            daily.EditedAt = DateTime.UtcNow;

            await _repo.UpsertDailyAsync(daily, ct);

            AppLogger.Info(
                $"[HR-MANUAL] Attendance overridden | User={dto.UserId} Date={dto.AttendanceDate}");
        }
        public async Task FreezeAttendanceRangeAsync(
            AttendanceFreezeRequestDto dto,
            CancellationToken ct)
        {
            if (dto.UserIds == null || dto.UserIds.Count == 0)
                throw new ArgumentException("At least one user is required.");

            if (dto.FromDate > dto.ToDate)
                throw new ArgumentException("FromDate cannot be after ToDate.");

            foreach (var userId in dto.UserIds.Distinct())
            {
                Guard.Positive(userId, nameof(userId));

                for (var d = dto.FromDate; d <= dto.ToDate; d = d.AddDays(1))
                {
                    var daily = await _repo.GetDailyAsync(userId, d, ct);
                    var updatedBy = _me.UserIdInt();
                    // If no record exists, create a shell row (important)
                    if (daily == null)
                    {
                        daily = new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            IsActive = true,
                            IsFreezed = true,
                            CreatedBy = updatedBy,
                            CreatedAt = DateTime.UtcNow
                        };

                        await _repo.UpsertDailyAsync(daily, ct);
                        continue;
                    }

                    // Idempotent – already frozen
                    if (daily.IsFreezed)
                        continue;

                    daily.IsFreezed = true;
                    daily.EditedBy = updatedBy;

                    // Optional: freeze reason stored only if manually overridden exists
                    if (!string.IsNullOrWhiteSpace(dto.Remarks))
                        daily.ManualOverrideRemarks = dto.Remarks;

                    await _repo.UpsertDailyAsync(daily, ct);
                }
            }

            AppLogger.Info(
                $"[HR-FREEZE] Users={dto.UserIds.Count} | Range={dto.FromDate}->{dto.ToDate}");
        }
        public async Task<IReadOnlyList<AttendanceFreezeOutDto>>
    ListAttendanceFreezeAsync(
        int? userId,
        bool? isFreezed,
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken ct)
        {
            var records = await _repo.ListFreezeAsync(
                userId,
                isFreezed,
                fromDate,
                toDate,
                ct);

            return records
                .Select(d => new AttendanceFreezeOutDto(
                    d.UserId,
                    d.User.UserName,
                    d.AttendanceDate,
                    d.IsFreezed,
                    d.IsManuallyOverridden,
                    d.ManualOverrideRemarks
                ))
                .ToList();
        }

        public async Task UnfreezeAttendanceRangeAsync(
    AttendanceUnfreezeRequestDto dto,
    CancellationToken ct)
        {
            if (dto.UserIds == null || dto.UserIds.Count == 0)
                throw new ArgumentException("At least one user is required.");

            if (dto.FromDate > dto.ToDate)
                throw new ArgumentException("FromDate cannot be after ToDate.");

            var editedBy = _me.UserIdInt();

            foreach (var userId in dto.UserIds.Distinct())
            {
                Guard.Positive(userId, nameof(userId));

                for (var d = dto.FromDate; d <= dto.ToDate; d = d.AddDays(1))
                {
                    var daily = await _repo.GetDailyAsync(userId, d, ct);

                    if (daily == null || !daily.IsFreezed)
                        continue; // idempotent

                    daily.IsFreezed = false;
                    daily.EditedBy = editedBy;
                    daily.EditedAt = DateTime.UtcNow;

                    if (!string.IsNullOrWhiteSpace(dto.Remarks))
                        daily.ManualOverrideRemarks = dto.Remarks;

                    await _repo.UpsertDailyAsync(daily, ct);
                }
            }

            AppLogger.Info(
                $"[HR-UNFREEZE] Users={dto.UserIds.Count} | Range={dto.FromDate}->{dto.ToDate}");
        }

        private static DateTime ToUtc(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Utc) return dt;
            if (dt.Kind == DateTimeKind.Unspecified) return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
            return dt.ToUniversalTime();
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
        private async Task<PolicyConfigDto?> GetPolicyForTodayAsync(
    int userId,
    DateOnly date,
    CancellationToken ct)
        {
            return await _repo.GetPolicyConfigForUserOnDateAsync(userId, date, ct);
        }
        private static bool IsAutoPresentPolicy(PolicyConfigDto? policy)
    => policy?.IsAutoPresent == true;
        private async Task<int> ResolveFinalAttendanceStatusAsync(
            int firstHalfStatusId,
            int secondHalfStatusId,
            CancellationToken ct)
        {
            if (firstHalfStatusId == secondHalfStatusId)
                return firstHalfStatusId;

            var fh = await _repo.GetStatusAsync(firstHalfStatusId, ct);
            var sh = await _repo.GetStatusAsync(secondHalfStatusId, ct);

            // both present
            if (fh.IsPresent && sh.IsPresent)
                return fh.StatusId;

            // both WFH
            if (fh.IsWfh && sh.IsWfh)
                return fh.StatusId;

            // both non-working (leave / holiday / weekoff / LOP)
            if (IsNonWorking(fh) && IsNonWorking(sh))
            {
                if (fh.IsLeave && sh.IsLeave)
                    return await _repo.GetStatusIdByCodeAsync(
                        AttendanceConstants.Leave, ct);

                if (fh.IsHoliday && sh.IsHoliday)
                    return fh.StatusId;

                if (fh.IsWeekOff && sh.IsWeekOff)
                    return fh.StatusId;

                return await _repo.GetStatusIdByCodeAsync(
                    AttendanceConstants.Leave, ct);
            }

            // mixed working + non-working
            return await _repo.GetStatusIdByCodeAsync(
                AttendanceConstants.HalfDay, ct);
        }

        private static bool IsNonWorking(AttendanceStatusMaster s)
        {
            return s.IsLeave
                || s.IsHoliday
                || s.IsWeekOff
                || s.IsLossOfPay;
        }
    }
}
