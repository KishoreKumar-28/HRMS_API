using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// API controller for managing employee offboarding checklist items.
    /// </summary>
    /// <remarks>
    /// Requires authentication.
    /// 
    /// Routes are prefixed with <c>api/[controller]</c>.
    /// Use this controller to retrieve checklist items associated with a specific employee clearance or offboarding.
    /// </remarks>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public sealed class OffboardingChecklistController : ControllerBase
    {
        private readonly IEmployeeOffboardingChecklistService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the OffboardingChecklistController class with the specified employee
        /// offboarding checklist service.
        /// </summary>
        /// <param name="service">The service used to manage employee offboarding checklists. Cannot be null.</param>
        /// <param name="user">Accessor for current user information.</param>
        public OffboardingChecklistController(IEmployeeOffboardingChecklistService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets employee offboarding checklist items by clearance id.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingViewSelf</c>, <c>OffboardingManagement.OffboardingViewTeam</c>, or <c>OffboardingManagement.OffboardingViewCompany</c>
        /// </remarks>
        /// <param name="employeeClearanceId">The employee clearance id.</param>
        /// <response code="200">Returns the checklist items.</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="403">If the user does not have permission.</response>
        [HttpGet("by-clearance/{employeeClearanceId:long}")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeOffboardingChecklistDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetByClearanceId(long employeeClearanceId, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
                return Forbid();

            var result = await _service.GetByEmployeeClearanceIdAsync(employeeClearanceId);
            return Ok(result);
        }

        /// <summary>
        /// Gets employee offboarding checklist items by offboard id.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingViewSelf</c>, <c>OffboardingManagement.OffboardingViewTeam</c>, or <c>OffboardingManagement.OffboardingViewCompany</c>
        /// </remarks>
        /// <param name="offboardId">The offboard id.</param>
        /// <response code="200">Returns the checklist items.</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="403">If the user does not have permission.</response>
        [HttpGet("by-offboard/{offboardId:long}")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeOffboardingChecklistDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetByOffboardId(long offboardId, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
                return Forbid();

            var result = await _service.GetByOffboardIdAsync(offboardId);
            return Ok(result);
        }

        /// <summary>
        /// Saves an HR response for a checklist item.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.ManageOffboardingChecklists</c>
        /// 
        /// Provide either <c>EmployeeClearanceId</c> or <c>OffboardId</c> (at least one is required).
        /// </remarks>
        /// <param name="request">Checklist response payload.</param>
        /// <response code="200">Returns the updated checklist item.</response>
        /// <response code="400">If the request is invalid.</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="403">If the user does not have permission.</response>
        [HttpPost("response")]
        [ProducesResponseType(typeof(EmployeeOffboardingChecklistDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> SaveResponse(
            [FromBody] SaveOffboardingChecklistResponseRequestDto request,
            CancellationToken ct = default)
        {
            var updatedBy = _user.UserIdInt();

            var canManageChecklists = await _user.HasPermissionAsync(updatedBy, PermissionConstants.OffboardingManagement.ManageOffboardingChecklists, ct);
            if (!canManageChecklists)
                return Forbid();

            if (request is null || request.ChecklistId <= 0)
                return BadRequest("checklistId is required");

            if (request.EmployeeClearanceId.GetValueOrDefault() <= 0 && request.OffboardId.GetValueOrDefault() <= 0)
                return BadRequest("employeeClearanceId or offboardId is required");

            var result = await _service.SaveChecklistResponseAsync(request, updatedBy);

            if (result.ChecklistId == 0)
                return BadRequest("Unable to save checklist response");

            return Ok(result);
        }

        /// <summary>
        /// Saves multiple HR responses for checklist items.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.ManageOffboardingChecklists</c>
        /// 
        /// Provide exactly one of <c>EmployeeClearanceId</c> or <c>OffboardId</c> at the request root.
        /// All items in <c>Items</c> are saved under the same scope.
        /// </remarks>
        /// <param name="request">Bulk checklist responses payload.</param>
        /// <response code="200">Returns the updated checklist items.</response>
        /// <response code="400">If the request is invalid.</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="403">If the user does not have permission.</response>
        [HttpPost("responses")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeOffboardingChecklistDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> SaveResponses(
            [FromBody] SaveOffboardingChecklistResponsesRequestDto request,
            CancellationToken ct = default)
        {
            var updatedBy = _user.UserIdInt();

            var canManageChecklists = await _user.HasPermissionAsync(updatedBy, PermissionConstants.OffboardingManagement.ManageOffboardingChecklists, ct);
            if (!canManageChecklists)
                return Forbid();

            if (request is null || request.Items is null || request.Items.Count == 0)
                return BadRequest("items is required");

            var hasClearanceScope = request.EmployeeClearanceId.GetValueOrDefault() > 0;
            var hasOffboardScope = request.OffboardId.GetValueOrDefault() > 0;

            if (!hasClearanceScope && !hasOffboardScope)
                return BadRequest("employeeClearanceId or offboardId is required");

            if (hasClearanceScope && hasOffboardScope)
                return BadRequest("Provide either employeeClearanceId or offboardId (not both)");

            if (request.Items.Any(i => i is null || i.ChecklistId <= 0))
                return BadRequest("each item must include a valid checklistId");

            if (request.Items.Any(i => i.IsChecked is null))
                return BadRequest("isChecked is required for each item");

            var result = await _service.SaveChecklistResponsesAsync(request, updatedBy);
            return Ok(result);
        }
    }
}
