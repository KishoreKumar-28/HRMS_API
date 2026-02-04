using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// API endpoints for managing offboarding approval workflows.
    /// </summary>
    /// <remarks>
    /// Requires authentication.
    /// 
    /// Routes are prefixed with <c>api/[controller]</c>.
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public sealed class OffboardApprovalController : ControllerBase
    {
        private readonly IOffboardApprovalService _approvalService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="OffboardApprovalController"/> class.
        /// </summary>
        /// <param name="approvalService">Service for offboarding approval operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public OffboardApprovalController(IOffboardApprovalService approvalService, CurrentUserAccessor user)
        {
            _approvalService = approvalService ?? throw new ArgumentNullException(nameof(approvalService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Retrieves approvals for an offboarding request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>offboarding.view.self</c>, <c>offboarding.view.team</c>, or <c>offboarding.view.company</c>
        /// </remarks>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="query">Optional query parameters to filter approvals.</param>
        /// <returns>A collection of approval records for the specified offboarding.</returns>
        [HttpGet("{offboardId}")]
        [ProducesResponseType(typeof(IEnumerable<OffboardApprovalDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetApprovals(long offboardId, [FromQuery] ApprovalsQuery query, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
                return Forbid();

            var result = await _approvalService.GetApprovalsAsync(offboardId, query);
            return result != null ? Ok(result) : BadRequest("Approval retrieval failed");
        }

        /// <summary>
        /// Submits an approval decision (approve or reject) for an offboarding request.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>offboarding.action.approver.manager</c> or <c>offboarding.action.approver.hr</c>
        /// depending on the approver role specified in the request.
        /// </remarks>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">The approval request containing the decision and optional feedback.</param>
        /// <returns>OK if the approval was submitted successfully; otherwise, BadRequest.</returns>
        [HttpPost("{offboardId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Approve(long offboardId, [FromBody] ApprovalRequestDto request, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            // Check role-specific permission based on the approver role in the request
            bool canApprove = false;
            if (request.ApproverRole == OffboardConstants.RoleManager)
            {
                canApprove = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingActionApproverManager, ct);
            }
            else if (request.ApproverRole == OffboardConstants.RoleHR)
            {
                canApprove = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingActionApproverHR, ct);
            }

            if (!canApprove)
                return Forbid();

            var success = await _approvalService.SubmitApprovalAsync(offboardId, request, userId);
            return success ? Ok() : BadRequest("Approval failed");
        }

        /// <summary>
        /// Lists approvals assigned to the current user (manager/HR).
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>offboarding.action.approver.manager</c> or <c>offboarding.action.approver.hr</c>
        /// </remarks>
        /// <param name="approvalType">
        /// Optional approval type filter (e.g., <c>Offboard</c>, <c>Revoke</c>). If not specified, returns all types.
        /// </param>
        /// <param name="status">
        /// Optional status filter (e.g., <c>Pending</c>, <c>Approved</c>, <c>Rejected</c>). If not specified, returns all approvals by default.
        /// </param>
        /// <param name="searchTerm">
        /// Optional search term to filter approvals by employee name, code, department, etc.
        /// </param>
        /// <returns>
        /// A collection of approval listing items for the current user, filtered by type, status, and search term if provided.
        /// </returns>
        [HttpGet("my-approvals")]
        [ProducesResponseType(typeof(IEnumerable<ApprovalListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyApprovals([FromQuery] string? approvalType = null, [FromQuery] string? status = null, [FromQuery] string? searchTerm = null, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();

            // Check if user has either manager or HR approver permission
            var canApproveAsManager = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingActionApproverManager, ct);
            var canApproveAsHR = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingActionApproverHR, ct);

            if (!canApproveAsManager && !canApproveAsHR)
                return Forbid();

            var result = await _approvalService.GetPendingApprovalsForUserAsync(userId, approvalType, status, searchTerm);
            return Ok(result);
        }
    }
}
