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

            if (req.FromDate.HasValue)
                qry = qry.Where(a => a.AttendanceDate >= req.FromDate.Value);

            if (req.ToDate.HasValue)
                qry = qry.Where(a => a.AttendanceDate <= req.ToDate.Value);

            var total = await qry.CountAsync(ct);

            var items = await qry
                .OrderByDescending(a => a.AttendanceDate)
                .Skip((req.Page - 1) * req.PageSize)
                .Take(req.PageSize)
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
                        .Select(l => l.LeaveStatus)
                        .FirstOrDefault() ?? "N/A"
                ))
                .ToListAsync(ct);

            return new PagedResult<AttendanceListItemDto>(req.Page, req.PageSize, total, items);
        }

        public async Task<AttendanceSummaryDto> GetSummaryAsync(
            int? userId,
            int? year,
            int? month,
            DateOnly? from,
            DateOnly? to,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewBranch,
            bool canViewOwn)
        {
            var qry = await _repo.QueryDailyAttendanceAsync(ct);

            int effectiveUserId;

            if (userId.HasValue)
            {
                effectiveUserId = userId.Value;
                qry = qry.Where(a => a.UserId == effectiveUserId);
            }
            else if (canViewBranch)
            {
                qry = qry.Where(a => a.User.BranchId == me.BranchId());
                effectiveUserId = me.UserIdInt();
            }
            else if (canViewAll)
            {
                qry = qry.Where(a => a.User.CompanyId == me.CompanyId());
                effectiveUserId = me.UserIdInt();
            }
            else
            {
                effectiveUserId = me.UserIdInt();
                qry = qry.Where(a => a.UserId == effectiveUserId);
            }

            DateOnly start;
            DateOnly end;

            if (year.HasValue && month.HasValue)
            {
                start = new DateOnly(year.Value, month.Value, 1);
                end = start.AddMonths(1).AddDays(-1);
            }
            else if (from.HasValue && to.HasValue)
            {
                start = from.Value;
                end = to.Value;
            }
            else
            {
                var today = DateTime.UtcNow;
                start = new DateOnly(today.Year, today.Month, 1);
                end = start.AddMonths(1).AddDays(-1);
            }

            qry = qry.Where(a => a.AttendanceDate >= start && a.AttendanceDate <= end);

            var list = await qry.Include(a => a.AttendanceStatus).ToListAsync(ct);

            var user = list.FirstOrDefault()?.User;
            if (user == null)
            {
                throw new InvalidOperationException("User not found for summary.");
            }

            return new AttendanceSummaryDto(
                user.UserId,
                user.UserName,
                user.EmployeeCode ?? "N/A",
                list.Count,
                list.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.Present),
                list.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.Absent),
                list.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.Leave),
                list.Count(a => a.AttendanceStatus.StatusCode is AttendanceConstants.FirstHalf or AttendanceConstants.SecondHalf),
                list.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.Holiday),
                list.Count(a => a.AttendanceStatus.StatusCode == AttendanceConstants.WeekOff)
            );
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
