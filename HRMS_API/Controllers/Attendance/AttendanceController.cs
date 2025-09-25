using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Attendance
{
    [Authorize]
    [ApiController]
    [Route("api/attendance")]
    public sealed class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        public AttendanceController(
            IAttendanceService svc,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Get detailed attendance list (employee = own only, HR can view others).
        /// </summary>
        [HttpGet("list")]
        public async Task<ActionResult<PagedResult<AttendanceListItemDto>>> GetAttendanceList(
            [FromQuery] AttendanceListRequestDto req,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationView, ct);
            var canViewBranch = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ManageHr, ct);
            var canViewOwn = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ViewOwn, ct);

            if (!canViewAll && !canViewBranch && !canViewOwn)
                throw new SecurityException("You do not have permission to view attendance.");

            if (canViewOwn && !canViewAll && !canViewBranch)
            {
                if (req.UserId.HasValue && req.UserId.Value != uid)
                    throw new SecurityException("Employees can only view their own attendance.");
                req = req with { UserId = uid };
            }

            var result = await _svc.GetAttendanceListAsync(req, _me, ct, canViewAll, canViewBranch, canViewOwn);
            return Ok(result);
        }

        /// <summary>
        /// Get summary report (monthly, weekly, or custom date range).
        /// </summary>
        [HttpGet("summary")]
        public async Task<ActionResult<AttendanceSummaryDto>> GetSummary(
            [FromQuery] int? userId,
            [FromQuery] int? year,
            [FromQuery] int? month,
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationView, ct);
            var canViewBranch = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ManageHr, ct);
            var canViewOwn = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ViewOwn, ct);

            if (!canViewAll && !canViewBranch && !canViewOwn)
                throw new SecurityException("You do not have permission to view summary.");

            if (canViewOwn && !canViewAll && !canViewBranch)
            {
                if (userId.HasValue && userId.Value != uid)
                    throw new SecurityException("Employees can only view their own summary.");
                userId = uid;
            }

            var result = await _svc.GetSummaryAsync(
                userId, year, month, from, to, _me, ct, canViewAll, canViewBranch, canViewOwn);

            return Ok(result);
        }
        [HttpGet("calendar")]
        public async Task<ActionResult<AttendanceCalendarDto>> GetMyCalendar(
    [FromQuery] int month, [FromQuery] int year, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (uid <= 0) throw new UnauthorizedAccessException("Invalid user token.");

            var result = await _svc.GetCalendarAsync(uid, year, month, ct);
            return Ok(result);
        }

        [HttpGet("my/work-schedule")]
        public async Task<ActionResult<WorkScheduleDto>> GetMyWorkSchedule(CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var result = await _svc.GetWorkScheduleAsync(uid, ct);
            return Ok(result);
        }

    }
}
