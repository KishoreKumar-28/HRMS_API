using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IAttendancePunchService
    {
        Task<PunchResultDto> CheckInAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default);
        Task<PunchResultDto> BreakOutAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default);
        Task<PunchResultDto> BreakInAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default);
        Task<PunchResultDto> CheckOutAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default);

        Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(int currentUserId, DateOnly attendanceDate, CancellationToken ct = default);
        Task<bool> RecalculateAttendanceAsync(int userId, DateOnly fromDate, DateOnly toDate, CancellationToken ct);
    }
}
