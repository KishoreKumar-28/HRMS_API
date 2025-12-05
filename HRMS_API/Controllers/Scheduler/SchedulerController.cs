using HRMS_Application.Interfaces.Scheduler;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Scheduler
{
    [ApiController]
    [Route("api/schedulers")]
    public sealed class SchedulerController : ControllerBase
    {
        private readonly ISchedulerService _svc;
        private readonly CurrentUserAccessor _me;

        public SchedulerController(ISchedulerService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>
        /// Executes the <b>Daily Regularization Reminder Scheduler</b> on demand.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Status of execution.</returns>
        [HttpPost("run-regularization-reminder")]
        public async Task<IActionResult> RunRegularizationReminder(CancellationToken ct)
        {
            var uid = RequireUserId();
            AppLogger.Info($"[SchedulerAPI] Regularization Reminder triggered manually by User={uid}");

            await _svc.RunRegularizationReminderAsync(ct);

            return Ok(new
            {
                Message = "Regularization Reminder executed successfully.",
                TriggeredBy = uid,
                TimestampUtc = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Executes the <b>Unified Attendance Recalculation Scheduler</b> 
        /// for both Day & Night shifts.
        /// </summary>
        [HttpPost("run-unified-attendance-recalc")]
        public async Task<IActionResult> RunUnifiedRecalculation(CancellationToken ct)
        {
            var uid = RequireUserId();
            AppLogger.Info($"[SchedulerAPI] Unified Attendance Recalculation triggered manually by User={uid}");

            await _svc.RunUnifiedAttendanceRecalculationAsync(ct);

            return Ok(new
            {
                Message = "Unified Attendance Recalculation executed successfully.",
                TriggeredBy = uid,
                TimestampUtc = DateTime.UtcNow
            });
        }

        // ----------------- Helper -----------------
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
