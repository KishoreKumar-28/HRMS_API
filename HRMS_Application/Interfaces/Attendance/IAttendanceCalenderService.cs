using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IAttendanceCalendarService
    {
        Task<AttendanceCalendarDto> GetCalendarAsync(
            int userId, int year, int month, CancellationToken ct);
    }
}
