using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repo;

        public AttendanceService(IAttendanceRepository repo)
        {
            _repo = repo;
        }

        #region Attendance List
        public async Task<PagedResult<AttendanceListItemDto>> GetAttendanceListAsync(
            AttendanceListRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewOwn)
        {
            var qry = await _repo.QueryDailyAttendanceAsync(ct);
            int currentUserId = me.UserIdInt();

            if (canViewAll)
            {
                qry = qry.Where(a => a.User.CompanyId == me.CompanyId() && a.User.BranchId == me.BranchId());
            }
            else if (canViewOwn)
            {
                qry = qry.Where(a => a.UserId == currentUserId);
            }
            else
            {
                throw new UnauthorizedAccessException("You do not have permission to view attendance.");
            }

            var users = await _repo.GetUsersByCompanyBranchAsync(
                me.CompanyId(),
                (short)me.BranchId(),
                ct,
                userId: req.UserId,
                departmentId: req.DepartmentId,
                divisionId: req.DivisionId,
                employeeCode: req.EmployeeCode,
                searchText: req.SearchText);

            if (!users.Any())
                return new PagedResult<AttendanceListItemDto>(req.Page, req.PageSize, 0, new List<AttendanceListItemDto>());

            var userIds = users.Select(u => u.UserId).ToList();

            qry = qry.Where(a => userIds.Contains(a.UserId));

            if (req.FromDate == null || req.ToDate == null)
            {
                var today = DateTime.UtcNow;
                req = req with
                {
                    FromDate = new DateOnly(today.Year, today.Month, 1),
                    ToDate = new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month))
                };
            }

            var todayDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var effectiveTo = req.ToDate.Value >= todayDate ? todayDate.AddDays(-1) : req.ToDate.Value;
            qry = qry.Where(a => a.AttendanceDate >= req.FromDate.Value && a.AttendanceDate <= effectiveTo);

            var records = await qry
                .Include(a => a.User)
                .Include(a => a.AttendanceStatus)
                .ToListAsync(ct);

            var days = new List<AttendanceListItemDto>();

            foreach (var user in users)
            {
                await BuildAttendanceForUserAsync(user.UserId, req, effectiveTo, ct, days);
            }

            int page = req.Page <= 0 ? 1 : req.Page;
            int pageSize = req.PageSize <= 0 ? 25 : req.PageSize;
            int total = days.Count;

            var paged = days
                .OrderBy(x => x.EmployeeCode)
                .ThenBy(x => x.AttendanceDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<AttendanceListItemDto>(page, pageSize, total, paged);
        }
        #endregion

        private async Task BuildAttendanceForUserAsync(
            int userId,
            AttendanceListRequestDto req,
            DateOnly effectiveTo,
            CancellationToken ct,
            List<AttendanceListItemDto> days)
        {
            var attendances = await _repo.GetDailyAttendanceAsync(userId, req.FromDate.Value, effectiveTo, ct);
            var shifts = await _repo.GetAssignedShiftsAsync(userId, req.FromDate.Value, effectiveTo, ct);
            var holidays = await _repo.GetHolidaysAsync(userId, req.FromDate.Value, effectiveTo, ct);
            var leaves = await _repo.GetLeavesAsync(userId, req.FromDate.Value, effectiveTo, ct);
            var userBasic = await _repo.GetUserBasicAsync(userId, ct);

            for (var d = req.FromDate.Value; d <= effectiveTo; d = d.AddDays(1))
            {
                var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                var shift = shifts.FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == d);
                var holiday = holidays.FirstOrDefault(h => h.Date == d);
                var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

                string status;
                string regStatus = "N/A";
                string leaveApproved = "N/A";

                if (holiday != null)
                    status = AttendanceConstants.Holiday;
                else if (shift?.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
                    status = AttendanceConstants.WeekOff;
                else if (leave != null)
                {
                    status = AttendanceConstants.Leave;
                    leaveApproved = LeaveStatusConstants.ToDisplayText(leave.LeaveStatus);
                }
                else if (att != null && att.AttendanceRegularizations.Count > 0)
                {
                    status = att.AttendanceStatus.StatusCode;
                    regStatus = att.AttendanceRegularizations
                        .OrderByDescending(r => r.CreatedAt)
                        .Select(r => r.Status.StatusCode)
                        .FirstOrDefault() ?? "N/A";
                }
                else
                    status = AttendanceConstants.Absent;

                var employeeName = att?.User?.UserName ?? userBasic?.UserName ?? "N/A";
                var employeeCode = att?.User?.EmployeeCode ?? userBasic?.EmployeeCode ?? "N/A";

                days.Add(new AttendanceListItemDto(
                    0,
                    d,
                    d.DayOfWeek.ToString(),
                    employeeName,
                    employeeCode,
                    shift?.Shift?.ShiftName ?? "General Shift",
                    userBasic?.Department ?? "N/A",
                    userBasic?.Division ?? "N/A",
                    att?.CheckInTime,
                    att?.CheckOutTime,
                    att?.WorkingHours ?? 0,
                    (att?.TotalHours ?? 0) - (att?.WorkingHours ?? 0),
                    status,
                    regStatus,
                    leaveApproved
                ));
            }
        }

        #region Attendance Summary
        public async Task<PagedResult<AttendanceSummaryDto>> GetSummaryAsync(
            AttendanceSummaryRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewOwn)
        {
            var qry = await _repo.QueryDailyAttendanceAsync(ct);
            int currentUserId = me.UserIdInt();

            if (canViewAll)
                qry = qry.Where(a => a.User.CompanyId == me.CompanyId() && a.User.BranchId == me.BranchId());
            else if (canViewOwn)
                qry = qry.Where(a => a.UserId == currentUserId);
            else
                throw new UnauthorizedAccessException("You do not have permission to view summary data.");

            DateOnly start, end;
            if (req.Year.HasValue && req.Month.HasValue)
            {
                start = new DateOnly(req.Year.Value, req.Month.Value, 1);
                end = start.AddMonths(1).AddDays(-1);
            }
            else if (req.FromDate.HasValue && req.ToDate.HasValue)
            {
                start = req.FromDate.Value;
                end = req.ToDate.Value;
            }
            else
            {
                var today = DateTime.UtcNow;
                start = new DateOnly(today.Year, today.Month, 1);
                end = start.AddMonths(1).AddDays(-1);
            }

            var todayDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var effectiveEnd = end >= todayDate ? todayDate.AddDays(-1) : end;

            qry = qry.Where(a => a.AttendanceDate >= start && a.AttendanceDate <= effectiveEnd);

            var grouped = await qry
                .Include(a => a.User)
                .Include(a => a.AttendanceStatus)
                .ToListAsync(ct);

            var users = await _repo.GetUsersByCompanyBranchAsync(
                me.CompanyId(),
                (short)me.BranchId(),
                ct,
                userId: req.UserId,
                departmentId: req.DepartmentId,
                divisionId: req.DivisionId,
                employeeCode: req.EmployeeCode,
                searchText: req.SearchText);

            var groupedByUser = grouped.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => g.ToList());

            var summaries = new List<AttendanceSummaryDto>();

            foreach (var user in users)
            {
                int userId = user.UserId;
                var attendances = groupedByUser.ContainsKey(userId) ? groupedByUser[userId] : new List<DailyAttendance>();

                var shifts = await _repo.GetAssignedShiftsAsync(userId, start, effectiveEnd, ct);
                var holidays = await _repo.GetHolidaysAsync(userId, start, effectiveEnd, ct);
                var leaves = await _repo.GetLeavesAsync(userId, start, effectiveEnd, ct);

                decimal totalDays = 0, presentDays = 0, absentDays = 0, leaveDays = 0, holidayDays = 0, weekOffDays = 0;

                for (var d = start; d <= effectiveEnd; d = d.AddDays(1))
                {
                    totalDays++;

                    var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                    var shift = shifts.FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == d);
                    var holiday = holidays.FirstOrDefault(h => h.Date == d);
                    var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

                    if (holiday != null)
                    {
                        holidayDays++;
                    }
                    else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
                    {
                        weekOffDays++;
                    }
                    else if (leave != null)
                    {
                        bool isSingleDay = leave.FromDate == leave.ToDate;
                        if (isSingleDay)
                        {
                            leaveDays += (leave.FromLeaveDayPart == LeaveDayPartConstants.FirstHalf ||
                                          leave.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf) ? 0.5m : 1;
                        }
                        else
                        {
                            if (d == leave.FromDate)
                                leaveDays += (leave.FromLeaveDayPart == LeaveDayPartConstants.FirstHalf ||
                                              leave.FromLeaveDayPart == LeaveDayPartConstants.SecondHalf) ? 0.5m : 1;
                            else if (d == leave.ToDate)
                                leaveDays += (leave.ToLeaveDayPart == LeaveDayPartConstants.FirstHalf ||
                                              leave.ToLeaveDayPart == LeaveDayPartConstants.SecondHalf) ? 0.5m : 1;
                            else
                                leaveDays += 1;
                        }
                    }
                    else if (att != null)
                    {
                        var status = att.AttendanceStatus.StatusCode;
                        presentDays += status switch
                        {
                            AttendanceConstants.Present => 1,
                            AttendanceConstants.FirstHalf or AttendanceConstants.SecondHalf => 0.5m,
                            AttendanceConstants.Absent => 0,
                            _ => 0
                        };
                        if (status == AttendanceConstants.Absent)
                            absentDays += 1;
                    }
                    else
                    {
                        absentDays += 1;
                    }
                }

                summaries.Add(new AttendanceSummaryDto(
                    userId,
                    user.UserName ?? "N/A",
                    user.EmployeeCode ?? "N/A",
                    user.Department ?? "N/A",
                    user.Division ?? "N/A",
                    totalDays,
                    presentDays,
                    absentDays,
                    leaveDays,
                    holidayDays,
                    weekOffDays
                ));
            }

            var orderedSummaries = summaries.OrderBy(x => x.EmployeeCode).ToList();
            int page = req.Page <= 0 ? 1 : req.Page;
            int pageSize = req.PageSize <= 0 ? 25 : req.PageSize;
            int total = orderedSummaries.Count;

            var pagedData = orderedSummaries
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<AttendanceSummaryDto>(page, pageSize, total, pagedData);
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
                {
                    status = "N/A";
                }
                else
                {
                    var shift = shifts.FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == d);
                    var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                    var holiday = holidays.FirstOrDefault(h => h.Date == d);
                    var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

                    if (holiday != null)
                    {
                        status = AttendanceConstants.Holiday;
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
                    shifts.FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == d)?.Shift?.ShiftName ?? "N/A",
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

            var shifts = await _repo.GetAssignedShiftsAsync(userId, weekStart, weekEnd, ct);
            var attendances = await _repo.GetDailyAttendanceAsync(userId, weekStart, weekEnd, ct);
            var holidays = await _repo.GetHolidaysAsync(userId, weekStart, weekEnd, ct);
            var leaves = await _repo.GetLeavesAsync(userId, weekStart, weekEnd, ct);

            var days = new List<WorkScheduleDayDto>();

            for (var d = weekStart; d <= weekEnd; d = d.AddDays(1))
            {
                var shift = shifts.FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == d);
                var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                var holiday = holidays.FirstOrDefault(h => h.Date == d);
                var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

                string status;
                string? leaveType = null;
                decimal? workingHours = null;

                if (d == today)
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
                    : "N/A";

                days.Add(new WorkScheduleDayDto(
                    d,
                    d.DayOfWeek.ToString(),
                    shift?.Shift.ShiftName ?? "N/A",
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
        public async Task<List<CalendarRosterDto>> GetCalendarRosterAsync(int userId, int year, int month, CancellationToken ct)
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

            for (var d = first; d <= last; d = d.AddDays(1))
            {
                string status;

                if (d < joiningDate)
                {
                    status = "N/A";
                }
                else
                {
                    var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                    var shift = shifts.FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == d);
                    var holiday = holidays.FirstOrDefault(h => h.Date == d);
                    var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

                    TimeOnly? checkIn = att?.CheckInTime.HasValue == true
                        ? TimeOnly.FromDateTime(att.CheckInTime.Value)
                        : null;

                    TimeOnly? checkOut = att?.CheckOutTime.HasValue == true
                        ? TimeOnly.FromDateTime(att.CheckOutTime.Value)
                        : null;

                    if (holiday != null)
                    {
                        status = AttendanceConstants.Holiday;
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

                var shiftName = shifts.FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == d)?.Shift?.ShiftName ?? "General Shift";
                var attRecord = attendances.FirstOrDefault(a => a.AttendanceDate == d);

                TimeOnly? checkInFinal = attRecord?.CheckInTime.HasValue == true ? TimeOnly.FromDateTime(attRecord.CheckInTime.Value) : null;
                TimeOnly? checkOutFinal = attRecord?.CheckOutTime.HasValue == true ? TimeOnly.FromDateTime(attRecord.CheckOutTime.Value) : null;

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
        public async Task<List<LateEarlyReportDto>> GetLateEarlyReportAsync(
            DateOnly from,
            DateOnly to,
            CurrentUserAccessor me,
            CancellationToken ct)
        {
            var qry = await _repo.QueryDailyAttendanceAsync(ct);

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var effectiveTo = to >= today ? today.AddDays(-1) : to;

            qry = qry.Where(a =>
                a.User.CompanyId == me.CompanyId() &&
                a.User.BranchId == me.BranchId() &&
                a.AttendanceDate >= from &&
                a.AttendanceDate <= effectiveTo);

            var list = await qry
                .Include(a => a.User)
                    .ThenInclude(u => u.AssignShiftUsers)
                        .ThenInclude(s => s.Shift)
                .Include(a => a.AttendanceStatus)
                .ToListAsync(ct);

            var report = new List<LateEarlyReportDto>();

            foreach (var att in list)
            {
                if (att.CheckInTime == null || att.CheckOutTime == null)
                    continue;

                var shift = att.User.AssignShiftUsers?
                    .FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == att.AttendanceDate)?.Shift;

                if (shift == null)
                    continue;

                int graceIn = Convert.ToInt32(shift.GraceInMinutes);
                int graceOut = Convert.ToInt32(shift.GraceOutMinutes);

                var shiftStart = TimeOnly.FromTimeSpan(TimeSpan.FromHours((double)shift.StartTime));
                var shiftEnd = TimeOnly.FromTimeSpan(TimeSpan.FromHours((double)shift.EndTime));

                var allowedLateTime = shiftStart.AddMinutes(graceIn);
                var allowedEarlyTime = shiftEnd.AddMinutes(-graceOut);

                var checkIn = TimeOnly.FromDateTime(att.CheckInTime.Value);
                var checkOut = TimeOnly.FromDateTime(att.CheckOutTime.Value);

                bool isLate = checkIn > allowedLateTime;
                bool isEarly = checkOut < allowedEarlyTime;

                string? lateBy = null;
                string? leftEarlyBy = null;

                if (isLate)
                {
                    var diff = checkIn - allowedLateTime;
                    lateBy = $"{diff.Hours:D2}:{diff.Minutes:D2}";
                }

                if (isEarly)
                {
                    var diff = allowedEarlyTime - checkOut;
                    leftEarlyBy = $"{diff.Hours:D2}:{diff.Minutes:D2}";
                }

                if (isLate || isEarly)
                {
                    report.Add(new LateEarlyReportDto(
                        att.UserId,
                        att.User.EmployeeCode ?? "N/A",
                        att.User.UserName ?? "N/A",
                        att.AttendanceDate,
                        checkIn,
                        checkOut,
                        att.WorkingHours ?? 0,
                        att.AttendanceStatus?.StatusCode ?? "N/A",
                        isLate,
                        isEarly,
                        lateBy,
                        leftEarlyBy
                    ));
                }
            }

            return report
                .Where(x => x.AttendanceDate <= effectiveTo)
                .OrderBy(x => x.AttendanceDate)
                .ThenBy(x => x.EmployeeCode)
                .ToList();
        }
        #endregion
    }
}
