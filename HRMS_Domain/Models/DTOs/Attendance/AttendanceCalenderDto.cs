using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record AttendanceCalendarDto(
           int UserId,
           int Month,
           int Year,
           IReadOnlyList<AttendanceDayDto> Days);

    public sealed record AttendanceDayDto(
        DateOnly Date,
        string Day,
        string Shift,
        string Status);

}
