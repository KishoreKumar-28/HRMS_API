using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security;

namespace HRMS_API.Controllers.Attendance
{
    [Authorize]
    [ApiController]
    [Route("api/hr/attendance")]
    /// <summary>
    /// Provides HR operations for managing and overriding employee attendance, including manual updates, freezing, unfreezing, and listing attendance freeze records.
    /// </summary>
    public sealed class HrAttendanceController : ControllerBase
    {
        private readonly IAttendancePunchService _attendanceService;
        private readonly CurrentUserAccessor _me;

        /// <summary>
        /// Initializes a new instance of the <see cref="HrAttendanceController"/> class.
        /// </summary>
        /// <param name="attendanceService">The attendance punch service.</param>
        /// <param name="me">The current user accessor.</param>
        public HrAttendanceController(
            IAttendancePunchService attendanceService,
            CurrentUserAccessor me)
        {
            _attendanceService = attendanceService;
            _me = me;
        }

        /// <summary>
        /// HR manually overrides attendance for a user.
        /// </summary>
        [HttpPost("manual-update")]
        public async Task<IActionResult> ManualUpdate(
            [FromBody] ManualAttendanceUpdateDto dto,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManualOverride, ct))
                throw new SecurityException("You do not have permission to manually override attendance.");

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
            var uid = _me.UserIdInt();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.Freeze, ct))
                throw new SecurityException("You do not have permission to freeze attendance.");

            await _attendanceService.FreezeAttendanceRangeAsync(dto, ct);

            return Ok(new
            {
                Message = "Attendance frozen successfully.",
                Users = dto.UserIds.Count,
                Period = $"{dto.FromDate} → {dto.ToDate}"
            });
        }

        /// <summary>
        /// Unfreezes attendance for multiple users over a date range.
        /// </summary>
        [HttpPost("unfreeze-range")]
        public async Task<IActionResult> UnfreezeRange(
            [FromBody] AttendanceUnfreezeRequestDto dto,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.Unfreeze, ct))
                throw new SecurityException("You do not have permission to unfreeze attendance.");

            await _attendanceService.UnfreezeAttendanceRangeAsync(dto, ct);

            return Ok(new
            {
                Message = "Attendance unfrozen successfully.",
                Users = dto.UserIds.Count,
                Period = $"{dto.FromDate} → {dto.ToDate}"
            });
        }

        /// <summary>
        /// Lists frozen / unfrozen attendance records.
        /// </summary>
        [HttpGet("freeze")]
        public async Task<IActionResult> ListFreeze(
            [FromQuery] int? userId,
            [FromQuery] bool? isFreezed,
            [FromQuery] DateOnly? fromDate,
            [FromQuery] DateOnly? toDate,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.FreezeView, ct))
                throw new SecurityException("You do not have permission to view freeze information.");

            var result = await _attendanceService.ListAttendanceFreezeAsync(
                userId,
                isFreezed,
                fromDate,
                toDate,
                ct);

            return Ok(result);
        }
    }
}
