using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Reflection.Metadata;
using System.Data;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Drawing;
using System.Reflection;
using HRMS_Infrastructure.Interfaces.Biometric;
using HRMS_Domain.Models.DTOs.Biometric;
using System.Collections.Generic;
using HRMS_Domain.Utilities.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repo;
        private readonly IBiometricRepository _bioRepo;
        private readonly IAttendancePunchRepository _punchRepo;
        private readonly CurrentUserAccessor _me;


        private readonly IAttendanceRegularizationRepository _regRepo;

        public AttendanceService(
            IAttendanceRepository repo, 
            IBiometricRepository bioRepo, 
            IAttendancePunchRepository punchRepo, 
            IAttendanceRegularizationRepository regRepo,
            CurrentUserAccessor me)
        {
            _repo = repo;
            _bioRepo = bioRepo;
            _punchRepo = punchRepo;
            _regRepo = regRepo;
            _me = me;
        }
        #region Attendance List
        public async Task<PagedResult<EmployeeAttendanceGroupDto>> GetAttendanceListAsync(
            AttendanceListRequestDto req,
            CancellationToken ct,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn)
        {
            var companyId = _me.CompanyId();
            var branchId = (short)_me.BranchId();
            var currentUserId = _me.UserIdInt();

            List<int>? employeeIds = null;

            if (canViewAll)
            {
                employeeIds = req.EmployeeIds?.ToList();
            }
            else if (canViewTeam)
            {
                var teamUserIds = await _me.GetReportingTeamUserIdsAsync(currentUserId, ct);

                if (teamUserIds == null || teamUserIds.Count == 0)
                {
                    return EmptyPaged<EmployeeAttendanceGroupDto>(req.Page, req.PageSize);
                }

                if (req.EmployeeIds?.Any() == true)
                    employeeIds = req.EmployeeIds;
                else
                    employeeIds = teamUserIds;
            }
            else if (canViewOwn)
            {
                employeeIds = new() { currentUserId };
            }


            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var from = req.FromDate ?? new DateOnly(today.Year, today.Month, 1);
            var to = req.ToDate ?? new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
            if (to >= today) to = today.AddDays(-1);

            /* =====================================================
               SOURCE DATA
            ===================================================== */

            var captureData = await _repo.GetCaptureAttendanceAsync(
                companyId, branchId, from, to,
                req.DepartmentId, req.DivisionId, req.DesignationId,
                employeeIds, null, null,
                null, req.SearchText, ct);
            bool hasStatusFilter = !string.IsNullOrWhiteSpace(req.AttendanceStatus) ||
                                    !string.IsNullOrWhiteSpace(req.RegularizationStatus) ||
                                    req.LeaveStatus.HasValue;

            HashSet<int>? eligibleUserIds = null;

            if (hasStatusFilter)
            {
                eligibleUserIds = captureData
                    .Where(x =>
                        (string.IsNullOrWhiteSpace(req.AttendanceStatus) ||
                            x.AttendanceStatus == req.AttendanceStatus) &&
                        (string.IsNullOrWhiteSpace(req.RegularizationStatus) ||
                            x.RegularizationStatus == req.RegularizationStatus) &&
                        (!req.LeaveStatus.HasValue ||
                            x.LeaveStatus == req.LeaveStatus)
                    )
                    .Select(x => (int)x.UserId)
                    .Distinct()
                    .ToHashSet();
            }

            var statusMasters = await _repo.GetAttendanceStatusMastersAsync(ct);
            var statusById = statusMasters.ToDictionary(x => x.StatusId);

            var captureByUserDate = captureData
                .GroupBy(x => (x.UserId, x.AttendanceDate))
                .ToDictionary(g => g.Key, g => g.First());

            var userIds = eligibleUserIds != null
                ? eligibleUserIds.Select(x => (int?)x).ToList()
                : captureData.Select(x => x.UserId).Distinct().ToList();

            /* =====================================================
               SHIFTS + PUNCHES (OLD LOGIC — UNCHANGED)
            ===================================================== */

            var assignShifts = userIds.Any()
                ? await _repo.GetAssignShiftsForUsersAsync(userIds, from, to, ct)
                : new Dictionary<int, List<AssignShift>>();

            var ist = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var (useWeb, useBio) = await ResolvePunchSourceAsync(ct);

            AppLogger.Info($"[AttendanceList] Source | Web={useWeb}, Bio={useBio}");

            var webPunches = (useWeb && userIds.Any())
                ? await _repo.GetAttendancePunchesForUsersAsync(from, to, userIds, ct)
                : new List<AttendancePunch>();


            var webPunchesMap = webPunches
                .GroupBy(p =>
                {
                    var istTime = TimeZoneInfo.ConvertTimeFromUtc(p.PunchDateTime, ist);
                    return (p.UserId, DateOnly.FromDateTime(istTime.Date));
                })
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => TimeZoneInfo.ConvertTimeFromUtc(x.PunchDateTime, ist)).ToList()
                );

            var empCodeByUser = captureData
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.EmployeeCode).FirstOrDefault() ?? string.Empty
                );

            var empCodes = empCodeByUser.Values
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            var bioLogs = new List<BiometricPunchDto>();

            if (useBio && empCodes.Any())
            {
                try
                {
                    bioLogs = await _bioRepo.GetBiometricLogsForEmployeeCodesAsync(
                        companyId,
                        branchId,
                        empCodes,
                        from.ToDateTime(TimeOnly.MinValue),
                        to.ToDateTime(new TimeOnly(23, 59, 59)),
                        ct);

                }
                catch (Exception ex)
                {
                    AppLogger.Error("Error fetching biometric logs", ex);
                }
            }
            var bioLogsByEmp = bioLogs
                .GroupBy(b => b.EmployeeCode)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.LogDate).ToList());

            var results = new List<EmployeeAttendanceGroupDto>();

            /* =====================================================
               USER LOOP
            ===================================================== */

            foreach (var userId in userIds.OrderBy(x => x))
            {
                var userRows = captureData.Where(x => x.UserId == userId).ToList();
                if (!userRows.Any()) continue;

                var u = userRows.First();
                var joiningDate = u.JoiningDate ?? DateOnly.MinValue;
                var effectiveFrom = from < joiningDate ? joiningDate : from;

                decimal present = 0, leave = 0, lop = 0, holiday = 0, weekoff = 0, absent = 0;

                var items = new List<EmployeeAttendanceItemDto>();
                bioLogsByEmp.TryGetValue(u.EmployeeCode ?? "", out var bioForEmp);
                var userDetails = await _repo.GetUserDetailsAsync((int)userId, ct);
                var policy = userDetails?.EmployeeAttendancePolicies
                                         ?.FirstOrDefault(p => p.IsActive)
                                         ?.Policy;

                decimal policyStandardHours = policy?.StandardWorkingHours ?? 0m;


                for (var day = effectiveFrom; day <= to; day = day.AddDays(1))
                {
                    // Optimization: Stop if day exceeds RelievedDate
                    if (userDetails?.RelievedDate != null && day > userDetails.RelievedDate)
                    {
                        continue;
                    }

                    captureByUserDate.TryGetValue((userId, day), out var att);

                    /* ---------------- HALF-DAY COUNTING ---------------- */

                    void CountHalf(int? statusId)
                    {
                        if (!statusId.HasValue) return;
                        if (!statusById.TryGetValue(statusId.Value, out var s)) return;

                        if (s.IsHoliday) holiday += 0.5m;
                        else if (s.IsWeekOff) weekoff += 0.5m;
                        else if (s.IsPresent || s.IsWfh) present += 0.5m;
                        else if (s.IsLeave) leave += 0.5m;
                        else if (s.IsLossOfPay) lop += 0.5m;
                        else if (s.IsAbsent) absent += 0.5m;
                    }

                    if (att != null)
                    {
                        CountHalf(att.FirstHalfStatusId);
                        CountHalf(att.SecondHalfStatusId);
                    }
                    else
                    {
                        absent += 1m;
                    }

                    /* ---------------- SHIFT WINDOW (OLD LOGIC) ---------------- */

                    assignShifts.TryGetValue((int)userId, out var shifts);
                    var shift = shifts?.FirstOrDefault(s => s.ShiftDate == day);
                    var crossMidnight = shift?.Shift?.CrossMidnight ?? false;

                    DateTime localStart, localEnd;

                    if (crossMidnight)
                    {
                        localStart = day.ToDateTime(new TimeOnly(12, 0));
                        localEnd = day.AddDays(1).ToDateTime(new TimeOnly(12, 0)).AddTicks(-1);
                    }
                    else
                    {
                        localStart = day.ToDateTime(TimeOnly.MinValue);
                        localEnd = day.ToDateTime(new TimeOnly(23, 59, 59)).AddTicks(9999);
                    }

                    /* ---------------- WEB PUNCHES ---------------- */

                    webPunchesMap.TryGetValue(
     ((int)userId!, DateOnly.FromDateTime(localStart.Date)),
     out var todaysWebRaw
 );


                    var todaysWebLogs = todaysWebRaw?
                        .Select(p => new
                        {
                            Raw = p,
                            IST = TimeZoneInfo.ConvertTimeFromUtc(p.PunchDateTime, ist)
                        })
                        .Where(x => x.IST >= localStart && x.IST <= localEnd)
                        .OrderBy(x => x.IST)
                        .ToList();

                    DateTime? webIn = todaysWebLogs?
                        .FirstOrDefault(x => x.Raw.PunchType.PunchTypeCode == AttendanceConstants.PTCheckIn)
                        ?.IST;

                    DateTime? webOut = todaysWebLogs?
                        .LastOrDefault(x => x.Raw.PunchType.PunchTypeCode == AttendanceConstants.PTCheckOut)
                        ?.IST;

                    /* ---------------- BIO PUNCHES ---------------- */

                    DateTime? bioIn = null;
                    DateTime? bioOut = null;

                    if (bioForEmp != null)
                    {
                        var todaysBioLogs = bioForEmp
                            .Where(b => b.LogDate >= localStart && b.LogDate <= localEnd)
                            .OrderBy(b => b.LogDate)
                            .ToList();

                        bioIn = todaysBioLogs.FirstOrDefault(b => b.Direction.Equals("in", StringComparison.OrdinalIgnoreCase))?.LogDate;
                        bioOut = todaysBioLogs.LastOrDefault(b => b.Direction.Equals("out", StringComparison.OrdinalIgnoreCase))?.LogDate;
                    }

                    /* ---------------- EXTRA HOURS ---------------- */

                    var workMin = HoursToMinutes(att?.WorkingHours);
                    var standardMin = HoursToMinutes(policyStandardHours);
                    var extraMin = Math.Max(0, workMin - standardMin);
                    var extraHours = MinutesToDecimalHHmm(extraMin);

                    items.Add(new EmployeeAttendanceItemDto
                    {
                        AttendanceDate = day,
                        ShiftName = att?.AssignedShiftName ?? shift?.Shift?.ShiftName ?? "",
                        AttendanceStatus = att?.AttendanceStatus ?? AttendanceConstants.Absent,
                        FirstHalfAttendanceStatus = att?.FirstHalfStatusCode ?? "A",
                        SecondHalfAttendanceStatus = att?.SecondHalfStatusCode ?? "A",
                        AttendanceStatusCode = att?.AttendanceStatusCode ?? "AA",
                        RegularizationStatus = att?.RegularizationStatus ?? "",
                        LeaveStatus = LeaveStatusConstants.ToDisplayText(att?.LeaveStatus ?? -1),

                        WebCheckInTime = webIn != null ? TimeZoneInfo.ConvertTimeToUtc(webIn.Value, ist) : null,
                        WebCheckOutTime = webOut != null ? TimeZoneInfo.ConvertTimeToUtc(webOut.Value, ist) : null,
                        BioCheckInTime = bioIn != null ? TimeZoneInfo.ConvertTimeToUtc(bioIn.Value, ist) : null,
                        BioCheckOutTime = bioOut != null ? TimeZoneInfo.ConvertTimeToUtc(bioOut.Value, ist) : null,

                        WorkingHours = att?.WorkingHours ?? 0,
                        BreakHours = att?.BreakHours ?? 0,
                        ExtraHours = extraHours
                    });
                }

                results.Add(new EmployeeAttendanceGroupDto
                {
                    EmployeeCode = u.EmployeeCode,
                    EmployeeName = u.UserName,
                    Email = u.Email,
                    DepartmentName = u.DepartmentName,
                    DesignationName = u.DesignationName,
                    DivisionName = u.DivisionName,
                    RoleName = u.RoleName,
                    BranchName = u.BranchName,
                    CompanyName = u.CompanyName,
                    EmpTypeName = u.EmpTypeName,
                    ReportingManager = u.ReportingManager,
                    DateOfBirth = userDetails?.PersonalDatumUsers?.FirstOrDefault()?.Dob != null 
                                  ? DateOnly.FromDateTime(userDetails.PersonalDatumUsers.First().Dob.Value) 
                                  : null,
                    DateOfJoining = joiningDate != DateOnly.MinValue ? joiningDate : null,
                    DateOfRelieving = userDetails?.RelievedDate,

                    Present = (double)present,
                    Leave = (double)leave,
                    LOP = (double)lop,
                    Holiday = (double)holiday,
                    Offs = (double)weekoff,
                    Absent = (double)absent,

                    Attendance = items.OrderBy(x => x.AttendanceDate).ToList()
                });
            }

            /* =====================================================
               PAGINATION
            ===================================================== */

            var page = req.Page <= 0 ? 1 : req.Page;
            var size = req.PageSize <= 0 ? 20 : req.PageSize;

            return new PagedResult<EmployeeAttendanceGroupDto>(
                page,
                size,
                results.Count,
                results.Skip((page - 1) * size).Take(size).ToList()
            );
        }

        #endregion

        #region Attendance Summary
        public async Task<PagedResult<AttendanceSummaryDto>> GetSummaryAsync(
            AttendanceSummaryRequestDto req,
            CancellationToken ct,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn)
        {
            var companyId = _me.CompanyId();
            var branchId = (short)_me.BranchId();
            int currentUserId = _me.UserIdInt();

            List<int>? employeeIds = null;
            if (canViewAll)
            {
                employeeIds = req.EmployeeIds?.ToList();
            }
            else if (canViewTeam)
            {
                var teamUserIds = await _me.GetReportingTeamUserIdsAsync(currentUserId, ct);

                if (teamUserIds == null || teamUserIds.Count == 0)
                {
                    return EmptyPaged<AttendanceSummaryDto>(req.Page, req.PageSize);
                }

                if (req.EmployeeIds?.Any() == true)
                    employeeIds = req.EmployeeIds;
                else
                    employeeIds = teamUserIds;
            }
            else if (canViewOwn)
            {
                employeeIds = new() { currentUserId };
            }

            var data = await _repo.GetAttendanceSummaryAsync(
                companyId,
                branchId,
                req.FromDate ?? new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1),
                req.ToDate ?? new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.DaysInMonth(DateTime.UtcNow.Year, DateTime.UtcNow.Month)),
                req.DepartmentId,
                req.DivisionId,
                req.DesignationId,
                employeeIds,
                req.SearchText,
                ct);

            int page = req.Page <= 0 ? 1 : req.Page;
            int pageSize = req.PageSize <= 0 ? 25 : req.PageSize;
            int total = data.Count;

            var paged = data.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return new PagedResult<AttendanceSummaryDto>(page, pageSize, total, paged);
        }
        #endregion

        #region  Attendance Calendar
        public async Task<AttendanceCalendarDto> GetCalendarAsync(int userId, int year, int month, CancellationToken ct)
        {
            var firstDay = new DateOnly(year, month, 1);
            var lastDay = firstDay.AddMonths(1).AddDays(-1);

            var user = await _repo.GetUserJoiningDateAsync(userId, ct);
            var joiningDate = user?.JoiningDate ?? DateOnly.MinValue;

            var shifts = await _repo.GetAssignedShiftsAsync(userId, firstDay, lastDay, ct);
            var attendances = await _repo.GetDailyAttendanceAsync(userId, firstDay, lastDay, ct);
            var holidays = await _repo.GetHolidaysAsync(userId, firstDay, lastDay, ct);
            var leaves = await _repo.GetLeavesAsync(userId, firstDay, lastDay, ct);

            var days = new List<AttendanceDayDto>();

            for (var d = firstDay; d <= lastDay; d = d.AddDays(1))
            {
                string status;

                if (d < joiningDate)
                    continue;
                else
                {
                    var shift = shifts.FirstOrDefault(s => s.ShiftDate == d);
                    var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                    var holiday = holidays.FirstOrDefault(h => h.Date == d);
                    var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);
                    bool isWfh = await _punchRepo.HasApprovedWfhAsync(userId, d, ct);

                    if (holiday != null)
                    {
                        status = AttendanceConstants.Holiday;
                    }
                    else if (d == joiningDate)
                    {
                        status = AttendanceConstants.Joined;
                    }
                    else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
                    {
                        status = AttendanceConstants.WeekOff;
                    }
                    else if (isWfh)
                    {
                        status = AttendanceConstants.WorkFromHome;
                    }
                    else if (leave != null)
                    {
                        bool isSingleDay = leave.FromDate == leave.ToDate;
                        if (isSingleDay)
                        {
                            status = leave.FromLeaveDayPart switch
                            {
                                LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                                LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                                _ => AttendanceConstants.Leave
                            };
                        }
                        else
                        {
                            if (d == leave.FromDate)
                                status = leave.FromLeaveDayPart switch
                                {
                                    LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                                    LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                                    _ => AttendanceConstants.Leave
                                };
                            else if (d == leave.ToDate)
                                status = leave.ToLeaveDayPart switch
                                {
                                    LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                                    LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                                    _ => AttendanceConstants.Leave
                                };
                            else
                                status = AttendanceConstants.Leave;
                        }
                    }
                    else if (d == DateOnly.FromDateTime(DateTime.UtcNow))
                    {
                        status = AttendanceConstants.Today;
                    }
                    else if (d > DateOnly.FromDateTime(DateTime.UtcNow))
                    {
                        status = AttendanceConstants.Upcoming;
                    }
                    else if (att != null)
                    {
                        status = att.AttendanceStatus.StatusCode;
                    }
                    else
                    {
                        status = AttendanceConstants.Absent;
                    }
                }

                days.Add(new AttendanceDayDto(
                    d,
                    d.DayOfWeek.ToString(),
                    shifts.FirstOrDefault(s => s.ShiftDate == d)?.Shift?.ShiftName ?? "",
                    status
                ));
            }

            AppLogger.Info($"[Calendar] Built for User={userId}, Month={month}, Year={year}");
            return new AttendanceCalendarDto(userId, month, year, days);
        }
        #endregion

        #region  Work Schedule
        public async Task<WorkScheduleDto> GetWorkScheduleAsync(int userId, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var weekStart = today.AddDays(-(int)today.DayOfWeek);
            var weekEnd = weekStart.AddDays(6);
            var user = await _repo.GetUserJoiningDateAsync(userId, ct);
            var joiningDate = user?.JoiningDate ?? DateOnly.MinValue;

            var range = GetEffectiveDateRange(weekStart, weekEnd, joiningDate);
            var effectiveFrom = range?.EffectiveFrom ?? weekStart;
            var effectiveTo = range?.EffectiveTo ?? weekEnd;
            var shifts = await _repo.GetAssignedShiftsAsync(userId, weekStart, weekEnd, ct);
            var attendances = await _repo.GetDailyAttendanceAsync(userId, weekStart, weekEnd, ct);
            var holidays = await _repo.GetHolidaysAsync(userId, weekStart, weekEnd, ct);
            var leaves = await _repo.GetLeavesAsync(userId, weekStart, weekEnd, ct);

            var days = new List<WorkScheduleDayDto>();

            for (var d = weekStart; d <= weekEnd; d = d.AddDays(1))
            {
                var shift = shifts.FirstOrDefault(s => s.ShiftDate == d);
                var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                var holiday = holidays.FirstOrDefault(h => h.Date == d);
                var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);
                bool isWfh = await _punchRepo.HasApprovedWfhAsync(userId, d, ct);

                string status;
                string? leaveType = null;
                decimal? workingHours = null;
                if (d < joiningDate)
                {
                    status = string.Empty;
                }
                else if (d == today)
                {
                    status = AttendanceConstants.Today;
                    if (att != null)
                        workingHours = att.WorkingHours;
                }
                else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
                {
                    status = AttendanceConstants.WeekOff;
                }
                else if (isWfh)
                {
                    status = AttendanceConstants.WorkFromHome;
                }
                else if (d > today)
                {
                    status = AttendanceConstants.Upcoming;
                }
                else if (att != null)
                {
                    status = att.AttendanceStatus.StatusCode;
                    workingHours = att.WorkingHours;
                }
                else if (leave != null)
                {
                    status = AttendanceConstants.Leave;
                    leaveType = leave.LeaveType.LeaveTypeName;
                }
                else if (holiday != null)
                {
                    status = AttendanceConstants.Holiday;
                }
                else
                {
                    status = AttendanceConstants.Absent;
                }

                string shiftTime = shift != null
                    ? $"{TimeSpan.FromHours((double)shift.Shift.StartTime):hh\\:mm} - {TimeSpan.FromHours((double)shift.Shift.EndTime):hh\\:mm}"
                    : "";

                days.Add(new WorkScheduleDayDto(
                    d,
                    d.DayOfWeek.ToString(),
                    shift?.Shift.ShiftName ?? "",
                    shiftTime,
                    status,
                    leaveType,
                    workingHours
                ));
            }

            return new WorkScheduleDto(weekStart, weekEnd, days);
        }
        #endregion

        #region  Calendar Roster
        public async Task<List<CalendarRosterDto>> GetCalendarRosterAsync(
            int userId, int year, int month, CancellationToken ct)
        {
            var (useWeb, useBio) = await ResolvePunchSourceAsync(ct);
            var first = new DateOnly(year, month, 1);
            var last = first.AddMonths(1).AddDays(-1);

            var user = await _repo.GetUserJoiningDateAsync(userId, ct);
            var joiningDate = user?.JoiningDate ?? DateOnly.MinValue;

            var shifts = await _repo.GetAssignedShiftsAsync(userId, first, last, ct);
            var attendances = await _repo.GetDailyAttendanceAsync(userId, first, last, ct);
            var holidays = await _repo.GetHolidaysAsync(userId, first, last, ct);
            var leaves = await _repo.GetLeavesAsync(userId, first, last, ct);

            var list = new List<CalendarRosterDto>();
            var range = GetEffectiveDateRange(first, last, joiningDate);
            if (range == null)
                return new List<CalendarRosterDto>();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var ist = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            for (var d = range.Value.EffectiveFrom; d <= range.Value.EffectiveTo; d = d.AddDays(1))
            {
                string status;

                var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                var shift = shifts.FirstOrDefault(s => s.ShiftDate == d);
                var holiday = holidays.FirstOrDefault(h => h.Date == d);
                var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

                // default values
                TimeOnly? checkInFinal = att?.CheckInTime.HasValue == true ? TimeOnly.FromDateTime(att.CheckInTime.Value) : null;
                TimeOnly? checkOutFinal = att?.CheckOutTime.HasValue == true ? TimeOnly.FromDateTime(att.CheckOutTime.Value) : null;

                if (holiday != null)
                    status = AttendanceConstants.Holiday;

                else if (d == joiningDate)
                    status = AttendanceConstants.Joined;

                else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
                    status = AttendanceConstants.WeekOff;

                else if (leave != null)
                {
                    bool isSingleDay = leave.FromDate == leave.ToDate;
                    if (isSingleDay)
                    {
                        status = leave.FromLeaveDayPart switch
                        {
                            LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                            LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                            _ => AttendanceConstants.Leave
                        };
                    }
                    else if (d == leave.FromDate)
                    {
                        status = leave.FromLeaveDayPart switch
                        {
                            LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                            LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                            _ => AttendanceConstants.Leave
                        };
                    }
                    else if (d == leave.ToDate)
                    {
                        status = leave.ToLeaveDayPart switch
                        {
                            LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                            LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                            _ => AttendanceConstants.Leave
                        };
                    }
                    else status = AttendanceConstants.Leave;
                }
                else if (d == today)
                {
                    status = AttendanceConstants.Today;

                    bool crossMidnight = shift?.Shift?.CrossMidnight ?? false;

                    // 1. build window
                    var (winStart, winEnd) = AttendanceMergeHelper.GetShiftWindowStatic(d, crossMidnight);

                    // 2. WEB punches (stored in UTC) – ensure Kind = Utc
                    var allWeb = useWeb
                        ? await _punchRepo.ListPunchesBetweenAsync(userId, winStart, winEnd, ct)
                        : new List<AttendancePunch>();
                    var webInWindow = allWeb
                        .Select(p =>
                        {
                            p.PunchDateTime = DateTime.SpecifyKind(p.PunchDateTime, DateTimeKind.Utc);
                            return p;
                        })
                        .ToList();

                    // 3. BIO punches (stored in IST local time) → convert to UTC
                    var emp = await _repo.GetUserBasicAsync(userId, ct);
                    var empCode = emp?.EmployeeCode ?? "";
                    var bio = new List<BiometricPunchDto>();

                    if (useBio)
                    {
                        try
                        {
                            bio = await _bioRepo.GetLogsBetween(emp.companyId, emp.branchId, empCode, winStart, winEnd, ct);
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error("Error fetching biometric logs for calendar roster", ex);
                        }
                    }


                    var bioAsUtc = bio
                        .Select(b =>
                        {
                            var localIst = DateTime.SpecifyKind(b.LogDate, DateTimeKind.Unspecified);
                            var utc = TimeZoneInfo.ConvertTimeToUtc(localIst, ist);

                            b.LogDate = utc;
                            return b;
                        })
                        .ToList();

                    // 4. Merge punches (now all UTC-normalized)
                    var merged = AttendanceMergeHelper.MergePunchEvents(webInWindow, bioAsUtc);

                    // 5. Convert UTC → IST ONLY for filtering today's entries
                    var todaysMerged = merged
                        .Where(x =>
                        {
                            var istTime = TimeZoneInfo.ConvertTimeFromUtc(x.Timestamp, ist);
                            return DateOnly.FromDateTime(istTime) == d;
                        })
                        .OrderBy(x => x.Timestamp)
                        .ToList();

                    // 6. First check-in (RETURN UTC)
                    var firstIn = todaysMerged
                        .Where(e => e.Type == AttendanceConstants.PTCheckIn)
                        .OrderBy(e => e.Timestamp)
                        .FirstOrDefault();

                    if (firstIn != null)
                    {
                        checkInFinal = TimeOnly.FromDateTime(firstIn.Timestamp);
                    }

                    // 7. Last check-out (RETURN UTC)
                    var lastOut = todaysMerged
                        .Where(e => e.Type == AttendanceConstants.PTCheckOut)
                        .OrderByDescending(e => e.Timestamp)
                        .FirstOrDefault();

                    if (lastOut != null)
                    {
                        checkOutFinal = TimeOnly.FromDateTime(lastOut.Timestamp);
                    }
                }

                else if (d > today)
                    status = AttendanceConstants.Upcoming;

                else if (att != null)
                    status = att.AttendanceStatus.StatusCode;

                else
                    status = AttendanceConstants.Absent;

                var shiftName = shift?.Shift?.ShiftName ?? "";

                list.Add(new CalendarRosterDto(
                    d,
                    d.DayOfWeek.ToString(),
                    shiftName,
                    checkInFinal,
                    checkOutFinal,
                    status
                ));
            }

            return list;
        }
        #endregion

        #region Late/Early Report
        public async Task<PagedResult<LateEarlyReportDto>> GetLateEarlyReportAsync(
            DateOnly from,
            DateOnly to,
            CancellationToken ct,
            int? departmentId,
            int? designationId,
            List<int>? employeeIds,
            int page,
            int pageSize,
            string searchText,
            bool canViewAll,
            bool canViewTeam)
        {
            var companyId = _me.CompanyId();
            var branchId = (short)_me.BranchId();
            var currentUserId = _me.UserIdInt();

            List<int>? scopedEmployeeIds = null;

            if (canViewAll)
            {
                // HR / Admin: unrestricted
                scopedEmployeeIds = employeeIds;
            }
            else if (canViewTeam)
            {
                // Manager: if employeeIds are provided, trust request
                if (employeeIds?.Any() == true)
                {
                    scopedEmployeeIds = employeeIds;
                }
                else
                {
                    var teamUserIds = await _me.GetReportingTeamUserIdsAsync(currentUserId, ct);

                    if (teamUserIds == null || teamUserIds.Count == 0)
                        return EmptyPaged<LateEarlyReportDto>(page, pageSize);

                    scopedEmployeeIds = teamUserIds;
                }
            }
            else
            {
                // No permission
                return EmptyPaged<LateEarlyReportDto>(page, pageSize);
            }

            var raw = await _repo.GetLateEarlyReportAsync(
                companyId,
                branchId,
                from,
                to,
                departmentId,
                designationId,
                scopedEmployeeIds,
                searchText,
                ct);

            var mapped = raw
                .Select(MapToLateEarlyReportDto)
                .ToList();

            var total = mapped.Count;

            var paged = mapped
                .OrderBy(x => x.AttendanceDate)
                .ThenBy(x => x.EmployeeCode)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<LateEarlyReportDto>(
                page <= 0 ? 1 : page,
                pageSize <= 0 ? 20 : pageSize,
                total,
                paged
            );
        }

        #endregion

        /// <summary>
        /// Adjusts the date range based on employee joining date.
        /// Ensures reports never generate data before the employee joined.
        /// </summary>
        private static (DateOnly EffectiveFrom, DateOnly EffectiveTo)? GetEffectiveDateRange(
            DateOnly? fromDate,
            DateOnly? toDate,
            DateOnly joiningDate)
        {
            if (fromDate == null || toDate == null)
                return null;

            var from = fromDate.Value;
            var to = toDate.Value;

            // Adjust start date based on joining date
            var effectiveFrom = joiningDate > from ? joiningDate : from;

            // Skip if employee joined after the selected range
            if (effectiveFrom > to)
                return null;

            return (effectiveFrom, to);
        }
        private LateEarlyReportDto MapToLateEarlyReportDto(LateEarlyReportRawDto raw)
        {
            return new LateEarlyReportDto(
                raw.UserId,
                raw.EmployeeCode,
                raw.EmployeeName,
                DateOnly.FromDateTime(raw.AttendanceDate),
                raw.CheckInTime,
                raw.CheckOutTime,
                raw.TotalHours,
                raw.WorkingHours,
                raw.AttendanceStatus,
                raw.IsLate,
                raw.IsEarly,
                raw.LateBy,
                raw.LeftEarlyBy,
                raw.RegularizationStatus,
                raw.RegularizationReason,
                raw.DepartmentName,
                raw.DesignationName,
                raw.DivisionName,
                raw.Shift
            );
        }
        public static int DecimalHHmm_ToMinutes(decimal hhmm)
        {
            int hours = (int)Math.Floor(hhmm);
            int minutes = (int)((hhmm - hours) * 100);
            return (hours * 60) + minutes;
        }
        public static decimal MinutesToDecimalHHmm(decimal totalMinutes)
        {
            if (totalMinutes <= 0) return 0m;
            var hours = (int)(totalMinutes / 60m);
            var minutes = (int)(decimal.Remainder(totalMinutes, 60m));
            if (minutes < 0) minutes = 0;
            decimal formatted = hours + (minutes / 100m);
            return Math.Round(formatted, 2, MidpointRounding.AwayFromZero);
        }
        private static int HoursToMinutes(decimal? hhmm)
        {
            if (hhmm == null || hhmm <= 0)
                return 0;

            int hours = (int)Math.Floor(hhmm.Value);

            // HH.MM → minutes (base 100)
            int minutes = (int)Math.Round((hhmm.Value - hours) * 100m);

            if (minutes < 0) minutes = 0;
            if (minutes >= 60) minutes = 59;

            return (hours * 60) + minutes;
        }
        private async Task<(bool useWeb, bool useBio)> ResolvePunchSourceAsync(
    CancellationToken ct)
        {
            var source = await _me.GetAttendanceSourceAsync(ct);

            return source switch
            {
                AttendanceSource.WebOnly => (true, false),
                AttendanceSource.BiometricOnly => (false, true),
                AttendanceSource.Hybrid => (true, true),
                _ => (true, true)
            };
        }
        private static PagedResult<T> EmptyPaged<T>(int page, int pageSize)
        {
            return new PagedResult<T>(
                page <= 0 ? 1 : page,
                pageSize <= 0 ? 20 : pageSize,
                0,
                Array.Empty<T>()
            );
        }

            public async Task<PagedResult<RegularizationReportDto>> GetRegularizationReportAsync(
            AttendanceSummaryRequestDto req,
            CancellationToken ct,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn)
        {
            var companyId = _me.CompanyId();
            var branchId = (short)_me.BranchId();
            var currentUserId = _me.UserIdInt();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var from = req.FromDate ?? new DateOnly(today.Year, today.Month, 1);
            var to = req.ToDate ?? new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));

            // 1. Resolve eligible user Ids
            List<int>? employeeIds = null;
            if (canViewAll)
            {
                employeeIds = req.EmployeeIds?.ToList();
            }
            else if (canViewTeam)
            {
                var teamUserIds = await _me.GetReportingTeamUserIdsAsync(currentUserId, ct);
                if (teamUserIds == null || !teamUserIds.Any())
                    return new PagedResult<RegularizationReportDto>(1, req.PageSize, 0, new List<RegularizationReportDto>());

                if (req.EmployeeIds?.Any() == true)
                    employeeIds = req.EmployeeIds.Intersect(teamUserIds).ToList();
                else
                    employeeIds = teamUserIds;
            }
            else if (canViewOwn)
            {
                employeeIds = new() { currentUserId };
            }

            // 2. Fetch User Details (Base set of users)
            // reusing GetUsersForReportAsync from Repo
            var users = await _repo.GetUsersForReportAsync(
                companyId, branchId, ct,
                from, to, // Pass date range
                req.DepartmentId,
                req.DivisionId,
                req.DesignationId,
                null, 
                req.SearchText);
            
            // Filter by Resolved Employee IDs if any
            if (employeeIds != null && employeeIds.Any())
            {
                users = users.Where(u => employeeIds.Contains(u.UserId)).ToList();
            }

            // Filter by Designation if provided (as Repo method parameter is optional but DTO has it)
            if (req.DesignationId.HasValue)
            {
                // This might need a separate fetch or client-side filter if GetUsers... doesn't return DesignationId
                // Assuming UserBasicDto might not have DesignationId, we might need to rely on what we have. 
                // However, let's proceed with the filtered list we have. 
                // Ideally, we should pass DesignationId to GetUsersByCompanyBranchAsync if supported or filter client side
            }
            var targetUserIds = users.Select(u => u.UserId).ToList();

            if (!targetUserIds.Any()) 
                 return new PagedResult<RegularizationReportDto>(1, req.PageSize, 0, new List<RegularizationReportDto>());

            // 3. Fetch Regularization Requests for these users in date range
            var regRequests = await _regRepo.QueryAsync(ct);
            var filteredRegs = await regRequests
                                .Where(r => targetUserIds.Contains(r.UserId) && 
                                            r.AttendanceDate >= from && r.AttendanceDate <= to)
                                .Select(r => new { r.UserId, r.Status.StatusCode })
                                .ToListAsync(ct);

            // 4. Fetch 'Pending with Employee' (Absent/Eligible days without regularization)
            // We use GetCaptureAttendanceAsync to get daily statuses
            var dailyStats = await _repo.GetCaptureAttendanceAsync(
                companyId, branchId, from, to,
                req.DepartmentId, req.DivisionId, req.DesignationId,
                targetUserIds, 
                null, null, null, null, ct);
            
            // Pending with Employee logic:
            // Status is Absent OR (FirstHalf Absent OR SecondHalf Absent) 
            // AND No Regularization Request exists for that date
            
            // Get existing regularization dates per user
            var regDatesByUser = await regRequests
                .Where(r => targetUserIds.Contains(r.UserId) && r.AttendanceDate >= from && r.AttendanceDate <= to)
                .Select(r => new { r.UserId, r.AttendanceDate })
                .ToListAsync(ct);
            
            var existingRegKeys = new HashSet<(int, DateOnly)>(regDatesByUser.Select(x => (x.UserId, x.AttendanceDate)));

            // Count eligible days not in existingRegKeys
            // Identifying "Absent" or "Half Absent" that needs regularization
            // Using Status Codes from Constants: 'A' is Absent generally. 
            // We also check for 'FirstHalf'/'SecondHalf' absence if applicable, but usually 'Absent' covers full day.
            
            // Using a simplified check: If AttendanceStatus is 'Absent' (A) OR 'First Half Absent' etc.
            // Let's rely on StatusCode or ID if possible. 
            
            var pendingWithEmpCounts = dailyStats
                .Where(d => d.UserId.HasValue && d.AttendanceDate.HasValue && !existingRegKeys.Contains((d.UserId.Value, d.AttendanceDate.Value)))
                .Where(d => d.AttendanceStatusCode == AttendanceConstants.Absent || 
                            d.FirstHalfStatusCode == AttendanceConstants.Absent || 
                            d.SecondHalfStatusCode == AttendanceConstants.Absent) 
                 // Note: Logic might need refinement based on exact "Need Regularization" definition
                 // For now, Absent matches the typical case.
                .GroupBy(d => d.UserId)
                .ToDictionary(g => (int)g.Key, g => g.Count());


            // 5. Aggregate
            var final = new List<RegularizationReportDto>();

            foreach(var u in users)
            {
                var userRegs = filteredRegs.Where(r => r.UserId == u.UserId).ToList();
                
                int pendingAppraiser = userRegs.Count(x => x.StatusCode == AttendanceConstants.Pending);
                int approved = userRegs.Count(x => x.StatusCode == AttendanceConstants.Approved);
                int rejected = userRegs.Count(x => x.StatusCode == AttendanceConstants.Rejected);
                int pendingEmp = pendingWithEmpCounts.GetValueOrDefault(u.UserId, 0);

                if (pendingAppraiser == 0 && approved == 0 && rejected == 0 && pendingEmp == 0)
                    continue; // Skip valid employees with no activity? Or show all? Usually show active.
                              // User request implies "Report", usually containing relevant rows. 
                              // If valid employee has 0 for all, maybe skip. But to be safe let's include if they match filter.
                              
                final.Add(new RegularizationReportDto(
                    u.EmployeeCode ?? "",
                    u.UserName ?? "",
                    u.DateOfBirth,
                    u.BranchName ?? "",
                    u.Grade ?? "",
                    u.SubFunction ?? "",
                    u.DesignationName ?? "",
                    pendingEmp,
                    pendingAppraiser,
                    approved,
                    rejected
                ));
            }

            // 6. Pagination on Result
             int page = req.Page <= 0 ? 1 : req.Page;
             int pageSize = req.PageSize <= 0 ? 25 : req.PageSize;
             
             var pagedItems = final
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<RegularizationReportDto>(page, pageSize, final.Count, pagedItems);
        }

        #region Leave Balance Report
        public async Task<PagedResult<LeaveBalanceReportDto>> GetLeaveBalanceReportAsync(
            AttendanceSummaryRequestDto req,
            CancellationToken ct,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn)
        {
            var companyId = _me.CompanyId();
            var branchId = (short)_me.BranchId();
            var currentUserId = _me.UserIdInt();

            // 1. Resolve Dates and Years
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var from = req.FromDate ?? new DateOnly(today.Year, today.Month, 1);
            var to = req.ToDate ?? new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
            
            var years = new List<int>();
            for (int y = from.Year; y <= to.Year; y++)
            {
                years.Add(y);
            }

            // 2. Fetch Users (Apply Filters)
            // Determining permission scope for fetching users
            List<int>? permittedIds = null;
            if (canViewAll) { permittedIds = req.EmployeeIds; }
            else if (canViewTeam)
            {
                var teamIds = await _me.GetReportingTeamUserIdsAsync(currentUserId, ct);
                permittedIds = req.EmployeeIds?.Intersect(teamIds).ToList() ?? teamIds;
                if (!permittedIds.Any()) return EmptyPaged<LeaveBalanceReportDto>(req.Page, req.PageSize);
            }
            else if (canViewOwn)
            {
                permittedIds = new List<int> { currentUserId };
            }

            var allUsers = await _repo.GetUsersForReportAsync(
                companyId, branchId, ct,
                from, to, 
                req.DepartmentId, req.DivisionId, req.DesignationId,
                permittedIds, req.SearchText);

            // 3. Paginate Users
            var page = req.Page <= 0 ? 1 : req.Page;
            var size = req.PageSize <= 0 ? 25 : req.PageSize;
            var totalUsers = allUsers.Count;
            var pagedUsers = allUsers.Skip((page - 1) * size).Take(size).ToList();
            
            if (!pagedUsers.Any()) 
                return new PagedResult<LeaveBalanceReportDto>(page, size, totalUsers, new List<LeaveBalanceReportDto>());

            var userIds = pagedUsers.Select(u => u.UserId).ToList();

            // 4. Fetch Data (Entitlements for ALL involved years)
            var entitlements = await _repo.GetLeaveEntitlementsForReportAsync(
                companyId, branchId, years, ct, employeeIds: userIds);
            
            // Transactions from Start (FromDate or Start of First Year?) 
            // Better to fetch from FromDate? 
            // Issue: Opening Balance calculation needs usage *before* FromDate relative to the Entitlement Year start.
            // If report is 2025-2026.
            // Entitlements: 2025, 2026.
            // Opening Balance (at 2025-01-01) for 2025 Entitlement needs usage before 2025-01-01 (should be 0 for 2025 record).
            // But if FromDate is 2025-06-01:
            // Opening = Entitlement(2025) - Usage(2025-01-01 to 2025-05-31).
            // So we DO need transactions from Start of First Entitlement Year.
            var minYear = years.Min();
            var rangeStart = new DateOnly(minYear, 1, 1);
            
            var transactions = await _repo.GetLeaveTransactionsForReportAsync(
                companyId, branchId, rangeStart, to, ct, employeeIds: userIds);

            // 5. Build Report
            var result = new List<LeaveBalanceReportDto>();

            foreach (var u in pagedUsers)
            {
                var empEntitlements = entitlements.Where(e => e.EmpId == u.UserId).ToList();
                var empTrans = transactions.Where(t => t.EmpId == u.UserId).ToList();

                // Get distinct leave types across all years for this user
                var leaveTypeIds = empEntitlements.Select(e => e.LeaveTypeId).Distinct().ToList();

                foreach (var ltid in leaveTypeIds)
                {
                    var entList = empEntitlements.Where(e => e.LeaveTypeId == ltid).OrderBy(e => e.Year).ToList();
                    var leaveTypeName = entList.First().LeaveType.LeaveTypeName;

                    // Determine Opening Balance from the Earliest Entitlement involved
                    // Ideally the one covering 'from' date.
                    // If FromDate is 2025-12-31, we need 2025 entitlement.
                    var startEnt = entList.FirstOrDefault(e => e.Year == from.Year) ?? entList.FirstOrDefault();
                    
                    // Determine Closing Balance from the Latest Entitlement involved
                    // Ideally the one covering 'to' date.
                    var endEnt = entList.FirstOrDefault(e => e.Year == to.Year) ?? entList.LastOrDefault();

                    if (startEnt == null || endEnt == null) continue;

                    // --- Calculate Opening Balance (at 'from') ---
                    decimal opening = 0;
                    decimal usedBeforeFrom = 0;

                    // Filter transactions relevant to StartEnt (same LeaveType)
                    // Usage strictly BEFORE 'from' date
                    var transForType = empTrans
                        .Where(t => t.LeaveTypeId == ltid && t.LeaveStatus == LeaveStatusConstants.Approved)
                        .ToList();

                    // Calculate usage before 'from' date (limited to start of startEnt year usually)
                    // If startEnt Year is 2025, usage should be counted from 2025-01-01 to FromDate.
                    var startEntYearStart = new DateOnly(startEnt.Year, 1, 1);
                    
                    // Helper to sum days
                    decimal GetUsage(DateOnly d1, DateOnly d2)
                    {
                        if (d1 > d2) return 0;
                        decimal sum = 0;
                        foreach (var t in transForType)
                        {
                            for (var d = t.FromDate; d <= t.ToDate; d = d.AddDays(1))
                            {
                                if (d >= d1 && d <= d2)
                                {
                                    decimal val = 1;
                                    if (d == t.FromDate && t.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf) val = 0.5m;
                                    else if (d == t.ToDate && t.ToLeaveDayPart == LeaveDayPartConstants.FirstHalf) val = 0.5m;
                                    sum += val;
                                }
                            }
                        }
                        return sum;
                    }

                    usedBeforeFrom = GetUsage(startEntYearStart, from.AddDays(-1));
                    
                    if (startEnt.MonthAllocation > 0)
                    {
                         // Monthly Accrual: Open at Start of Month of 'from' date?
                         // If from is 2025-12-31. Month 12.
                         // Accrued = CF + MA * 12.
                         // Opening = Accrued - Used.
                         decimal accrued = (startEnt.CarryForward ?? 0) + (startEnt.MonthAllocation.Value * from.Month);
                         opening = accrued - usedBeforeFrom;
                    }
                    else
                    {
                         opening = startEnt.TotalAllocated - usedBeforeFrom;
                    }

                    // --- Calculate Closing Balance (at 'to') ---
                    // This refers to the EndEnt year.
                    decimal closing = 0;
                    
                    // We need usage for EndEnt year up to 'to' date.
                    var endEntYearStart = new DateOnly(endEnt.Year, 1, 1);
                    decimal usedForEndYear = GetUsage(endEntYearStart, to); 
                    
                    if (endEnt.MonthAllocation > 0)
                    {
                         decimal accrued = (endEnt.CarryForward ?? 0) + (endEnt.MonthAllocation.Value * to.Month);
                         closing = accrued - usedForEndYear;
                    }
                    else
                    {
                         closing = endEnt.TotalAllocated - usedForEndYear;
                    }

                    // --- Availed in Period ---
                    decimal availedInPeriod = GetUsage(from, to);

                    result.Add(new LeaveBalanceReportDto(
                        u.UserId,
                        u.EmployeeCode,
                        u.UserName,
                        u.DateOfJoining,
                        u.BranchName,
                        u.Grade,
                        u.SubFunction,
                        u.DesignationName,
                        leaveTypeName,
                        Math.Max(0, opening),
                        availedInPeriod,
                        Math.Max(0, closing)
                    ));
                }
            }

            return new PagedResult<LeaveBalanceReportDto>(page, size, totalUsers, result);
        }
        #endregion
    }
}
