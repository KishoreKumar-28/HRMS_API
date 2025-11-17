using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller for managing Comp-Off operations.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/attendance/compoff")]
    public sealed class CompOffController : ControllerBase
    {
        private readonly ICompOffService _svc;
        private readonly CurrentUserAccessor _me;

        public CompOffController(ICompOffService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>
        /// Retrieves paginated Comp-Off list of the current user.
        /// If id is provided, returns that single record.
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyCompOffs(
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] long? id,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();

            var filter = new CompOffFilterDto
            {
                Search = search,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            AppLogger.Info($"[CompOffController] GetMyCompOffs | User={uid} | Id={id}");

            var result = await _svc.GetMyCompOffsAsync(uid, filter, id, ct);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves paginated list of pending Comp-Off requests.
        /// If id is provided, returns that specific record.
        /// </summary>
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingForApproval(
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] long? id,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var reviewerId = _me.UserIdInt();

            var filter = new CompOffFilterDto
            {
                Search = search,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            AppLogger.Info($"[CompOffController] GetPendingForApproval | Reviewer={reviewerId} | Id={id}");

            var result = await _svc.GetPendingApprovalsPagedAsync(reviewerId, filter, id, ct);
            return Ok(result);
        }

        /// <summary>
        /// Reviews a single Comp-Off request.
        /// </summary>
        [HttpPost("review")]
        public async Task<IActionResult> Review([FromBody] CompOffReviewDto dto, CancellationToken ct)
        {
            var reviewer = _me.UserIdInt();
            AppLogger.Info($"[CompOffController] Review | Reviewer={reviewer} | CompOffId={dto.CompOffId}");

            await _svc.ReviewAsync(dto, reviewer, ct);

            return Ok(new { message = "Comp-Off review processed successfully." });
        }

        /// <summary>
        /// Bulk approve or reject multiple Comp-Off requests.
        /// </summary>
        [HttpPost("bulk-review")]
        public async Task<IActionResult> BulkReview(
            [FromBody] CompOffBulkReviewDto dto,
            CancellationToken ct)
        {
            var reviewer = _me.UserIdInt();

            AppLogger.Info($"[CompOffController] BulkReview | Reviewer={reviewer} | Count={dto.Ids.Count} | Approve={dto.Approve}");

            await _svc.BulkReviewAsync(dto, reviewer, ct);

            return Ok(new
            {
                message = dto.Approve
                    ? "Bulk approval successful."
                    : "Bulk rejection successful."
            });
        }
    }
}
