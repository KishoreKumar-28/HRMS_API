using HRMS_Application.Interfaces.Scheduler;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Scheduler;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Scheduler
{
    /// <summary>
    /// Controller responsible for <b>Scheduler Management</b> APIs.
    /// Provides endpoints to manually trigger scheduled tasks such as regularization reminders
    /// and attendance recalculation for filtered sets of employees.
    /// </summary>
    /// <remarks>
    /// All endpoints are secured via JWT authentication and permission checks.
    /// Only users with appropriate permissions can trigger these scheduler tasks.
    /// </remarks>
    [Authorize]
    [ApiController]
    [Route("api/schedulers")]
    public sealed class SchedulerController : ControllerBase
    {
        private readonly ISchedulerService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="SchedulerController"/>.
        /// </summary>
        /// <param name="svc">Service for scheduler operations.</param>
        /// <param name="me">Accessor for the current logged-in user.</param>
        /// <param name="permissions">Configured permission settings.</param>
        public SchedulerController(
            ISchedulerService svc,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Executes the Regularization Reminder Scheduler for a specific filtered set of employees.
        /// </summary>
        /// <remarks>
        /// <para><b>Purpose:</b> Manually triggers the regularization reminder process for employees
        /// who need to regularize their attendance records.</para>
        /// <para><b>Permissions:</b></para>
        /// <list type="bullet">
        /// <item><description><c>Scheduler.Manage</c> → Required to execute this scheduler task.</description></item>
        /// </list>
        /// <para>
        /// This task will send notifications to employees who have attendance records that require
        /// regularization based on the provided filter criteria.
        /// </para>
        /// </remarks>
        /// <param name="req">Filter criteria to determine which employees will receive reminders.</param>
        /// <param name="ct">Cancellation token for the asynchronous operation.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Returns success message with execution details.</description></item>
        /// <item><description><c>403 Forbidden</c> → If user lacks required permissions.</description></item>
        /// <item><description><c>401 Unauthorized</c> → If JWT is missing/invalid.</description></item>
        /// </list>
        /// </returns>
        [HttpPost("run-regularization-reminder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RunRegularizationReminderFiltered(
            [FromBody] RegularizationReminderFilterDto req,
            CancellationToken ct)
        {
            var uid = RequireUserId();

            // Check if user has permission to manage schedulers
            var canManageScheduler = await _me.HasPermissionAsync(uid, _permissions.Attendance.ManualScheduler, ct);
            if (!canManageScheduler)
                throw new SecurityException("You do not have permission to execute scheduler tasks.");

            AppLogger.Info($"[SchedulerAPI] Regularization Reminder (Filtered) triggered manually by User={uid}");
            await _svc.RunRegularizationReminderFilteredAsync(req, ct);

            return Ok(new
            {
                Message = "Regularization Reminder executed for filtered criteria.",
                TriggeredBy = uid,
                Filters = req,
                TimestampUtc = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Executes Attendance Recalculation for a filtered set of employees.
        /// </summary>
        /// <remarks>
        /// <para><b>Purpose:</b> Manually triggers the attendance recalculation process for employees
        /// based on the provided filter criteria.</para>
        /// <para><b>Permissions:</b></para>
        /// <list type="bullet">
        /// <item><description><c>Scheduler.Manage</c> → Required to execute this scheduler task.</description></item>
        /// </list>
        /// <para>
        /// This task will recalculate attendance records for the specified employees, which may be
        /// necessary after corrections to shift schedules, attendance policies, or other related data.
        /// </para>
        /// </remarks>
        /// <param name="req">Filter criteria to determine which employees' attendance will be recalculated.</param>
        /// <param name="ct">Cancellation token for the asynchronous operation.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Returns success message with execution details.</description></item>
        /// <item><description><c>403 Forbidden</c> → If user lacks required permissions.</description></item>
        /// <item><description><c>401 Unauthorized</c> → If JWT is missing/invalid.</description></item>
        /// </list>
        /// </returns>
        [HttpPost("run-attendance-recalc")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RunAttendanceRecalculationFiltered(
            [FromBody] RegularizationReminderFilterDto req,
            CancellationToken ct)
        {
            var uid = RequireUserId();

            // Check if user has permission to manage schedulers
            var canManageScheduler = await _me.HasPermissionAsync(uid, _permissions.Attendance.ManualScheduler, ct);
            if (!canManageScheduler)
                throw new SecurityException("You do not have permission to execute scheduler tasks.");

            AppLogger.Info($"[SchedulerAPI] Attendance Recalculation (Filtered) triggered manually by User={uid}");
            await _svc.RunAttendanceRecalculationFilteredAsync(req, ct);

            return Ok(new
            {
                Message = "Attendance Recalculation executed for filtered criteria.",
                TriggeredBy = uid,
                Filters = req,
                TimestampUtc = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Sends consolidated Regularization Reminder for a date range,
        /// grouped by Reporting Manager.
        /// </summary>
        [HttpPost("run-regularization-period-reminder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RunRegularizationPeriodReminder(
            [FromBody] RegularizationReminderFilterDto req,
            CancellationToken ct)
        {
            var uid = RequireUserId();

            var canManage = await _me.HasPermissionAsync(
                uid,
                _permissions.Attendance.ManualScheduler,
                ct);

            if (!canManage)
                throw new SecurityException("You do not have permission to execute scheduler tasks.");

            AppLogger.Info($"[SchedulerAPI] Regularization Period Reminder triggered manually by User={uid}");

            await _svc.RunRegularizationPeriodReminderAsync(req, ct);

            return Ok(new
            {
                Message = "Regularization Period Reminder executed successfully.",
                TriggeredBy = uid,
                Filters = req,
                TimestampUtc = DateTime.UtcNow
            });
        }

        // ----------------- Helper -----------------
        /// <summary>
        /// Validates the current user's token and returns the user ID.
        /// </summary>
        /// <returns>The user ID extracted from the current user's token.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown when the user token is invalid, expired, or contains an invalid user ID.</exception>
        private int RequireUserId()
        {
            if (_me.User == null || string.IsNullOrWhiteSpace(_me.UserId))
                throw new UnauthorizedAccessException("Invalid or expired user token.");

            if (!int.TryParse(_me.UserId, out var uid) || uid <= 0)
                throw new UnauthorizedAccessException("Invalid user id in token.");

            return uid;
        }
    }
}