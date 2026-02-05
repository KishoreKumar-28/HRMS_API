using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.Response;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave.
    /// Provides endpoints to manage leave for employees.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 400 for bad requests, 404 for not found, and 500 for internal errors.
    ///
    /// Requires permission(s):
    /// <list type="bullet">
    /// <item><description><c>LeaveManagement.ManageLeaveEntitlement</c></description></item>
    /// <item><description><c>LeaveManagement.LeaveActionSelf</c></description></item>
    /// <item><description><c>LeaveManagement.LeaveActionSelfOverride</c> (apply on behalf of other employees)</description></item>
    /// <item><description><c>LeaveManagement.LeaveActionApprover</c></description></item>
    /// <item><description><c>LeaveManagement.LeaveViewSelf</c></description></item>
    /// <item><description><c>LeaveManagement.LeaveViewTeam</c></description></item>
    /// <item><description><c>LeaveManagement.LeaveViewCompany</c></description></item>
    /// <item><description><c>LeaveManagement.LeaveActionOverride</c> (approve/reject/revoke override actions)</description></item>
    /// </list>
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveManagerService _leaveManagerService;
        private readonly ILeaveTransactionService _leaveTransactionService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="LeaveController"/> class.
        /// </summary>
        /// <param name="leaveManagerService">The service for managing leave operations.</param>
        /// <param name="leaveTransactionService">The service for managing leave transactions.</param>
        /// <param name="user">The accessor for current user information.</param>
        /// <param name="permissions">The configured permission settings.</param>
        public LeaveController(ILeaveManagerService leaveManagerService, ILeaveTransactionService leaveTransactionService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _leaveManagerService = leaveManagerService ?? throw new ArgumentNullException(nameof(leaveManagerService));
            _leaveTransactionService = leaveTransactionService ?? throw new ArgumentNullException(nameof(leaveTransactionService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Credits leave entitlements for an employee.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        /// <param name="creditLeaveRequest">The request containing employee ID to credit leave for.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with updated leave entitlements, or HTTP 400 on error.</returns>
        /// <response code="200">Returns the updated leave entitlements</response>
        /// <response code="400">If the request data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("credit")]
        [ProducesResponseType(typeof(List<LeaveEntitlementDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreditEmployeeLeaves([FromBody] CreditLeaveRequest creditLeaveRequest, CancellationToken ct)
        {
            // Get the current user's ID
            var userId = _user.UserIdInt();

            var canCredit = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, ct);

            if (!canCredit)
            {
                return Forbid();
            }

            if (creditLeaveRequest == null)
            {
                return BadRequest(new { message = "CreditLeaveRequest cannot be null." });
            }

            List<LeaveEntitlementDto>? leaveEntitlements = await _leaveManagerService.CreditEmployeeLeave(creditLeaveRequest, userId);

            return Ok(leaveEntitlements);
        }

        /// <summary>
        /// Applies for a leave.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.LeaveActionSelf</c>
        /// If applying for another employee (request body <c>EmpId</c> != current user), also requires: <c>LeaveManagement.LeaveActionSelfOverride</c>
        /// </remarks>
        /// <param name="applyLeaveRequest">The leave application details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful application, HTTP 400 if application fails.</returns>
        /// <response code="200">If leave was successfully applied</response>
        /// <response code="400">If the request is null or invalid, or if leave cannot be applied</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("apply")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ApplyLeave([FromBody] ApplyLeaveRequest applyLeaveRequest, CancellationToken ct)
        {
            if (applyLeaveRequest == null)
            {
                return BadRequest(new { message = "ApplyLeaveRequest cannot be null." });
            }

            var loggedInUserId = _user.UserIdInt();

            var targetEmpId = applyLeaveRequest.EmpId ?? loggedInUserId;
            var isProxy = targetEmpId != loggedInUserId;

            var canApplySelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionSelf, ct);
            if (!canApplySelf)
                return Forbid();

            if (isProxy)
            {
                // Proxy apply permission must always be checked against the acting (logged-in) user only.
                var canSelfOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionSelfOverride, ct);
                if (!canSelfOverride)
                    return Forbid();
            }

            var result = await _leaveManagerService.ApplyLeave(applyLeaveRequest, targetEmpId);

            return result.CanApply
                ? Ok(new { message = "Leave applied successfully", data = result.Data })
                : BadRequest(new { message = $"Cannot apply leave. {result.FailureReason}" });
        }

        /// <summary>
        /// Approves a leave request by a manager.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.LeaveActionApprover</c>
        /// Users with <c>LeaveManagement.LeaveActionOverride</c> can approve without being an approver.
        /// </remarks>
        /// <param name="id">Leave Transaction ID to approve.</param>
        /// <param name="request">Optional request body containing remarks for the approval.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful approval, HTTP 400 if approval fails.</returns>
        /// <response code="200">If leave was successfully approved</response>
        /// <response code="400">If the leave approval fails</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("{id}/approve")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ApproveLeave(long id, [FromBody] ApproveLeaveRequest? request, CancellationToken ct)
        {
            int loggedInUserId = _user.UserIdInt();
            var targetApproverId = loggedInUserId;

            var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApprover, ct);
            var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApproverOverride, ct);

            // Either an approver (normal flow) or a superuser (override flow) can approve.
            if (!canApprove && !canOverride)
                return Forbid();

            var leaveTransactionDto = await _leaveTransactionService.GetLeaveTransactionByIdAsync(id);

            if (leaveTransactionDto == null)
            {
                return NotFound(new { message = "leave transaction not found." });
            }

            if (!canOverride)
            {
                var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(targetApproverId, ct);

                if (!reportingTeamUserIds.Contains(leaveTransactionDto.EmpId))
                {
                    return Forbid();
                }
            }

            var result = await _leaveManagerService.ApproveLeave(id, targetApproverId, request?.Remarks);
            return result
                ? Ok(new { message = "Leave request approved successfully" })
                : BadRequest(new { message = "Failed to approve leave request" });
        }

        /// <summary>
        /// Rejects a leave request by a manager.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.LeaveActionApprover</c>
        /// Users with <c>LeaveManagement.LeaveActionOverride</c> can reject without being an approver.
        /// </remarks>
        /// <param name="id">Leave Transaction ID to reject.</param>
        /// <param name="request">Optional request body containing remarks for the rejection.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful rejection, HTTP 400 if rejection fails.</returns>
        /// <response code="200">If leave was successfully rejected</response>
        /// <response code="400">If the leave rejection fails</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("{id}/reject")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RejectLeave(long id, [FromBody] RejectLeaveRequest? request, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            var canApprove = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveActionApprover, ct);
            var canOverride = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveActionApproverOverride, ct);

            if (!canApprove && !canOverride)
                return Forbid();

            var leaveTransactionDto = await _leaveTransactionService.GetLeaveTransactionByIdAsync(id);

            if (leaveTransactionDto == null)
            {
                return NotFound(new { message = "leave transaction not found." });
            }

            if (!canOverride)
            {
                var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(userId, ct);

                if (!reportingTeamUserIds.Contains(leaveTransactionDto.EmpId))
                {
                    return Forbid();
                }
            }

            var result = await _leaveManagerService.RejectLeave(id, userId, request?.Remarks);
            return result
                ? Ok(new { message = "Leave request rejected successfully" })
                : BadRequest(new { message = "Failed to reject leave request" });
        }

        /// <summary>
        /// Withdraws a pending leave request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.LeaveActionSelf</c>
        /// If withdrawing for another employee, also requires: <c>LeaveManagement.LeaveActionSelfOverride</c>
        /// </remarks>
        /// <param name="id">Leave Transaction ID to withdraw.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful withdrawal, HTTP 400 if withdrawal fails.</returns>
        /// <response code="200">If leave was successfully withdrawn</response>
        /// <response code="400">If the leave withdrawal fails</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("{id}/withdraw")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> WithdrawLeave(long id, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            var canSelf = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveActionSelf, ct);
            var canSelfOverride = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveActionSelfOverride, ct);

            if (!canSelf && !canSelfOverride)
                return Forbid();

            // Enforce proxy-withdraw permission only when withdrawing someone else's leave.
            // (Service layer also enforces this defensively.)
            var leaveTransactionDto = await _leaveTransactionService.GetLeaveTransactionByIdAsync(id);
            if (leaveTransactionDto == null)
                return NotFound(new { message = "leave transaction not found." });

            if (leaveTransactionDto.EmpId != userId && !canSelfOverride)
                return Forbid();

            var result = await _leaveManagerService.WithdrawLeave(id, userId);
            return result
                ? Ok(new { message = "Leave request withdrawn successfully" })
                : BadRequest(new { message = "Failed to withdraw leave request" });
        }

        /// <summary>
        /// Revoke an approved leave.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.LeaveActionSelf</c> or <c>LeaveManagement.LeaveActionApprover</c>
        /// Users with <c>LeaveManagement.LeaveActionOverride</c> can revoke (override flow).
        /// </remarks>
        /// <param name="id">Leave Transaction ID to revoke.</param>
        /// <param name="request">Optional request body containing remarks for the revocation. Remarks will be appended to existing remarks.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 on successful revocation, HTTP 400 if revocation fails.</returns>
        /// <response code="200">If leave was successfully revoked</response>
        /// <response code="400">If the leave revocation fails</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("{id}/revoke")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RevokeLeave(long id, [FromBody] RevokeLeaveRequest? request, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            var canPerformActionSelf = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveActionSelf, ct);
            var canPerformActionApprover = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveActionApprover, ct);
            var canOverride = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveActionApproverOverride, ct);


            if (!canPerformActionSelf && !canPerformActionApprover && !canOverride)
            {
                return Forbid();
            }

            var result = await _leaveManagerService.RevokeLeave(id, userId, request?.Remarks);
            return result
                ? Ok(new { message = "Leave request cancelled successfully" })
                : BadRequest(new { message = "Failed to cancel leave request" });
        }


        /// <summary>
        /// Gets a specific leave transaction by ID.
        /// </summary>
        /// <param name="id">Leave transaction ID.</param>
        /// <returns>HTTP 200 with LeaveTransactionDto if found, otherwise HTTP 404.</returns>
        /// <response code="200">Returns the leave transaction with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave transaction with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LeaveTransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetLeaveTransactionById(int id)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveViewSelf, new CancellationToken());
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveViewTeam,  new());
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveViewCompany, new());

            if (!canViewSelf && !canViewTeam && !canViewCompany)
            {
                return Forbid();
            }

            var leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(id);

            return Ok(leaveTransaction);
        }


        /// <summary>
        /// Gets leave history based on provided filters.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.LeaveViewSelf</c>, <c>LeaveManagement.LeaveViewTeam</c>, or <c>LeaveManagement.LeaveViewCompany</c>
        /// </remarks>
        /// <param name="query">Query parameters for filtering leave history.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with paged list of leave transactions.</returns>
        /// <response code="200">Returns the leave history based on the query filters</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("history")]
        [ProducesResponseType(typeof(PagedResult<LeaveTransactionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetLeaveHistory([FromBody] LeaveHistoryQuery query, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
            {
                return Forbid();
            }

            var leaveHistory = await _leaveManagerService.GetLeaveHistory(query);

            return Ok(leaveHistory);
        }

        /// <summary>
        /// Calculates the number of leave days between two dates, considering leave day parts.
        /// </summary>
        /// <remarks>
        /// Requires authenticated user.
        /// </remarks>
        /// <param name="request">The request containing calculation parameters.</param>
        /// <returns>HTTP 200 with the calculated leave days.</returns>
        /// <response code="200">Returns the calculated leave days</response>
        /// <response code="400">If the request data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("calculate-leave-days")]
        [ProducesResponseType(typeof(LeaveDaysResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CalculateLeaveDays([FromBody] LeaveDaysCalculationRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { message = "Request cannot be null." });
            }

            var response = await _leaveManagerService.CalculateLeaveDays(
                request.EmployeeId,
                request.LeaveTypeId,
                request.FromDate,
                request.FromLeaveDayPart,
                request.ToDate,
                request.ToLeaveDayPart
            );

            return Ok(response);
        }

        /// <summary>
        /// Performs bulk actions on leave requests approve or reject (only) multiple leaves.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.LeaveActionApprover</c>
        /// </remarks>
        /// <param name="request">The request containing leave transaction IDs and the action status.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with the bulk action response, or HTTP 400 on error.</returns>
        /// <response code="200">Returns the result of the bulk leave action</response>
        /// <response code="400">If the request data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("bulk-action")]
        [ProducesResponseType(typeof(BulkLeaveActionResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BulkLeaveAction([FromBody] BulkLeaveActionRequest request, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.LeaveActionApprover, ct);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (request == null || request.LeaveTransactionIds == null || request.LeaveTransactionIds.Count == 0)
            {
                return BadRequest(new { message = "BulkLeaveActionRequest cannot be null and must contain at least one leave transaction ID." });
            }

            var response = await _leaveManagerService.BulkLeaveAction(request.LeaveTransactionIds, request.Status, userId);

            return Ok(response);
        }

        /// <summary>
        /// Gets all possible leave statuses.
        /// </summary>
        /// <remarks>
        /// Requires authenticated user.
        /// </remarks>
        /// <returns>HTTP 200 with array of leave statuses.</returns>
        /// <response code="200">Returns the list of leave statuses</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("statuses")]
        [ProducesResponseType(typeof(object[]), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetLeaveStatuses()
        {
            var statuses = new[]
            {
                        new { Id = LeaveStatusConstants.Pending, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Pending) },
                        new { Id = LeaveStatusConstants.Approved, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Approved) },
                        new { Id = LeaveStatusConstants.Rejected, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Rejected) },
                        new { Id = LeaveStatusConstants.Revoked, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Revoked) },
                        new { Id = LeaveStatusConstants.Withdrawn, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Withdrawn) }
                    };

            return Ok(statuses);
        }

        /// <summary>
        /// Gets all possible leave day parts.
        /// </summary>
        /// <remarks>
        /// Requires authenticated user.
        /// </remarks>
        /// <returns>HTTP 200 with array of leave day parts.</returns>
        /// <response code="200">Returns the list of leave day parts</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("leavedaypart")]
        [ProducesResponseType(typeof(object[]), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetLeaveDayParts()
        {
            var leaveDayParts = new[]
            {
                        new { Id = LeaveDayPartConstants.FirstHalf, Name = "FirstHalf", Value = LeaveDayPartConstants.GetLeaveValue(LeaveDayPartConstants.FirstHalf) },
                        new { Id = LeaveDayPartConstants.SecondHalf, Name = "SecondHalf", Value = LeaveDayPartConstants.GetLeaveValue(LeaveDayPartConstants.SecondHalf) },
                        new { Id = LeaveDayPartConstants.FullDay, Name = "FullDay", Value = LeaveDayPartConstants.GetLeaveValue(LeaveDayPartConstants.FullDay) }
            };

            return Ok(leaveDayParts);
        }

        /// <summary>
        /// Bulk credits leave entitlements for all active employees in a company.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        [HttpPost("credit/bulk/company")]
        [ProducesResponseType(typeof(BulkLeaveActionResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BulkCreditLeaveByCompany([FromBody] BulkLeaveCreditRequest request, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            var canCredit = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, ct);
            if (!canCredit)
                return Forbid();

            if (request == null || request.CompanyId == Guid.Empty)
                return BadRequest(new { message = "CompanyId is required." });

            var result = await _leaveManagerService.BulkCreditEmployeeLeaveByCompanyAsync(request.CompanyId, userId, ct);
            return Ok(result);
        }
    }
}
