using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Response;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.WFHManagement
{
    /// <summary>
    /// Provides API endpoints for managing work-from-home requests and related operations.
    /// </summary>
    /// <remarks>
    /// This controller is secured with authorization and produces responses in JSON format.
    /// All routes are prefixed with "api/WFH".
    ///
    /// Requires permission(s):
    /// <list type="bullet">
    /// <item><description><c>WFHManagement.WfhActionSelf</c></description></item>
    /// <item><description><c>WFHManagement.WfhActionSelfOverride</c> (apply/withdraw on behalf of other employees)</description></item>
    /// <item><description><c>WFHManagement.WfhActionApprover</c></description></item>
    /// <item><description><c>WFHManagement.WfhActionApproverOverride</c> (approve/reject/revoke override actions)</description></item>
    /// <item><description><c>WFHManagement.WfhViewSelf</c></description></item>
    /// <item><description><c>WFHManagement.WfhViewTeam</c></description></item>
    /// <item><description><c>WFHManagement.WfhViewCompany</c></description></item>
    /// </list>
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class WfhController : ControllerBase
    {
        private readonly IWfhTransactionService _wfhTransactionService;
        private readonly IWfhManagerService _wfhManagerService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="WfhController"/> class.
        /// </summary>
        /// <param name="wfhTransactionService">The service used to manage work-from-home transactions.</param>
        /// <param name="wfhManagerService">The service used to manage work-from-home operations.</param>
        /// <param name="user">Provides information about the current user.</param>
        /// <param name="permissions">The permission settings used to determine access control for the controller's operations.</param>
        public WfhController(IWfhTransactionService wfhTransactionService, IWfhManagerService wfhManagerService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _wfhTransactionService = wfhTransactionService ?? throw new ArgumentNullException(nameof(_wfhTransactionService));
            _wfhManagerService = wfhManagerService ?? throw new ArgumentNullException(nameof(_wfhManagerService));
            _user = user ?? throw new ArgumentNullException(nameof(_user));
        }


        /// <summary>
        /// Applies for a work-from-home request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionSelf</c>
        /// If applying for another employee (request body <c>EmpId</c> != current user), also requires: <c>WfhManagement.WfhActionSelfOverride</c>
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
            if (applyWfhRequest == null)
            {
                return BadRequest(new { message = "ApplyWfhRequest cannot be null." });
            }

            var loggedInUserId = _user.UserIdInt();
            var targetEmpId = applyWfhRequest.EmpId ?? loggedInUserId;
            var isProxy = targetEmpId != loggedInUserId;

            var canApplySelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionSelf, ct);
            if (!canApplySelf)
                return Forbid();

            if (isProxy)
            {
                var canSelfOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionSelfOverride, ct);
                if (!canSelfOverride)
                    return Forbid();
            }

            var result = await _wfhManagerService.ApplyWfh(applyWfhRequest, targetEmpId);

            return result.CanApply
                ? Ok(new { message = "Wfh applied successfully", data = result.Data })
                : BadRequest(new { message = $"Cannot apply Wfh. {result.FailureReason}" });
        }

        /// <summary>
        /// Approves a work-from-home application by a manager.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionApprover</c>
        /// Users with <c>WfhManagement.WfhActionApproverOverride</c> can approve without being an approver.
        /// </remarks>
        /// <param name="id">Work-from-home Transaction ID to approve.</param>
        /// <param name="request">Optional request body containing remarks for the approval.</param>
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
        public async Task<IActionResult> ApproveWfh(long id, [FromBody] ApproveWfhRequest? request, CancellationToken ct)
        {
            int loggedInUserId = _user.UserIdInt();
            var targetApproverId = loggedInUserId;

            var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApprover, ct);
            var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApproverOverride, ct);

            if (!canApprove && !canOverride)
                return Forbid();

            var wfhTransactionDto = await _wfhManagerService.GetWfhTransactionByIdAsync(id);

            if (wfhTransactionDto == null)
            {
                return NotFound(new { message = "Work from home transaction not found." });
            }

            if (!canOverride)
            {
                var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(targetApproverId, ct);

                if (!reportingTeamUserIds.Contains(wfhTransactionDto.EmpId))
                {
                    return Forbid();
                }
            }

            var result = await _wfhManagerService.ApproveWfh(id, targetApproverId, request?.Remarks);
            return result
                ? Ok(new { message = "Work from home request approved successfully" })
                : BadRequest(new { message = "Failed to approve Work from home request" });
        }

        /// <summary>
        /// Rejects a work-from-home request by a manager.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionApprover</c>
        /// Users with <c>WfhManagement.WfhActionApproverOverride</c> can reject without being an approver.
        /// </remarks>
        /// <param name="id">Work-from-home Transaction ID to reject.</param>
        /// <param name="request">Optional request body containing remarks for the rejection.</param>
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
        public async Task<IActionResult> RejectWfh(long id, [FromBody] RejectWfhRequest? request, CancellationToken ct)
        {
            int loggedInUserId = _user.UserIdInt();

            var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApprover, ct);
            var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApproverOverride, ct);

            if (!canApprove && !canOverride)
                return Forbid();

            var wfhTransactionDto = await _wfhManagerService.GetWfhTransactionByIdAsync(id);

            if (wfhTransactionDto == null)
            {
                return NotFound(new { message = "Work from home transaction not found." });
            }

            if (!canOverride)
            {
                var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(loggedInUserId, ct);

                if (!reportingTeamUserIds.Contains(wfhTransactionDto.EmpId))
                {
                    return Forbid();
                }
            }

            var result = await _wfhManagerService.RejectWfh(id, loggedInUserId, request?.Remarks);
            return result
                ? Ok(new { message = "Work from home request rejected successfully" })
                : BadRequest(new { message = "Failed to reject Work from home request" });
        }

        /// <summary>
        /// Withdraws a pending work-from-home request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionSelf</c>
        /// If withdrawing for another employee, also requires: <c>WfhManagement.WfhActionSelfOverride</c>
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

            var canSelf = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhActionSelf, ct);
            var canSelfOverride = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhActionSelfOverride, ct);

            if (!canSelf && !canSelfOverride)
                return Forbid();

            var wfhTransactionDto = await _wfhManagerService.GetWfhTransactionByIdAsync(id);

            if (wfhTransactionDto == null)
            {
                return NotFound(new { message = "Work from home transaction not found." });
            }

            if (wfhTransactionDto.EmpId != userId && !canSelfOverride)
                return Forbid();


            var result = await _wfhManagerService.WithdrawWfh(id, userId);
            return result
                ? Ok(new { message = "Work from home request withdrawn successfully" })
                : BadRequest(new { message = "Failed to withdraw Work from home request" });
        }

        /// <summary>
        /// Revoke an approved work-from-home request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhActionSelf</c> or <c>WfhManagement.WfhActionApprover</c>
        /// Users with <c>WfhManagement.WfhActionApproverOverride</c> can revoke (override flow).
        /// </remarks>
        /// <param name="id">Work-from-home Transaction ID to revoke.</param>
        /// <param name="request">Optional request body containing remarks for the revocation.</param>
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
        public async Task<IActionResult> RevokeWfh(long id, [FromBody] RevokeWfhRequest? request, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            var canPerformActionSelf = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhActionSelf, ct);
            var canPerformActionApprover = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhActionApprover, ct);
            var canOverride = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhActionApproverOverride, ct);

            if (!canPerformActionSelf && !canPerformActionApprover && !canOverride)
            {
                return Forbid();
            }

            var wfhTransactionDto = await _wfhManagerService.GetWfhTransactionByIdAsync(id);

            if (wfhTransactionDto == null)
            {
                return NotFound(new { message = "Work from home transaction not found." });
            }


            var result = await _wfhManagerService.RevokeWfh(id, userId, request?.Remarks);
            return result
                ? Ok(new { message = "Work from home request cancelled successfully" })
                : BadRequest(new { message = "Failed to cancel Work from home request" });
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
        [HttpPost("history")]
        [ProducesResponseType(typeof(PagedResult<WfhTransactionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetWfhHistory([FromBody] WfhHistoryQuery query, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
            {
                return Forbid();
            }

            var wfhHistory = await _wfhManagerService.GetWfhHistory(query);

            return Ok(wfhHistory);
        }

        /// <summary>
        /// Retrieves a Work From Home (WFH) transaction by its unique identifier.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WfhManagement.WfhViewSelf</c>, <c>WfhManagement.WfhViewTeam</c>, or <c>WfhManagement.WfhViewCompany</c>
        /// </remarks>
        /// <param name="id">The unique identifier of the WFH transaction to retrieve.</param>
        /// <param name="ct">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>An <see cref="IActionResult"/> containing the WFH transaction details if found and accessible to the user;
        /// otherwise, a <see cref="NotFoundResult"/> if the transaction does not exist.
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

            var wfhTransactionDto = await _wfhManagerService.GetWfhTransactionByIdAsync(id);

            if (wfhTransactionDto == null)
            {
                return NotFound(new { message = "WFH transaction not found." });
            }
            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhViewCompany, ct);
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

        /// <summary>
        /// Performs bulk actions on work from home requests approve or reject (only) 
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WFHManagement.WfhActionApprover</c>
        /// </remarks>
        /// <param name="request">The request containing work from home transaction IDs and the action status.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with the bulk action response, or HTTP 400 on error.</returns>
        /// <response code="200">Returns the result of the bulk work from home action</response>
        /// <response code="400">If the request data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("bulk-action")]
        [ProducesResponseType(typeof(BulkWFHActionResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BulkWFHAction([FromBody] BulkWFHActionRequest request, CancellationToken ct)
        {
            var userId = _user.UserIdInt(); 

            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.WFHManagement.WfhActionApprover, ct);

            if (!canPerformAction)      
            {
                return Forbid();
            }

            if (request == null || request.WfhTransactionIds == null || request.WfhTransactionIds.Count == 0)
            {
                return BadRequest(new { message = "BulkWFHActionRequest cannot be null and must contain at least one work from home transaction ID." });
            }

            var response = await _wfhManagerService.BulkWFHAction(request.WfhTransactionIds, request.Status, userId);

            return Ok(response);
        }
    }
}
