using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        public async Task<PagedResult<AttendanceListItemDto>> GetAttendanceListAsync(
            AttendanceListRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewBranch,
            bool canViewOwn)
        {
            var qry = await _repo.QueryDailyAttendanceAsync(ct);

            if (req.UserId.HasValue)
            {
                qry = qry.Where(a => a.UserId == req.UserId.Value);
            }
            else if (canViewBranch)
            {
                qry = qry.Where(a => a.User.BranchId == me.BranchId());
            }
            else if (canViewAll)
            {
                qry = qry.Where(a => a.User.CompanyId == me.CompanyId());
            }

            if (!string.IsNullOrWhiteSpace(req.EmployeeCode))
            {
                qry = qry.Where(a => a.User.EmployeeCode != null &&
                                     a.User.EmployeeCode.Equals(req.EmployeeCode));
            }

            if (!string.IsNullOrWhiteSpace(req.SearchText))
            {
                qry = qry.Where(a =>
                    (a.User.UserName != null && EF.Functions.ILike(a.User.UserName, $"%{req.SearchText}%")) ||
                    (a.User.EmployeeCode != null && EF.Functions.ILike(a.User.EmployeeCode, $"%{req.SearchText}%"))
                );
            }

            if (req.FromDate.HasValue)
                qry = qry.Where(a => a.AttendanceDate >= req.FromDate.Value);

            if (req.ToDate.HasValue)
                qry = qry.Where(a => a.AttendanceDate <= req.ToDate.Value);

            var page = req.Page <= 0 ? 1 : req.Page;
            var pageSize = req.PageSize <= 0 ? 25 : req.PageSize;

            var total = await qry.CountAsync(ct);

            var items = await qry
                .OrderByDescending(a => a.AttendanceDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AttendanceListItemDto(
                    a.AttendanceId,
                    a.AttendanceDate,
                    a.AttendanceDate.DayOfWeek.ToString(),
                    a.User.UserName,
                    a.User.EmployeeCode ?? "N/A",
                    a.User.AssignShiftUsers.OrderByDescending(s => s.ShiftDate).FirstOrDefault()!.Shift.ShiftName,
                    a.CheckInTime,
                    a.CheckOutTime,
                    a.WorkingHours,
                    (a.TotalHours ?? 0) - (a.WorkingHours ?? 0),
                    a.AttendanceStatus.StatusCode,
                    a.AttendanceRegularizations
                        .OrderByDescending(r => r.CreatedAt)
                        .Select(r => r.Status.StatusCode)
                        .FirstOrDefault() ?? "N/A",
                    a.User.LeaveTransactionEmps
                        .Where(l => l.FromDate <= a.AttendanceDate && l.ToDate >= a.AttendanceDate)
                        .OrderByDescending(l => l.CreatedAt)
                        .Select(l => LeaveStatusConstants.ToDisplayText(l.LeaveStatus))
                        .FirstOrDefault() ?? "N/A"
                ))
                .ToListAsync(ct);

            return new PagedResult<AttendanceListItemDto>(page, pageSize, total, items);
        }
        public async Task<List<AttendanceSummaryDto>> GetSummaryAsync(
            AttendanceSummaryRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewBranch,
            bool canViewOwn)
        {
            var qry = await _repo.QueryDailyAttendanceAsync(ct);

            if (req.UserId.HasValue)
            {
                qry = qry.Where(a => a.UserId == req.UserId.Value);
            }
            else if (canViewBranch)
            {
                qry = qry.Where(a => a.User.BranchId == me.BranchId());
            }
            else if (canViewAll)
            {
                qry = qry.Where(a => a.User.CompanyId == me.CompanyId());
            }
            else
            {
                qry = qry.Where(a => a.UserId == me.UserIdInt());
            }

            // filter by employee code
            if (!string.IsNullOrWhiteSpace(req.EmployeeCode))
            {
                qry = qry.Where(a => a.User.EmployeeCode != null &&
                                     a.User.EmployeeCode.Contains(req.EmployeeCode));
            }

            // search by name or employee code
            if (!string.IsNullOrWhiteSpace(req.SearchText))
            {
                qry = qry.Where(a =>
                    (a.User.UserName != null && EF.Functions.ILike(a.User.UserName, $"%{req.SearchText}%")) ||
                    (a.User.EmployeeCode != null && EF.Functions.ILike(a.User.EmployeeCode, $"%{req.SearchText}%"))
                );
            }

            // date filters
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

            qry = qry.Where(a => a.AttendanceDate >= start && a.AttendanceDate <= end);

            var grouped = await qry
                .GroupBy(a => new { a.UserId, a.User.UserName, a.User.EmployeeCode })
                .Select(g => new AttendanceSummaryDto(
                    g.Key.UserId,
                    g.Key.UserName,
                    g.Key.EmployeeCode ?? "N/A",
                    g.Count(),
                    g.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.Present),
                    g.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.Absent),
                    g.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.Leave),
                    g.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.FirstHalf || a.AttendanceStatus.StatusCode == AttendanceConstants.SecondHalf),
                    g.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.Holiday),
                    g.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.WeekOff)
                ))
                .ToListAsync(ct);

            return grouped;
        }
        public async Task<AttendanceCalendarDto> GetCalendarAsync(
    int userId, int year, int month, CancellationToken ct)
        {
            var firstDay = new DateOnly(year, month, 1);
            var lastDay = firstDay.AddMonths(1).AddDays(-1);

            // fetch data
            var shifts = await _repo.GetAssignedShiftsAsync(userId, firstDay, lastDay, ct);
            var attendances = await _repo.GetDailyAttendanceAsync(userId, firstDay, lastDay, ct);
            var holidays = await _repo.GetHolidaysAsync(userId, firstDay, lastDay, ct);
            var leaves = await _repo.GetLeavesAsync(userId, firstDay, lastDay, ct);

            var days = new List<AttendanceDayDto>();

            for (var d = firstDay; d <= lastDay; d = d.AddDays(1))
            {
                var shift = shifts.FirstOrDefault(s => DateOnly.FromDateTime(s.ShiftDate) == d);
                var att = attendances.FirstOrDefault(a => a.AttendanceDate == d);
                var holiday = holidays.FirstOrDefault(h => h.Date == d);
                var leave = leaves.FirstOrDefault(l => d >= l.FromDate && d <= l.ToDate);

                string status;

                if (att != null)
                {
                    status = att.AttendanceStatus.StatusCode;
                }
                else if (leave != null)
                {
                    // FirstHalf or SecondHalf logic
                    if (leave.FromDate == d && leave.FromLeaveDayPart == 1)
                        status = AttendanceConstants.FirstHalf;
                    else if (leave.FromDate == d && leave.FromLeaveDayPart == 2)
                        status = AttendanceConstants.SecondHalf;
                    else if (leave.ToDate == d && leave.ToLeaveDayPart == 1)
                        status = AttendanceConstants.FirstHalf;
                    else if (leave.ToDate == d && leave.ToLeaveDayPart == 2)
                        status = AttendanceConstants.SecondHalf;
                    else
                        status = AttendanceConstants.Leave;
                }
                else if (holiday != null)
                {
                    status = AttendanceConstants.Holiday;
                }
                else if (shift != null && shift.Shift.ShiftCode == AttendanceConstants.WeekOffCode)
                {
                    status = AttendanceConstants.WeekOff;
                }
                else if (d == DateOnly.FromDateTime(DateTime.UtcNow))
                {
                    status = AttendanceConstants.Today;
                }
                else
                {
                    status = AttendanceConstants.Absent;
                }

                days.Add(new AttendanceDayDto(
                    d,
                    d.DayOfWeek.ToString(),
                    shift?.Shift.ShiftName ?? "NA",
                    status));
            }

            AppLogger.Info($"[Calendar] Built for User={userId}, Month={month}, Year={year}");

            return new AttendanceCalendarDto(userId, month, year, days);
        }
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
    }
}
