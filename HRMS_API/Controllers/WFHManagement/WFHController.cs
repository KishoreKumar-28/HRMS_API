using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace HRMS_API.Controllers.WFHManagement
{
    /// <summary>
    /// Provides API endpoints for managing work-from-home requests and related operations.
    /// </summary>
    /// <remarks>This controller is secured with authorization and produces responses in JSON format.  All
    /// routes are prefixed with "api/WFH".</remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class WFHController : ControllerBase
    {
        private readonly IWFHTransactionService _wfhTransactionService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        // Write XML Comments for the constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="WFHController"/> class.
        /// </summary>
        /// <param name="wfhTransactionService">The service used to manage work-from-home transactions.</param>
        /// <param name="user">Provides information about the current user.</param>
        /// <param name="permissions">The permission settings used to determine access control for the controller's operations.</param>
        public WFHController(IWFHTransactionService wfhTransactionService, CurrentUserAccessor user, PermissionSettings permissions)
        {
            _wfhTransactionService = wfhTransactionService;
            _user = user;
            _permissions = permissions;
        }


        /// <summary>
        /// Applies for a work-from-home request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionSelf</c>
        /// </remarks>
        /// <param name="applyWfhRequest">The work-from-home application details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful application, HTTP 400 if application fails.</returns>
        /// <response code="200">If work-from-home was successfully applied</response>
        /// <response code="400">If the request is null or invalid, or if work-from-home cannot be applied</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("apply")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ApplyWfh([FromBody] ApplyWfhRequest applyWfhRequest, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canApply = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhActionSelf, ct);

            if (!canApply && applyWfhRequest.EmpId != userId)
                return Forbid();

            if (applyWfhRequest == null)
            {
                return BadRequest(new { message = "ApplyWfhRequest cannot be null." });
            }

            var result = await _wfhTransactionService.ApplyWfh(applyWfhRequest, userId);

            return result.CanApply
                ? Ok(new { message = "Wfh applied successfully" })
                : BadRequest(new { message = $"Cannot apply Wfh. {result.FailureReason}" });
        }

        /// <summary>
        /// Approves a work-from-home application by a manager.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionApprover</c>
        /// </remarks>
        /// <param name="id">Work-from-home Transaction ID to approve.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful approval, HTTP 400 if approval fails.</returns>
        /// <response code="200">If work-from-home application was successfully approved</response>
        /// <response code="400">If the work-from-home approval fails</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If work-from-home transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("{id}/approve")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ApproveWfh(long id, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            var wfhTransactionDto = await _wfhTransactionService.GetWfhHistory(new WfhHistoryQuery());

            var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(userId, ct);

            if (!reportingTeamUserIds.Contains(0))
            {
                return Forbid();
            }

            if (!reportingTeamUserIds.Contains(0))
            {
                return NotFound(new { message = "work-from-home transaction not found." });
            }

            var result = await _wfhTransactionService.ApproveWfh(id, userId);
            return result
                ? Ok(new { message = "Work-from-home request approved successfully" })
                : BadRequest(new { message = "Failed to approve work-from-home request" });
        }

        /// <summary>
        /// Rejects a work-from-home request by a manager.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionApprover</c>
        /// </remarks>
        /// <param name="id">Work-from-home Transaction ID to reject.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful rejection, HTTP 400 if rejection fails.</returns>
        /// <response code="200">If work-from-home was successfully rejected</response>
        /// <response code="400">If the work-from-home rejection fails</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If work-from-home transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("{id}/reject")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RejectLeave(long id, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhActionApprover, ct);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var leaveTransactionDto = await _wfhTransactionService.GetWfhTransactionByIdAsync(id);

            if (leaveTransactionDto == null)
            {
                return NotFound(new { message = "work-from-home transaction not found." });
            }

            var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(userId, ct);

            if (!reportingTeamUserIds.Contains(leaveTransactionDto.EmpId))
            {
                return Forbid();
            }

            var result = await _wfhTransactionService.RejectWfh(id, userId);
            return result
                ? Ok(new { message = "Work-from-home request rejected successfully" })
                : BadRequest(new { message = "Failed to reject work-from-home request" });
        }

        /// <summary>
        /// Withdraws a pending work-from-home request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionSelf</c>
        /// </remarks>
        /// <param name="id">Work-from-home Transaction ID to withdraw.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful withdrawal, HTTP 400 if withdrawal fails.</returns>
        /// <response code="200">If work-from-home was successfully withdrawn</response>
        /// <response code="400">If the work-from-home withdrawal fails</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If work-from-home transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("{id}/withdraw")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> WithdrawWfh(long id, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhActionSelf, ct);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var result = await _wfhTransactionService.WithdrawWfh(id, userId);
            return result
                ? Ok(new { message = "Work-from-home request withdrawn successfully" })
                : BadRequest(new { message = "Failed to withdraw work-from-home request" });
        }

        /// <summary>
        /// Revoke an approved work-from-home request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionSelf</c> or <c>WfhManagement.WfhActionApprover</c>
        /// </remarks>
        /// <param name="id">Work-from-home Transaction ID to revoke.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful revocation, HTTP 400 if revocation fails.</returns>
        /// <response code="200">If work-from-home was successfully revoked</response>
        /// <response code="400">If the work-from-home revocation fails</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If work-from-home transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("{id}/revoke")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RevokeLeave(long id, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            var canPerformActionSelf = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhActionSelf, ct);
            var canPerformActionApprover = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhActionApprover, ct);

            if (!canPerformActionSelf && !canPerformActionApprover)
            {
                return Forbid();
            }

            var result = await _wfhTransactionService.RevokeWfh(id, userId);
            return result
                ? Ok(new { message = "Work-from-home request cancelled successfully" })
                : BadRequest(new { message = "Failed to cancel work-from-home request" });
        }

        /// <summary>
        /// Gets work-from-home history based on provided filters.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhViewSelf</c>, <c>WfhManagement.WfhViewTeam</c>, or <c>WfhManagement.WfhViewCompany</c>
        /// </remarks>
        /// <param name="query">Query parameters for filtering work-from-home history.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with paged list of work-from-home transactions.</returns>
        /// <response code="200">Returns the work-from-home history based on the query filters</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("history")]
        [ProducesResponseType(typeof(PagedResult<WfhTransactionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetLeaveHistory([FromQuery] WfhHistoryQuery query, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
            {
                return Forbid();
            }

            var leaveHistory = await _wfhTransactionService.GetWfhHistory(query);

            return Ok(leaveHistory);
        }

        /// <summary>
        /// Retrieves a Work From Home (WFH) transaction by its unique identifier.
        /// </summary>
        /// <remarks>The user's permissions are checked to determine whether they can view the requested
        /// WFH transaction. Permissions are evaluated at the self, team, or company level. If the user lacks the
        /// required permissions, the request is denied with a <see cref="ForbidResult"/>.</remarks>
        /// <param name="id">The unique identifier of the WFH transaction to retrieve.</param>
        /// <param name="ct">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>An <see cref="IActionResult"/> containing the WFH transaction details if found and accessible to the user;
        /// otherwise, a <see cref="NotFoundResult"/> if the transaction does not exist, or a <see cref="ForbidResult"/>
        /// if the user does not have the necessary permissions to view the transaction.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(WfhTransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetWfhTransactionById(long id, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            var wfhTransactionDto = await _wfhTransactionService.GetWfhTransactionByIdAsync(id);
            if (wfhTransactionDto == null)
            {
                return NotFound(new { message = "WFH transaction not found." });
            }
            var canViewSelf = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, _permissions.WfhManagement.WfhViewCompany, ct);
            if (!canViewCompany)
            {
                if (canViewTeam)
                {
                    var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(userId, ct);
                    if (!reportingTeamUserIds.Contains(wfhTransactionDto.EmpId))
                    {
                        return Forbid();
                    }
                }
                else if (canViewSelf)
                {
                    if (wfhTransactionDto.EmpId != userId)
                    {
                        return Forbid();
                    }
                }
                else
                {
                    return Forbid();
                }
            }
            return Ok(wfhTransactionDto);
        }
    }
}
