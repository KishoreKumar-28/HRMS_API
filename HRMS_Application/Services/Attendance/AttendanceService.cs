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


        public AttendanceService(IAttendanceRepository repo, IBiometricRepository bioRepo, IAttendancePunchRepository punchRepo)
        {
            _repo = repo;
            _bioRepo = bioRepo;
            _punchRepo = punchRepo;
        }
        #region Attendance List
        public async Task<PagedResult<EmployeeAttendanceGroupDto>> GetAttendanceListAsync(
            AttendanceListRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewOwn)
        {
            var companyId = me.CompanyId();
            var branchId = (short)me.BranchId();
            var currentUserId = me.UserIdInt();

            List<int>? employeeIds = null;
            if (canViewAll) employeeIds = req.EmployeeIds?.ToList();
            else if (canViewOwn) employeeIds = new List<int> { currentUserId };
            else if (req.EmployeeIds != null && req.EmployeeIds.Any()) employeeIds = req.EmployeeIds;

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var from = req.FromDate ?? new DateOnly(today.Year, today.Month, 1);
            var to = req.ToDate ?? new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
            if (to >= today) to = today.AddDays(-1);

            // 1. Capture data + search
            var captureData = await _repo.GetCaptureAttendanceAsync(
                companyId, branchId, from, to,
                req.DepartmentId, req.DivisionId, req.DesignationId,
                employeeIds, req.AttendanceStatus, req.RegularizationStatus,
                req.LeaveStatus, req.SearchText, ct);
            var holiday = await _repo.GetHolidaysAsync(
                                0,
                                from,
                                to,
                                ct
                            );

            // Convert to fast lookup
            var holidayDates = holiday
                .Select(h => h.Date)
                .ToHashSet();

            // 2. User list
            var userIds = captureData.Select(x => x.UserId).Distinct().ToList();
            if (employeeIds != null)
            {
                var existing = userIds.Where(x => x.HasValue).Select(x => x.Value).ToHashSet();
                var toAdd = employeeIds
                    .Where(id => !existing.Contains(id))
                    .Select(id => (int?)id);
                userIds.AddRange(toAdd);
            }

            // 3. Shifts
            var assignShifts = userIds.Any()
                ? await _repo.GetAssignShiftsForUsersAsync(userIds, from, to, ct)
                : new Dictionary<int, List<AssignShift>>();

            // 4. Web punches (UTC stored)
            var webPunches = userIds.Any()
                ? await _repo.GetAttendancePunchesForUsersAsync(from, to, userIds, ct)
                : new List<AttendancePunch>();

            var ist = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Convert web punches to IST and group by (user, date)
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

            // 5. Biometric logs (already in LOCAL TIME)
            var empCodeByUser = captureData
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.EmployeeCode).FirstOrDefault() ?? ""
                );

            var empCodes = empCodeByUser.Values.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().ToList();

            // Fetch all logs in range
            var bioLogs = empCodes.Any()
                ? await _bioRepo.GetBiometricLogsForEmployeeCodesAsync(
                    empCodes,
                    from.ToDateTime(TimeOnly.MinValue),
                    to.ToDateTime(new TimeOnly(23, 59, 59)),
                    ct)
                : new List<BiometricPunchDto>();

            // Group ONLY by employee code (correct)
            var bioLogsByEmp = bioLogs
                .GroupBy(b => b.EmployeeCode)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.LogDate).ToList()
                );

            // 6. Capture lookup
            var captureByUserDate = captureData
                .GroupBy(c => (c.UserId, c.AttendanceDate))
                .ToDictionary(g => g.Key, g => g.First());

            var results = new List<EmployeeAttendanceGroupDto>();

            foreach (var userId in userIds.OrderBy(x => x))
            {
                var anyRow = captureData.FirstOrDefault(x => x.UserId == userId);
                var empCode = anyRow?.EmployeeCode ?? empCodeByUser.GetValueOrDefault(userId, "");
                var userName = anyRow?.UserName ?? "";
                var email = anyRow?.Email ?? "";
                var deptName = anyRow?.DepartmentName ?? "";
                var desigName = anyRow?.DesignationName ?? "";
                var divName = anyRow?.DivisionName ?? "";
                var roleName = anyRow?.RoleName ?? "";
                var branchName = anyRow?.BranchName ?? "";
                var companyName = anyRow?.CompanyName ?? "";
                var empTypeName = anyRow?.EmpTypeName ?? "";
                var reportingManager = anyRow?.ReportingManager ?? "";
                var joiningDate = anyRow?.JoiningDate ?? DateOnly.MinValue;

                var items = new List<EmployeeAttendanceItemDto>();
                var effectiveFrom = from < joiningDate ? joiningDate : from;
                // Get biometric logs for this employee
                bioLogsByEmp.TryGetValue(empCode, out var bioForEmp);
                var userLeaves = await _repo.GetLeavesAsync((int)userId, from, to, ct);
                var userDetails = await _repo.GetUserDetailsAsync((int)userId!, ct);
                var policy = userDetails?.EmployeeAttendancePolicies
                                         ?.FirstOrDefault(ep => ep.IsActive)
                                         ?.Policy;
                var leaveRanges = userLeaves
                                    .Select(l => new
                                    {
                                        From = l.FromDate,
                                        To = l.ToDate
                                    })
                                    .ToList();

                for (var day = effectiveFrom; day <= to; day = day.AddDays(1))
                {
                    if (day < joiningDate)
                        continue;

                    // Shift
                    assignShifts.TryGetValue((int)userId, out var shifts);
                    var shift = shifts?.FirstOrDefault(s => s.ShiftDate == day);
                    var isWeekOff = shift?.Shift?.ShiftCode == AttendanceConstants.WeekOffCode;
                    var crossMidnight = shift?.Shift?.CrossMidnight ?? false;

                    // Build local window
                    DateTime localStart, localEnd;

                    if (crossMidnight)
                    {
                        localStart = day.ToDateTime(new TimeOnly(12, 0));     
                        localEnd = day.AddDays(1).ToDateTime(new TimeOnly(12, 0))
                                    .AddTicks(-1);                        
                    }
                    else
                    {
                        localStart = day.ToDateTime(TimeOnly.MinValue);   
                        localEnd = day.ToDateTime(new TimeOnly(23, 59, 59))
                                    .AddTicks(9999);
                    }

                    // Web punches for the day
                    webPunchesMap.TryGetValue(((int UserId, DateOnly))(userId, DateOnly.FromDateTime(localStart.Date)), out var todaysWebRaw);

                    // Convert raw UTC web logs to IST before filtering
                    var todaysWebLogs = todaysWebRaw?
                        .Select(p => new
                        {
                            Raw = p,
                            IST = TimeZoneInfo.ConvertTimeFromUtc(p.PunchDateTime, ist)
                        })
                        .Where(x => x.IST >= localStart && x.IST <= localEnd)
                        .OrderBy(x => x.IST)
                        .ToList();

                    DateTime? webIn = null;
                    DateTime? webOut = null;

                    if (todaysWebLogs != null && todaysWebLogs.Any())
                    {
                        var inPunch = todaysWebLogs.FirstOrDefault(x => x.Raw.PunchType.PunchTypeCode == AttendanceConstants.PTCheckIn);
                        var outPunch = todaysWebLogs.LastOrDefault(x => x.Raw.PunchType.PunchTypeCode == AttendanceConstants.PTCheckOut);

                        webIn = inPunch?.IST;
                        webOut = outPunch?.IST;

                    }

                    // Biometric logs for this emp (already local time)
                    DateTime? bioIn = null;
                    DateTime? bioOut = null;

                    if (bioForEmp != null && bioForEmp.Any())
                    {
                        var todaysBioLogs = bioForEmp
                            .Where(b => b.LogDate >= localStart && b.LogDate <= localEnd)
                            .OrderBy(b => b.LogDate)
                            .ToList();

                        if (todaysBioLogs.Any())
                        {

                            var bioInPunch = todaysBioLogs.FirstOrDefault(b => b.Direction.ToLower() == "in");
                            var bioOutPunch = todaysBioLogs.LastOrDefault(b => b.Direction.ToLower() == "out");

                            bioIn = bioInPunch?.LogDate;
                            bioOut = bioOutPunch?.LogDate;

                        }
                    }

                    // Capture row
                    captureByUserDate.TryGetValue((userId, day), out var capRow);
                    var isHoliday = holidayDates.Contains(day);
                    bool isLeave = leaveRanges.Any(lr => day >= lr.From && day <= lr.To);
                    var totalMin = HoursToMinutes(capRow?.TotalHours);
                    var workMin = HoursToMinutes(capRow?.WorkingHours);
                    
                    decimal policyStandardHours = policy?.StandardWorkingHours ?? 0m;
                    var standardMin = HoursToMinutes(policyStandardHours);

                    var extraMin = Math.Max(0, workMin - standardMin);
                    var extraHours = MinutesToDecimalHHmm(extraMin);
                    var status = capRow?.AttendanceStatus
                                        ?? AttendanceConstants.Absent;
                    if (isHoliday)
                        status = AttendanceConstants.Holiday;
                    else if (isWeekOff)
                        status = AttendanceConstants.WeekOff;
                    else if (isLeave)
                        status = AttendanceConstants.Leave;

                    items.Add(new EmployeeAttendanceItemDto
                    {
                        AttendanceDate = day,
                        ShiftName = shift?.Shift?.ShiftName ?? capRow?.AssignedShiftName ?? "",
                        AttendanceStatus = status ?? "",
                        RegularizationStatus = capRow?.RegularizationStatus ?? "",
                        LeaveStatus = capRow?.LeaveStatus.ToString() ?? "",

                        WebCheckInTime = webIn != null ? TimeZoneInfo.ConvertTimeToUtc(webIn.Value, ist) : null,
                        WebCheckOutTime = webOut != null ? TimeZoneInfo.ConvertTimeToUtc(webOut.Value, ist) : null,

                        BioCheckInTime = bioIn != null ? TimeZoneInfo.ConvertTimeToUtc(bioIn.Value, ist) : null,
                        BioCheckOutTime = bioOut != null ? TimeZoneInfo.ConvertTimeToUtc(bioOut.Value, ist) : null,

                        WorkingHours = capRow?.WorkingHours ?? 0,
                        BreakHours = capRow?.BreakHours ?? 0,
                        ExtraHours = extraHours,
                    });
                }

                // Summary counts EXACTLY as per view (correct logic)
                double presentDays = items.Count(x => x.AttendanceStatus == AttendanceConstants.Present);
                double leaveDays = items.Count(x => x.AttendanceStatus == AttendanceConstants.Leave);
                double weekoffs = items.Count(x => x.AttendanceStatus == AttendanceConstants.WeekOff);
                double holidays = items.Count(x => x.AttendanceStatus == AttendanceConstants.Holiday);
                double lop = items.Count(x => x.LeaveStatus.Contains("LOSS"));

                double total = (to.DayNumber - effectiveFrom.DayNumber) + 1;
                double absent = total - (presentDays + leaveDays + weekoffs + holidays);

                results.Add(new EmployeeAttendanceGroupDto
                {
                    EmployeeCode = empCode,
                    EmployeeName = userName,
                    Email = email,
                    DepartmentName = deptName,
                    DesignationName = desigName,
                    DivisionName = divName,
                    RoleName = roleName,
                    BranchName = branchName,
                    CompanyName = companyName,
                    EmpTypeName = empTypeName,
                    ReportingManager = reportingManager,

                    Present = presentDays,
                    Leave = leaveDays,
                    LOP = lop,
                    Offs = weekoffs,
                    Holiday = holidays,
                    Absent = absent,
                    OdOtOs = items.Count(x => x.AttendanceStatus is "OD" or "OT" or "OS"),

                    Attendance = items.OrderBy(x => x.AttendanceDate).ToList()
                });
            }

            // Pagination
            var page = req.Page <= 0 ? 1 : req.Page;
            var size = req.PageSize <= 0 ? 25 : req.PageSize;

            return new PagedResult<EmployeeAttendanceGroupDto>(
                page, size, results.Count,
                results.OrderBy(r => r.EmployeeCode)
                       .Skip((page - 1) * size)
                       .Take(size)
                       .ToList()
            );
        }

        #endregion

        #region Attendance Summary
        public async Task<PagedResult<AttendanceSummaryDto>> GetSummaryAsync(
            AttendanceSummaryRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewOwn)
        {
            var companyId = me.CompanyId();
            var branchId = (short)me.BranchId();
            int currentUserId = me.UserIdInt();

            List<int>? employeeIds = null;

            if (canViewAll)
            {
                employeeIds = req.EmployeeIds?.ToList();
            }
            else if (canViewOwn && !canViewAll)
            {
                employeeIds = new List<int> { currentUserId };
            }
            else if (req.EmployeeIds != null && req.EmployeeIds.Any())
            {
                employeeIds = req.EmployeeIds.ToList();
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
                    var allWeb = await _punchRepo.ListAllPunchesForUserAsync(userId, ct);
                    var webInWindow = allWeb
                        .Where(p => p.PunchDateTime >= winStart && p.PunchDateTime <= winEnd)
                        .Select(p =>
                        {
                            p.PunchDateTime = DateTime.SpecifyKind(p.PunchDateTime, DateTimeKind.Utc);
                            return p;
                        })
                        .ToList();

                    // 3. BIO punches (stored in IST local time) → convert to UTC
                    var emp = await _repo.GetUserBasicAsync(userId, ct);
                    var empCode = emp?.EmployeeCode ?? "";
                    var bio = await _bioRepo.GetLogsBetween(empCode, winStart, winEnd, ct);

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
    CurrentUserAccessor me,
    CancellationToken ct,
    int? departmentId,
    int? designationId,
    List<int>? employeeIds,
    int page,
    int pageSize,
    string SearchText)
        {
            var companyId = me.CompanyId();
            var branchId = (short)me.BranchId();

            var raw = await _repo.GetLateEarlyReportAsync(
    companyId, branchId, from, to, departmentId, designationId, employeeIds, SearchText, ct);

            var domainList = raw.Select(r => MapToLateEarlyReportDto(r)).ToList();

            int total = domainList.Count();
            var paged = domainList
                .OrderBy(x => x.AttendanceDate)
                .ThenBy(x => x.EmployeeCode)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<LateEarlyReportDto>(page, pageSize, total, paged);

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
                raw.CheckInTime.HasValue
                    ? TimeOnly.FromTimeSpan(raw.CheckInTime.Value)
                    : (TimeOnly?)null,
                raw.CheckOutTime.HasValue
                    ? TimeOnly.FromTimeSpan(raw.CheckOutTime.Value)
                    : (TimeOnly?)null,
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
        private static int HoursToMinutes(decimal? hours)
        {
            if (hours == null || hours <= 0)
                return 0;

            // Whole hours
            int h = (int)Math.Floor(hours.Value);

            // Fractional part represents minutes
            decimal fraction = hours.Value - h;

            // Convert fraction → minutes (base 60, NOT base 100)
            int minutes = (int)Math.Round(fraction * 60m, MidpointRounding.AwayFromZero);

            // Safety clamp
            if (minutes < 0) minutes = 0;
            if (minutes >= 60) minutes = 59;

            return (h * 60) + minutes;
        }

    }
}
