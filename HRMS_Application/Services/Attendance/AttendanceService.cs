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

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repo;

        public AttendanceService(IAttendanceRepository repo)
        {
            _repo = repo;
        }

        public Task<byte[]> GenerateExportFileAsync<T>(IReadOnlyList<T> data, string format, string reportType, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<AttendanceListItemDto>> GetAttendanceListAsync(AttendanceListRequestDto req, CurrentUserAccessor me, CancellationToken ct, bool canViewAll, bool canViewOwn)
        {
            throw new NotImplementedException();
        }
        #region Attendance List
        //public async Task<PagedResult<AttendanceListItemDto>> GetAttendanceListAsync(
        //    AttendanceListRequestDto req,
        //    CurrentUserAccessor me,
        //    CancellationToken ct,
        //    bool canViewAll,
        //    bool canViewOwn)
        //{
        //    var qry = await _repo.QueryDailyAttendanceAsync(ct);
        //    int currentUserId = me.UserIdInt();

        //    if (canViewAll)
        //    {
        //        qry = qry.Where(a => a.User.CompanyId == me.CompanyId() && a.User.BranchId == me.BranchId());
        //    }
        //    else if (canViewOwn)
        //    {
        //        qry = qry.Where(a => a.UserId == currentUserId);
        //    }
        //    else
        //    {
        //        throw new UnauthorizedAccessException("You do not have permission to view attendance.");
        //    }

        //    var users = await _repo.GetUsersByCompanyBranchAsync(
        //        me.CompanyId(),
        //        (short)me.BranchId(),
        //        ct,
        //        userId: req.UserId,
        //        departmentId: req.DepartmentId,
        //        divisionId: req.DivisionId,
        //        employeeCode: req.EmployeeCode,
        //        searchText: req.SearchText);

        //    if (!users.Any())
        //        return new PagedResult<AttendanceListItemDto>(req.Page, req.PageSize, 0, new List<AttendanceListItemDto>());

        //    var userIds = users.Select(u => u.UserId).ToList();

        //    qry = qry.Where(a => userIds.Contains(a.UserId));

        //    if (req.FromDate == null || req.ToDate == null)
        //    {
        //        var today = DateTime.UtcNow;
        //        req = req with
        //        {
        //            FromDate = new DateOnly(today.Year, today.Month, 1),
        //            ToDate = new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month))
        //        };
        //    }

        //    var todayDate = DateOnly.FromDateTime(DateTime.UtcNow);
        //    var effectiveTo = req.ToDate.Value >= todayDate ? todayDate.AddDays(-1) : req.ToDate.Value;
        //    qry = qry.Where(a => a.AttendanceDate >= req.FromDate.Value && a.AttendanceDate <= effectiveTo);

        //    var records = await qry
        //        .Include(a => a.User)
        //        .Include(a => a.AttendanceStatus)
        //        .ToListAsync(ct);

        //    var days = new List<AttendanceListItemDto>();

        //    foreach (var user in users)
        //    {
        //        var joinDate = user.JoiningDate ?? req.FromDate.Value;

        //        var range = GetEffectiveDateRange(req.FromDate, effectiveTo, joinDate);
        //        if (range == null)
        //            continue;

        //        var userSpecificReq = req with { FromDate = range.Value.EffectiveFrom };
        //        await BuildAttendanceForUserAsync(user.UserId, userSpecificReq, range.Value.EffectiveTo, ct, days);
        //    }

        //    int page = req.Page <= 0 ? 1 : req.Page;
        //    int pageSize = req.PageSize <= 0 ? 25 : req.PageSize;
        //    int total = days.Count;

        //    var paged = days
        //        .OrderBy(x => x.EmployeeCode)
        //        .ThenBy(x => x.AttendanceDate)
        //        .Skip((page - 1) * pageSize)
        //        .Take(pageSize)
        //        .ToList();

        //    return new PagedResult<AttendanceListItemDto>(page, pageSize, total, paged);
        //}

        public Task<AttendanceCalendarDto> GetCalendarAsync(int userId, int year, int month, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<List<CalendarRosterDto>> GetCalendarRosterAsync(int userId, int year, int month, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<LateEarlyReportDto>> GetLateEarlyReportAsync(DateOnly from, DateOnly to, CurrentUserAccessor me, CancellationToken ct, int page, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<AttendanceSummaryDto>> GetSummaryAsync(AttendanceSummaryRequestDto req, CurrentUserAccessor me, CancellationToken ct, bool canViewAll, bool canViewOwn)
        {
            throw new NotImplementedException();
        }

        public Task<WorkScheduleDto> GetWorkScheduleAsync(int userId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
        #endregion

        //    private async Task BuildAttendanceForUserAsync(
        //        int userId,
        //        AttendanceListRequestDto req,
        //        DateOnly effectiveTo,
        //        CancellationToken ct,
        //        List<AttendanceListItemDto> days)
        //    {
        //        if (req.FromDate == null)
        //            throw new ArgumentNullException(nameof(req.FromDate), "FromDate cannot be null.");

        //        var attendances = await _repo.GetDailyAttendanceAsync(userId, req.FromDate.Value, effectiveTo, ct);
        //        var shifts = await _repo.GetAssignedShiftsAsync(userId, req.FromDate.Value, effectiveTo, ct);
        //        var holidays = await _repo.GetHolidaysAsync(userId, req.FromDate.Value, effectiveTo, ct);
        //        var leaves = await _repo.GetLeavesAsync(userId, req.FromDate.Value, effectiveTo, ct);
        //        var userBasic = await _repo.GetUserBasicAsync(userId, ct);

        //        for (var d = req.FromDate.Value; d <= effectiveTo; d = d.AddDays(1))
        //        {
        //            var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
        //            var shift = shifts.FirstOrDefault(s => s.ShiftDate == d);
        //            var holiday = holidays.FirstOrDefault(h => h.Date == d);
        //            var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

        //            string status;
        //            string regStatus = "";
        //            string leaveApproved = "";

        //            if (holiday != null)
        //                status = AttendanceConstants.Holiday;
        //            else if (shift?.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
        //                status = AttendanceConstants.WeekOff;
        //            else if (leave != null)
        //            {
        //                status = AttendanceConstants.Leave;
        //                leaveApproved = LeaveStatusConstants.ToDisplayText(leave.LeaveStatus);
        //            }
        //            else if (att != null && att.AttendanceRegularizations.Count > 0)
        //            {
        //                status = att.AttendanceStatus.StatusCode;
        //                regStatus = att.AttendanceRegularizations
        //                    .OrderByDescending(r => r.CreatedAt)
        //                    .Select(r => r.Status.StatusCode)
        //                    .FirstOrDefault() ?? "";
        //            }
        //            else
        //                status = AttendanceConstants.Absent;

        //            var employeeName = att?.User?.UserName ?? userBasic?.UserName ?? "";
        //            var employeeCode = att?.User?.EmployeeCode ?? userBasic?.EmployeeCode ?? "";

        //            days.Add(new AttendanceListItemDto(
        //                0,
        //                d,
        //                d.DayOfWeek.ToString(),
        //                employeeName,
        //                employeeCode,
        //                shift?.Shift?.ShiftName ?? "",
        //                userBasic?.Department ?? "",
        //                userBasic?.Division ?? "",
        //                att?.CheckInTime,
        //                att?.CheckOutTime,
        //                att?.WorkingHours ?? 0,
        //                (att?.TotalHours ?? 0) - (att?.WorkingHours ?? 0),
        //                status,
        //                regStatus,
        //                leaveApproved
        //            ));
        //        }
        //    }

        //    #region Attendance Summary
        //    public async Task<PagedResult<AttendanceSummaryDto>> GetSummaryAsync(
        //        AttendanceSummaryRequestDto req,
        //        CurrentUserAccessor me,
        //        CancellationToken ct,
        //        bool canViewAll,
        //        bool canViewOwn)
        //    {
        //        var qry = await _repo.QueryDailyAttendanceAsync(ct);
        //        int currentUserId = me.UserIdInt();

        //        if (canViewAll)
        //            qry = qry.Where(a => a.User.CompanyId == me.CompanyId() && a.User.BranchId == me.BranchId());
        //        else if (canViewOwn)
        //            qry = qry.Where(a => a.UserId == currentUserId);
        //        else
        //            throw new UnauthorizedAccessException("You do not have permission to view summary data.");

        //        DateOnly start, end;
        //        if (req.Year.HasValue && req.Month.HasValue)
        //        {
        //            start = new DateOnly(req.Year.Value, req.Month.Value, 1);
        //            end = start.AddMonths(1).AddDays(-1);
        //        }
        //        else if (req.FromDate.HasValue && req.ToDate.HasValue)
        //        {
        //            start = req.FromDate.Value;
        //            end = req.ToDate.Value;
        //        }
        //        else
        //        {
        //            var today = DateTime.UtcNow;
        //            start = new DateOnly(today.Year, today.Month, 1);
        //            end = start.AddMonths(1).AddDays(-1);
        //        }

        //        var todayDate = DateOnly.FromDateTime(DateTime.UtcNow);
        //        var effectiveEnd = end >= todayDate ? todayDate.AddDays(-1) : end;

        //        qry = qry.Where(a => a.AttendanceDate >= start && a.AttendanceDate <= effectiveEnd);

        //        var grouped = await qry
        //            .Include(a => a.User)
        //            .Include(a => a.AttendanceStatus)
        //            .ToListAsync(ct);

        //        var users = await _repo.GetUsersByCompanyBranchAsync(
        //            me.CompanyId(),
        //            (short)me.BranchId(),
        //            ct,
        //            userId: req.UserId,
        //            departmentId: req.DepartmentId,
        //            divisionId: req.DivisionId,
        //            employeeCode: req.EmployeeCode,
        //            searchText: req.SearchText);

        //        var groupedByUser = grouped.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => g.ToList());

        //        var summaries = new List<AttendanceSummaryDto>();

        //        foreach (var user in users)
        //        {
        //            int userId = user.UserId;
        //            var attendances = groupedByUser.ContainsKey(userId) ? groupedByUser[userId] : new List<DailyAttendance>();
        //            var joinDate = user.JoiningDate ?? start;
        //            var range = GetEffectiveDateRange(start, effectiveEnd, joinDate);
        //            if (range == null)
        //                continue;

        //            var effectiveStart = range.Value.EffectiveFrom;
        //            var effectiveEndDate = range.Value.EffectiveTo;
        //            var shifts = await _repo.GetAssignedShiftsAsync(userId, effectiveStart, effectiveEndDate, ct);
        //            var holidays = await _repo.GetHolidaysAsync(userId, effectiveStart, effectiveEndDate, ct);
        //            var leaves = await _repo.GetLeavesAsync(userId, effectiveStart, effectiveEndDate, ct);

        //            decimal totalDays = 0, presentDays = 0, absentDays = 0, leaveDays = 0, holidayDays = 0, weekOffDays = 0;

        //            for (var d = effectiveStart; d <= effectiveEndDate; d = d.AddDays(1))
        //            {
        //                totalDays++;

        //                var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
        //                var shift = shifts.FirstOrDefault(s => s.ShiftDate == d);
        //                var holiday = holidays.FirstOrDefault(h => h.Date == d);
        //                var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

        //                if (holiday != null)
        //                {
        //                    holidayDays++;
        //                }
        //                else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
        //                {
        //                    weekOffDays++;
        //                }
        //                else if (leave != null)
        //                {
        //                    bool isSingleDay = leave.FromDate == leave.ToDate;
        //                    if (isSingleDay)
        //                    {
        //                        leaveDays += (leave.FromLeaveDayPart == LeaveDayPartConstants.FirstHalf ||
        //                                      leave.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf) ? 0.5m : 1;
        //                    }
        //                    else
        //                    {
        //                        if (d == leave.FromDate)
        //                            leaveDays += (leave.FromLeaveDayPart == LeaveDayPartConstants.FirstHalf ||
        //                                          leave.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf) ? 0.5m : 1;
        //                        else if (d == leave.ToDate)
        //                            leaveDays += (leave.ToLeaveDayPart == LeaveDayPartConstants.FirstHalf ||
        //                                          leave.ToLeaveDayPart == LeaveDayPartConstants.SecondHalf) ? 0.5m : 1;
        //                        else
        //                            leaveDays += 1;
        //                    }
        //                }
        //                else if (att != null)
        //                {
        //                    var status = att.AttendanceStatus.StatusCode;
        //                    presentDays += status switch
        //                    {
        //                        AttendanceConstants.Present => 1,
        //                        AttendanceConstants.FirstHalf or AttendanceConstants.SecondHalf => 0.5m,
        //                        AttendanceConstants.Absent => 0,
        //                        _ => 0
        //                    };
        //                    if (status == AttendanceConstants.Absent)
        //                        absentDays += 1;
        //                }
        //                else
        //                {
        //                    absentDays += 1;
        //                }
        //            }
        //            decimal businessDays = totalDays - (holidayDays + weekOffDays);

        //            summaries.Add(new AttendanceSummaryDto(
        //                userId,
        //                user.UserName ?? "",
        //                user.EmployeeCode ?? "",
        //                user.Department ?? "",
        //                user.Division ?? "",
        //                totalDays,
        //                businessDays,
        //                presentDays,
        //                absentDays,
        //                leaveDays,
        //                holidayDays,
        //                weekOffDays
        //            ));
        //        }

        //        var orderedSummaries = summaries.OrderBy(x => x.EmployeeCode).ToList();
        //        int page = req.Page <= 0 ? 1 : req.Page;
        //        int pageSize = req.PageSize <= 0 ? 25 : req.PageSize;
        //        int total = orderedSummaries.Count;

        //        var pagedData = orderedSummaries
        //            .Skip((page - 1) * pageSize)
        //            .Take(pageSize)
        //            .ToList();

        //        return new PagedResult<AttendanceSummaryDto>(page, pageSize, total, pagedData);
        //    }
        //    #endregion

        //    #region  Attendance Calendar
        //    public async Task<AttendanceCalendarDto> GetCalendarAsync(int userId, int year, int month, CancellationToken ct)
        //    {
        //        var firstDay = new DateOnly(year, month, 1);
        //        var lastDay = firstDay.AddMonths(1).AddDays(-1);

        //        var user = await _repo.GetUserJoiningDateAsync(userId, ct);
        //        var joiningDate = user?.JoiningDate ?? DateOnly.MinValue;

        //        var shifts = await _repo.GetAssignedShiftsAsync(userId, firstDay, lastDay, ct);
        //        var attendances = await _repo.GetDailyAttendanceAsync(userId, firstDay, lastDay, ct);
        //        var holidays = await _repo.GetHolidaysAsync(userId, firstDay, lastDay, ct);
        //        var leaves = await _repo.GetLeavesAsync(userId, firstDay, lastDay, ct);

        //        var days = new List<AttendanceDayDto>();

        //        for (var d = firstDay; d <= lastDay; d = d.AddDays(1))
        //        {
        //            string status;

        //            if (d < joiningDate)
        //                continue;
        //            else
        //            {
        //                var shift = shifts.FirstOrDefault(s => s.ShiftDate == d);
        //                var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
        //                var holiday = holidays.FirstOrDefault(h => h.Date == d);
        //                var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

        //                if (holiday != null)
        //                {
        //                    status = AttendanceConstants.Holiday;
        //                }
        //                else if (d == joiningDate)
        //                {
        //                    status = AttendanceConstants.Joined;
        //                }
        //                else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
        //                {
        //                    status = AttendanceConstants.WeekOff;
        //                }
        //                else if (leave != null)
        //                {
        //                    bool isSingleDay = leave.FromDate == leave.ToDate;
        //                    if (isSingleDay)
        //                    {
        //                        status = leave.FromLeaveDayPart switch
        //                        {
        //                            LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
        //                            LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
        //                            _ => AttendanceConstants.Leave
        //                        };
        //                    }
        //                    else
        //                    {
        //                        if (d == leave.FromDate)
        //                            status = leave.FromLeaveDayPart switch
        //                            {
        //                                LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
        //                                LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
        //                                _ => AttendanceConstants.Leave
        //                            };
        //                        else if (d == leave.ToDate)
        //                            status = leave.ToLeaveDayPart switch
        //                            {
        //                                LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
        //                                LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
        //                                _ => AttendanceConstants.Leave
        //                            };
        //                        else
        //                            status = AttendanceConstants.Leave;
        //                    }
        //                }
        //                else if (d == DateOnly.FromDateTime(DateTime.UtcNow))
        //                {
        //                    status = AttendanceConstants.Today;
        //                }
        //                else if (d > DateOnly.FromDateTime(DateTime.UtcNow))
        //                {
        //                    status = AttendanceConstants.Upcoming;
        //                }
        //                else if (att != null)
        //                {
        //                    status = att.AttendanceStatus.StatusCode;
        //                }
        //                else
        //                {
        //                    status = AttendanceConstants.Absent;
        //                }
        //            }

        //            days.Add(new AttendanceDayDto(
        //                d,
        //                d.DayOfWeek.ToString(),
        //                shifts.FirstOrDefault(s => s.ShiftDate == d)?.Shift?.ShiftName ?? "",
        //                status
        //            ));
        //        }

        //        AppLogger.Info($"[Calendar] Built for User={userId}, Month={month}, Year={year}");
        //        return new AttendanceCalendarDto(userId, month, year, days);
        //    }
        //    #endregion

        //    #region  Work Schedule
        //    public async Task<WorkScheduleDto> GetWorkScheduleAsync(int userId, CancellationToken ct)
        //    {
        //        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        //        var weekStart = today.AddDays(-(int)today.DayOfWeek);
        //        var weekEnd = weekStart.AddDays(6);
        //        var user = await _repo.GetUserJoiningDateAsync(userId, ct);
        //        var joiningDate = user?.JoiningDate ?? DateOnly.MinValue;

        //        var range = GetEffectiveDateRange(weekStart, weekEnd, joiningDate);
        //        var effectiveFrom = range?.EffectiveFrom ?? weekStart;
        //        var effectiveTo = range?.EffectiveTo ?? weekEnd;
        //        var shifts = await _repo.GetAssignedShiftsAsync(userId, weekStart, weekEnd, ct);
        //        var attendances = await _repo.GetDailyAttendanceAsync(userId, weekStart, weekEnd, ct);
        //        var holidays = await _repo.GetHolidaysAsync(userId, weekStart, weekEnd, ct);
        //        var leaves = await _repo.GetLeavesAsync(userId, weekStart, weekEnd, ct);

        //        var days = new List<WorkScheduleDayDto>();

        //        for (var d = weekStart; d <= weekEnd; d = d.AddDays(1))
        //        {
        //            var shift = shifts.FirstOrDefault(s => s.ShiftDate == d);
        //            var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
        //            var holiday = holidays.FirstOrDefault(h => h.Date == d);
        //            var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

        //            string status;
        //            string? leaveType = null;
        //            decimal? workingHours = null;
        //            if (d < joiningDate)
        //            {
        //                status = string.Empty; 
        //            }
        //            else if (d == today)
        //            {
        //                status = AttendanceConstants.Today;
        //                if (att != null)
        //                    workingHours = att.WorkingHours;
        //            }
        //            else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
        //            {
        //                status = AttendanceConstants.WeekOff;
        //            }
        //            else if (d > today)
        //            {
        //                status = AttendanceConstants.Upcoming;
        //            }
        //            else if (att != null)
        //            {
        //                status = att.AttendanceStatus.StatusCode;
        //                workingHours = att.WorkingHours;
        //            }
        //            else if (leave != null)
        //            {
        //                status = AttendanceConstants.Leave;
        //                leaveType = leave.LeaveType.LeaveTypeName;
        //            }
        //            else if (holiday != null)
        //            {
        //                status = AttendanceConstants.Holiday;
        //            }
        //            else
        //            {
        //                status = AttendanceConstants.Absent;
        //            }

        //            string shiftTime = shift != null
        //                ? $"{TimeSpan.FromHours((double)shift.Shift.StartTime):hh\\:mm} - {TimeSpan.FromHours((double)shift.Shift.EndTime):hh\\:mm}"
        //                : "";

        //            days.Add(new WorkScheduleDayDto(
        //                d,
        //                d.DayOfWeek.ToString(),
        //                shift?.Shift.ShiftName ?? "",
        //                shiftTime,
        //                status,
        //                leaveType,
        //                workingHours
        //            ));
        //        }

        //        return new WorkScheduleDto(weekStart, weekEnd, days);
        //    }
        //    #endregion

        //    #region  Calendar Roster
        //    public async Task<List<CalendarRosterDto>> GetCalendarRosterAsync(int userId, int year, int month, CancellationToken ct)
        //    {
        //        var first = new DateOnly(year, month, 1);
        //        var last = first.AddMonths(1).AddDays(-1);

        //        var user = await _repo.GetUserJoiningDateAsync(userId, ct);
        //        var joiningDate = user?.JoiningDate ?? DateOnly.MinValue;

        //        var shifts = await _repo.GetAssignedShiftsAsync(userId, first, last, ct);
        //        var attendances = await _repo.GetDailyAttendanceAsync(userId, first, last, ct);
        //        var holidays = await _repo.GetHolidaysAsync(userId, first, last, ct);
        //        var leaves = await _repo.GetLeavesAsync(userId, first, last, ct);

        //        var list = new List<CalendarRosterDto>();
        //        var range = GetEffectiveDateRange(first, last, joiningDate);
        //        if (range == null)
        //            return new List<CalendarRosterDto>();

        //        for (var d = range.Value.EffectiveFrom; d <= range.Value.EffectiveTo; d = d.AddDays(1))
        //        {
        //            string status;

        //            if (d < joiningDate)
        //                continue;
        //            else
        //            {
        //                var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
        //                var shift = shifts.FirstOrDefault(s => s.ShiftDate == d);
        //                var holiday = holidays.FirstOrDefault(h => h.Date == d);
        //                var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

        //                TimeOnly? checkIn = att?.CheckInTime.HasValue == true
        //                    ? TimeOnly.FromDateTime(att.CheckInTime.Value)
        //                    : null;

        //                TimeOnly? checkOut = att?.CheckOutTime.HasValue == true
        //                    ? TimeOnly.FromDateTime(att.CheckOutTime.Value)
        //                    : null;

        //                if (holiday != null)
        //                {
        //                    status = AttendanceConstants.Holiday;
        //                }
        //                else if (d == joiningDate)
        //                {
        //                    status = AttendanceConstants.Joined;
        //                }
        //                else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
        //                {
        //                    status = AttendanceConstants.WeekOff;
        //                }
        //                else if (leave != null)
        //                {
        //                    bool isSingleDay = leave.FromDate == leave.ToDate;
        //                    if (isSingleDay)
        //                    {
        //                        status = leave.FromLeaveDayPart switch
        //                        {
        //                            LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
        //                            LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
        //                            _ => AttendanceConstants.Leave
        //                        };
        //                    }
        //                    else
        //                    {
        //                        if (d == leave.FromDate)
        //                            status = leave.FromLeaveDayPart switch
        //                            {
        //                                LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
        //                                LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
        //                                _ => AttendanceConstants.Leave
        //                            };
        //                        else if (d == leave.ToDate)
        //                            status = leave.ToLeaveDayPart switch
        //                            {
        //                                LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
        //                                LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
        //                                _ => AttendanceConstants.Leave
        //                            };
        //                        else
        //                            status = AttendanceConstants.Leave;
        //                    }
        //                }
        //                else if (d == DateOnly.FromDateTime(DateTime.UtcNow))
        //                {
        //                    status = AttendanceConstants.Today;
        //                }
        //                else if (d > DateOnly.FromDateTime(DateTime.UtcNow))
        //                {
        //                    status = AttendanceConstants.Upcoming;
        //                }
        //                else if (att != null)
        //                {
        //                    status = att.AttendanceStatus.StatusCode;
        //                }
        //                else
        //                {
        //                    status = AttendanceConstants.Absent;
        //                }
        //            }

        //            var shiftName = shifts.FirstOrDefault(s => s.ShiftDate == d)?.Shift?.ShiftName ?? "";
        //            var attRecord = attendances.FirstOrDefault(a => a.AttendanceDate == d);

        //            TimeOnly? checkInFinal = attRecord?.CheckInTime.HasValue == true ? TimeOnly.FromDateTime(attRecord.CheckInTime.Value) : null;
        //            TimeOnly? checkOutFinal = attRecord?.CheckOutTime.HasValue == true ? TimeOnly.FromDateTime(attRecord.CheckOutTime.Value) : null;

        //            list.Add(new CalendarRosterDto(
        //                d,
        //                d.DayOfWeek.ToString(),
        //                shiftName,
        //                checkInFinal,
        //                checkOutFinal,
        //                status
        //            ));
        //        }

        //        return list;
        //    }
        //    #endregion

        //    #region Late/Early Report
        //    public async Task<PagedResult<LateEarlyReportDto>> GetLateEarlyReportAsync(
        //        DateOnly from,
        //        DateOnly to,
        //        CurrentUserAccessor me,
        //        CancellationToken ct,
        //        int page,
        //        int pageSize)
        //    {
        //        var qry = await _repo.QueryDailyAttendanceAsync(ct);

        //        qry = qry.Where(a =>
        //            a.User.CompanyId == me.CompanyId() &&
        //            a.User.BranchId == me.BranchId() &&
        //            a.IsActive &&
        //            a.AttendanceDate >= from &&
        //            a.AttendanceDate <= to);

        //        var list = await qry
        //            .Include(a => a.User)
        //                .ThenInclude(u => u.AssignShiftUsers)
        //                    .ThenInclude(s => s.Shift)
        //            .Include(a => a.AttendanceStatus)
        //            .ToListAsync(ct);

        //        if (list.Count == 0)
        //            return new PagedResult<LateEarlyReportDto>(page, pageSize, 0, new List<LateEarlyReportDto>());

        //        var report = new List<LateEarlyReportDto>();

        //        foreach (var att in list)
        //        {
        //            var user = att.User;
        //            if (user?.JoiningDate != null)
        //            {
        //                var joinDate = user.JoiningDate.Value;
        //                if (att.AttendanceDate < joinDate)
        //                    continue;
        //            }

        //            if (att.CheckInTime == null || att.CheckOutTime == null)
        //                continue;

        //            var shift = att.User.AssignShiftUsers?
        //                .FirstOrDefault(s => s.ShiftDate == att.AttendanceDate)?.Shift;

        //            if (shift == null)
        //                continue;

        //            var shiftStart = SafeTimeFromHours(Convert.ToDouble(shift.StartTime));
        //            var shiftEnd = SafeTimeFromHours(Convert.ToDouble(shift.EndTime));

        //            var graceIn = Convert.ToInt32(shift.GraceInMinutes);
        //            var graceOut = Convert.ToInt32(shift.GraceOutMinutes);

        //            var allowedLateTime = shiftStart.AddMinutes(graceIn);
        //            var allowedEarlyTime = shiftEnd.AddMinutes(-graceOut);

        //            var checkIn = TimeOnly.FromDateTime(att.CheckInTime.Value);
        //            var checkOut = TimeOnly.FromDateTime(att.CheckOutTime.Value);

        //            bool isLate = checkIn > allowedLateTime;
        //            bool isEarly = checkOut < allowedEarlyTime;

        //            string? lateBy = null;
        //            string? leftEarlyBy = null;

        //            if (isLate)
        //            {
        //                var diff = checkIn.ToTimeSpan() - allowedLateTime.ToTimeSpan();
        //                lateBy = $"{(int)diff.TotalHours:D2}:{diff.Minutes:D2}";
        //            }

        //            if (isEarly)
        //            {
        //                var diff = allowedEarlyTime.ToTimeSpan() - checkOut.ToTimeSpan();
        //                leftEarlyBy = $"{(int)diff.TotalHours:D2}:{diff.Minutes:D2}";
        //            }

        //            if (isLate || isEarly)
        //            {
        //                report.Add(new LateEarlyReportDto(
        //                    att.UserId,
        //                    att.User.EmployeeCode ?? "",
        //                    att.User.UserName ?? "",
        //                    att.AttendanceDate,
        //                    checkIn,
        //                    checkOut,
        //                    att.WorkingHours ?? 0,
        //                    att.AttendanceStatus?.StatusCode ?? "",
        //                    isLate,
        //                    isEarly,
        //                    lateBy,
        //                    leftEarlyBy
        //                ));
        //            }
        //        }

        //        var ordered = report
        //            .OrderBy(r => r.AttendanceDate)
        //            .ThenBy(r => r.EmployeeCode)
        //            .ToList();

        //        int total = ordered.Count;
        //        page = page <= 0 ? 1 : page;
        //        pageSize = pageSize <= 0 ? 25 : pageSize;

        //        var paged = ordered
        //            .Skip((page - 1) * pageSize)
        //            .Take(pageSize)
        //            .ToList();

        //        return new PagedResult<LateEarlyReportDto>(page, pageSize, total, paged);
        //    }
        //    #endregion
        //    #region Shared Helpers

        //    /// <summary>
        //    /// Formats property names into human-friendly headers
        //    /// </summary>
        //    private static string FormatHeader(string propertyName)
        //    {
        //        if (string.IsNullOrWhiteSpace(propertyName))
        //            return propertyName;

        //        var formatted = System.Text.RegularExpressions.Regex
        //            .Replace(propertyName, "(\\B[A-Z])", " $1");

        //        formatted = formatted
        //            .Replace(" Id", "", StringComparison.OrdinalIgnoreCase)
        //            .Replace("Uid", "User ID", StringComparison.OrdinalIgnoreCase)
        //            .Replace("Check In", "Check-In", StringComparison.OrdinalIgnoreCase)
        //            .Replace("Check Out", "Check-Out", StringComparison.OrdinalIgnoreCase)
        //            .Trim();

        //        return formatted;
        //    }

        //    /// <summary>
        //    /// Fixed column ordering for each report type
        //    /// </summary>
        //    private static readonly Dictionary<string, string[]> PreferredColumnOrder = new()
        //    {
        //        ["list"] = new[]
        //        {
        //    "AttendanceDate", "Day", "EmployeeName", "EmployeeCode",
        //    "ShiftName", "Department", "Division",
        //    "CheckInTime", "CheckOutTime",
        //    "WorkingHours", "ExtraHours",
        //    "AttendanceStatus", "RegularizationStatus", "LeaveStatus"
        //},
        //        ["summary"] = new[]
        //        {
        //    "EmployeeName", "EmployeeCode", "Department", "Division",
        //    "TotalDays", "BusinessDays", "PresentDays", "AbsentDays",
        //    "LeaveDays", "HolidayDays", "WeekOffDays"
        //},
        //        ["lateearly"] = new[]
        //        {
        //    "EmployeeCode", "EmployeeName", "AttendanceDate",
        //    "CheckInTime", "CheckOutTime",
        //    "WorkingHours", "AttendanceStatus",
        //    "IsLate", "IsEarly", "LateBy", "LeftEarlyBy"
        //}
        //    };

        //    /// <summary>
        //    /// Returns ordered + filtered property list
        //    /// </summary>
        //    private static List<PropertyInfo> GetOrderedProps<T>(string reportType)
        //    {
        //        var props = typeof(T).GetProperties()
        //            .Where(p => !p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
        //            .ToList();

        //        if (PreferredColumnOrder.TryGetValue(reportType.ToLowerInvariant(), out var order))
        //        {
        //            var ordered = props
        //                .OrderBy(p => Array.IndexOf(order, p.Name))
        //                .ThenBy(p => p.Name)
        //                .ToList();
        //            return ordered;
        //        }

        //        return props;
        //    }

        //    #endregion

        //    public async Task<byte[]> GenerateExportFileAsync<T>(
        //        IReadOnlyList<T> data,
        //        string format,
        //        string reportType,
        //        CancellationToken ct)
        //    {
        //        if (data == null || data.Count == 0)
        //            throw new KeyNotFoundException("No data available for export.");

        //        var reportDisplayName = GetReportDisplayName(reportType);

        //        switch (format.ToLowerInvariant())
        //        {
        //            case "csv":
        //                return await ExportToCsvAsync(data, ct, reportDisplayName);
        //            case "pdf":
        //                return await ExportToPdfAsync(data, reportDisplayName, ct);
        //            case "xls":
        //            case "xlsx":
        //            default:
        //                return await ExportToExcelAsync(data, reportDisplayName, ct);
        //        }

        //    }

        //    #region Excel Export
        //    private async Task<byte[]> ExportToExcelAsync<T>(
        //        IReadOnlyList<T> data,
        //        string displayTitle,
        //        CancellationToken ct)
        //    {
        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        //        using var package = new ExcelPackage();
        //        var sheet = package.Workbook.Worksheets.Add(displayTitle);

        //        // Brand colors
        //        var brandBlue = ColorTranslator.FromHtml("#004A9F");
        //        var white = Color.White;

        //        // Header Branding
        //        sheet.Cells["A1"].Value = "HRMS";
        //        sheet.Cells["A1"].Style.Font.Bold = true;
        //        sheet.Cells["A1"].Style.Font.Size = 16;
        //        sheet.Cells["A1"].Style.Font.Color.SetColor(white);
        //        sheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //        sheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(brandBlue);

        //        sheet.Cells["A2"].Value = $"{displayTitle.ToUpper()}";
        //        sheet.Cells["A2"].Style.Font.Bold = true;
        //        sheet.Cells["A2"].Style.Font.Size = 12;
        //        sheet.Cells["A2"].Style.Font.Color.SetColor(brandBlue);

        //        sheet.Cells["A3"].Value = $"Generated on: {ToIST(DateTime.UtcNow):dd-MMM-yyyy HH:mm} IST";
        //        sheet.Cells["A3"].Style.Font.Italic = true;
        //        sheet.Cells["A3"].Style.Font.Size = 10;
        //        sheet.Cells["A3"].Style.Font.Color.SetColor(Color.Gray);

        //        int startRow = 5;

        //        // Property list excluding any *Id field
        //        var props = GetOrderedProps<T>(displayTitle);


        //        // Column Headers
        //        for (int i = 0; i < props.Count; i++)
        //        {
        //            sheet.Cells[startRow, i + 1].Value = FormatHeader(props[i].Name);
        //            sheet.Cells[startRow, i + 1].Style.Font.Bold = true;
        //            sheet.Cells[startRow, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //            sheet.Cells[startRow, i + 1].Style.Fill.BackgroundColor.SetColor(brandBlue);
        //            sheet.Cells[startRow, i + 1].Style.Font.Color.SetColor(white);
        //            sheet.Cells[startRow, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //        }

        //        // Data Rows
        //        int row = startRow + 1;
        //        foreach (var item in data)
        //        {
        //            for (int i = 0; i < props.Count; i++)
        //            {
        //                var val = props[i].GetValue(item);
        //                object? outputVal = val;

        //                if (val is DateTime dt)
        //                {
        //                    var ist = ToIST(dt);
        //                    // Show only time for CheckIn / CheckOut columns
        //                    if (props[i].Name.Contains("CheckIn", StringComparison.OrdinalIgnoreCase) ||
        //                        props[i].Name.Contains("CheckOut", StringComparison.OrdinalIgnoreCase))
        //                    {
        //                        outputVal = ist.ToString("hh:mm tt");
        //                    }
        //                    else
        //                    {
        //                        outputVal = ist.ToString("dd-MMM-yyyy HH:mm");
        //                    }
        //                }

        //                sheet.Cells[row, i + 1].Value = outputVal?.ToString();
        //            }
        //            row++;
        //        }

        //        sheet.Cells.AutoFitColumns();
        //        return await package.GetAsByteArrayAsync();
        //    }
        //    #endregion

        //    #region CSV Export
        //    private async Task<byte[]> ExportToCsvAsync<T>(IReadOnlyList<T> data, CancellationToken ct, string displayTitle)
        //    {
        //        var props = typeof(T).GetProperties()
        //            .Where(p => !p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
        //            .ToList();

        //        using var ms = new MemoryStream();
        //        using var sw = new StreamWriter(ms);

        //        await sw.WriteLineAsync(string.Join(",", props.Select(p => FormatHeader(p.Name))));

        //        foreach (var item in data)
        //        {
        //            var values = props.Select(p =>
        //            {
        //                var val = p.GetValue(item);
        //                if (val is DateTime dt)
        //                {
        //                    var ist = ToIST(dt);
        //                    if (p.Name.Contains("CheckIn", StringComparison.OrdinalIgnoreCase) ||
        //                        p.Name.Contains("CheckOut", StringComparison.OrdinalIgnoreCase))
        //                        return ist.ToString("hh:mm tt");
        //                    return ist.ToString("dd-MMM-yyyy HH:mm");
        //                }
        //                return val?.ToString()?.Replace(",", " ") ?? "";
        //            });
        //            await sw.WriteLineAsync(string.Join(",", values));
        //        }

        //        await sw.FlushAsync();
        //        return ms.ToArray();
        //    }
        //    #endregion

        //    #region PDF Export
        //    private async Task<byte[]> ExportToPdfAsync<T>(IReadOnlyList<T> data, string displayTitle, CancellationToken ct)
        //    {
        //        using var ms = new MemoryStream();
        //        var document = new iTextSharp.text.Document(PageSize.A4.Rotate(), 20f, 20f, 20f, 20f);
        //        var writer = PdfWriter.GetInstance(document, ms);
        //        document.Open();

        //        // Branding Colors
        //        var brandBlue = new BaseColor(0, 74, 159);
        //        var white = new BaseColor(255, 255, 255);

        //        // Header Section
        //        var headerTable = new PdfPTable(1) { WidthPercentage = 100 };
        //        var headerCell = new PdfPCell(new Phrase($"HRMS - {displayTitle.ToUpper()}\nGenerated on: {ToIST(DateTime.UtcNow):dd-MMM-yyyy HH:mm} IST",
        //            new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD, white)))
        //        {
        //            Border = 0,
        //            BackgroundColor = brandBlue,
        //            Padding = 10,
        //            HorizontalAlignment = Element.ALIGN_CENTER
        //        };
        //        headerTable.AddCell(headerCell);
        //        document.Add(headerTable);
        //        document.Add(new Paragraph("\n"));

        //        // Data Table
        //        var props = typeof(T).GetProperties()
        //            .Where(p => !p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
        //            .ToList();

        //        var table = new PdfPTable(props.Count) { WidthPercentage = 100 };

        //        // Header Row
        //        foreach (var prop in props)
        //        {
        //            var headerText = FormatHeader(prop.Name);
        //            var cell = new PdfPCell(new Phrase(headerText, new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.BOLD, white)))
        //            {
        //                BackgroundColor = brandBlue,
        //                HorizontalAlignment = Element.ALIGN_CENTER,
        //                Padding = 5
        //            };
        //            table.AddCell(cell);
        //        }

        //        // Data Rows
        //        foreach (var item in data)
        //        {
        //            foreach (var prop in props)
        //            {
        //                var val = prop.GetValue(item);
        //                string text;

        //                if (val is DateTime dt)
        //                {
        //                    var ist = ToIST(dt);
        //                    if (prop.Name.Contains("CheckIn", StringComparison.OrdinalIgnoreCase) ||
        //                        prop.Name.Contains("CheckOut", StringComparison.OrdinalIgnoreCase))
        //                        text = ist.ToString("hh:mm tt");
        //                    else
        //                        text = ist.ToString("dd-MMM-yyyy HH:mm");
        //                }
        //                else
        //                    text = val?.ToString() ?? "";

        //                var cell = new PdfPCell(new Phrase(text, new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9)))
        //                {
        //                    Padding = 4,
        //                    HorizontalAlignment = Element.ALIGN_LEFT
        //                };
        //                table.AddCell(cell);
        //            }
        //        }

        //        document.Add(table);
        //        document.Close();
        //        return await Task.FromResult(ms.ToArray());
        //    }
        //    #endregion

        //    #region Helper
        //    private static DateTime ToIST(DateTime utc)
        //    {
        //        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        //        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), istZone);
        //    }
        //    private static string GetReportDisplayName(string reportType)
        //    {
        //        return reportType.ToLowerInvariant() switch
        //        {
        //            "list" => "Capture Attendance Report",
        //            "summary" => "Monthly Attendance Report",
        //            "lateearly" => "Late/Early Attendance Report",
        //            _ => "Attendance Report"
        //        };
        //    }

        //    #endregion
        //    private static TimeOnly SafeTimeFromHours(double hour)
        //    {
        //        if (hour < 0) hour = 0;
        //        if (hour >= 24) hour = 23.9999;
        //        return TimeOnly.FromTimeSpan(TimeSpan.FromHours(hour));
        //    }
        //    /// <summary>
        //    /// Adjusts the date range based on employee joining date.
        //    /// Ensures reports never generate data before the employee joined.
        //    /// </summary>
        //    private static (DateOnly EffectiveFrom, DateOnly EffectiveTo)? GetEffectiveDateRange(
        //        DateOnly? fromDate,
        //        DateOnly? toDate,
        //        DateOnly joiningDate)
        //    {
        //        if (fromDate == null || toDate == null)
        //            return null;

        //        var from = fromDate.Value;
        //        var to = toDate.Value;

        //        // Adjust start date based on joining date
        //        var effectiveFrom = joiningDate > from ? joiningDate : from;

        //        // Skip if employee joined after the selected range
        //        if (effectiveFrom > to)
        //            return null;

        //        return (effectiveFrom, to);
        //    }

    }
}
