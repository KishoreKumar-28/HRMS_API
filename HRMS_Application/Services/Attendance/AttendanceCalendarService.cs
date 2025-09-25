using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceCalendarService : IAttendanceCalendarService
    {
        private readonly IAttendanceCalendarRepository _repo;

        public AttendanceCalendarService(IAttendanceCalendarRepository repo)
        {
            _repo = repo;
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
                else if (shift != null && shift.Shift.ShiftCode == "OO")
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
    }
}
