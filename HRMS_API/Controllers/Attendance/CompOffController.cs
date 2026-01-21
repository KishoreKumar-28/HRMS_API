using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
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

        /// <summary>  
        /// Initializes a new instance of the <see cref="CompOffController"/> class.  
        /// </summary>  
        /// <param name="svc">The service for Comp-Off operations.</param>  
        /// <param name="me">The current user accessor.</param>  
        public CompOffController(ICompOffService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }
        /// <summary>
        /// Retrieves a Comp-Off record by its ID.
        /// </summary>
        /// <param name="id">The ID of the Comp-Off record to retrieve.</param>
        /// <param name="ct">The cancellation token to cancel the operation.</param>
        /// <returns>An IActionResult containing the Comp-Off record.</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            AppLogger.Info($"[CompOffController] GetCompOffById | User={uid} | Id={id}");

            var canApprove = await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.CompOffApprover, ct);
            if (!canApprove)
                return Forbid();

            var result = await _svc.GetById(id, ct);
            return Ok(result);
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
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] int page = 1,   
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();

            var canViewOwn = await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.CompOffViewSelf, ct);
            if (!canViewOwn)
                return Forbid();

            var filter = new CompOffFilterDto
            {
                Search = search,
                Status = status,
                FromDate = fromDate,
                ToDate = toDate,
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
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var reviewerId = _me.UserIdInt();

            var canViewTeam = await _me.HasPermissionAsync(reviewerId, PermissionConstants.Attendance.CompOffViewTeam, ct);
            if (!canViewTeam)
                return Forbid();

            var filter = new CompOffFilterDto
            {
                Search = search,
                Status = status,
                FromDate = fromDate,
                ToDate = toDate,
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

            var canApprove = await _me.HasPermissionAsync(reviewer, PermissionConstants.Attendance.CompOffApprover, ct);
            if (!canApprove)
                return Forbid();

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

            var canApprove = await _me.HasPermissionAsync(reviewer, PermissionConstants.Attendance.CompOffApprover, ct);
            if (!canApprove)
                return Forbid();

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
