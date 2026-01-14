using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Attendance
{
    [Authorize]
    [ApiController]
    [Route("api/hr/attendance")]
    public sealed class HrAttendanceController : ControllerBase
    {
        private readonly IAttendancePunchService _attendanceService;

        public HrAttendanceController(
            IAttendancePunchService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        /// <summary>
        /// HR manually overrides attendance for a user.
        /// </summary>
        [HttpPost("manual-update")]
        public async Task<IActionResult> ManualUpdate(
            [FromBody] ManualAttendanceUpdateDto dto,
            CancellationToken ct)
        {
            await _attendanceService.ManualUpdateAttendanceAsync(dto, ct);
            return Ok(new { Message = "Attendance updated successfully." });
        }

        /// <summary>
        /// Freezes attendance for multiple users over a date range.
        /// </summary>
        [HttpPost("freeze-range")]
        public async Task<IActionResult> FreezeRange(
            [FromBody] AttendanceFreezeRequestDto dto,
            CancellationToken ct)
        {
            await _attendanceService.FreezeAttendanceRangeAsync(dto, ct);

            return Ok(new
            {
                Message = "Attendance frozen successfully.",
                Users = dto.UserIds.Count,
                Period = $"{dto.FromDate} → {dto.ToDate}"
            });
        }
    }
}
