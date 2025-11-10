using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.WFHManagement
{
    /// <summary>
    /// Provides API endpoints for managing work-from-home (WFH) policy resources.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 400 for bad requests, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class WfhPolicyController : ControllerBase
    {
        private readonly IWfhPolicyService _wfhPolicyService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="WfhPolicyController"/> class.
        /// </summary>
        /// <param name="wfhPolicyService">The service for managing WFH policy operations.</param>
        /// <param name="user">The accessor for current user information.</param>
        /// <param name="permissions">The configured permission settings.</param>
        public WfhPolicyController(IWfhPolicyService wfhPolicyService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _wfhPolicyService = wfhPolicyService;
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(permissions));
        }

        /// <summary>
        /// Gets all WFH policies.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WFHManagement.ViewWfhPolicies</c>
        /// </remarks>
        /// <returns>HTTP 200 with list of WFH policies.</returns>
        /// <response code="200">Returns the list of WFH policies</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<WfhPolicyDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var userId = _user.UserIdInt();
            var canView = await _user.HasPermissionAsync(userId, _permissions.WFHManagement.ViewWfhPolicies);
            if (!canView) return Forbid();
            var policies = await _wfhPolicyService.GetAllWfhPolicyAsync();
            return Ok(policies);
        }

        /// <summary>
        /// Gets WFH policies by filter.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WFHManagement.ViewWfhPolicies</c>
        /// </remarks>
        /// <param name="companyId">Optional company identifier to filter by.</param>
        /// <param name="branchId">Optional branch identifier to filter by.</param>
        /// <param name="empTypeId">Optional employee type identifier to filter by.</param>
        /// <param name="employeeGradeId">Optional employee grade identifier to filter by.</param>
        /// <returns>HTTP 200 with filtered list of WFH policies.</returns>
        /// <response code="200">Returns the filtered list of WFH policies</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("filter")]
        [ProducesResponseType(typeof(IEnumerable<WfhPolicyDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFiltered([FromQuery] Guid? companyId, [FromQuery] int? branchId, [FromQuery] int? empTypeId, [FromQuery] int? employeeGradeId)
        {
            var userId = _user.UserIdInt();
            var canView = await _user.HasPermissionAsync(userId, _permissions.WFHManagement.ViewWfhPolicies);
            if (!canView) return Forbid();
            var policies = await _wfhPolicyService.GetWfhPolicyAsync(companyId, branchId, empTypeId, employeeGradeId);
            return Ok(policies);
        }

        /// <summary>
        /// Gets a WFH policy by ID.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WFHManagement.ManageWfhPolicies</c>
        /// </remarks>
        /// <param name="id">WFH policy ID.</param>
        /// <returns>HTTP 200 with WFH policy if found, otherwise HTTP 404.</returns>
        /// <response code="200">Returns the WFH policy with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If WFH policy with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(WfhPolicyDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(long id)
        {
            var userId = _user.UserIdInt();
            var canView = await _user.HasPermissionAsync(userId, _permissions.WFHManagement.ManageWfhPolicies);
            if (!canView) return Forbid();
            var policy = await _wfhPolicyService.GetWfhPolicyByIdAsync(id);
            if (policy == null) return NotFound(new { message = $"WFH policy with ID {id} not found" });
            return Ok(policy);
        }

        /// <summary>
        /// Creates a new WFH policy.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WFHManagement.ManageWfhPolicies</c>
        /// </remarks>
        /// <param name="dto">The WFH policy data to create.</param>
        /// <returns>HTTP 201 with created WFH policy.</returns>
        /// <response code="201">Returns the created WFH policy</response>
        /// <response code="400">If the request data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(WfhPolicyDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] WfhPolicyDto dto)
        {
            var userId = _user.UserIdInt();
            var canCreate = await _user.HasPermissionAsync(userId, _permissions.WFHManagement.ManageWfhPolicies);
            if (!canCreate) return Forbid();
            if (dto == null) return BadRequest(new { message = "WFH policy data cannot be null." });
            dto.CreatedBy = userId;
            var created = await _wfhPolicyService.CreateWfhPolicyAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.WfhPolicyId }, created);
        }

        /// <summary>
        /// Updates an existing WFH policy.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WFHManagement.ManageWfhPolicies</c>
        /// </remarks>
        /// <param name="dto">The WFH policy data with updated information.</param>
        /// <returns>HTTP 200 with updated WFH policy.</returns>
        /// <response code="200">Returns the updated WFH policy</response>
        /// <response code="400">If the request data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If WFH policy with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut]
        [ProducesResponseType(typeof(WfhPolicyDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromBody] WfhPolicyDto dto)
        {
            var userId = _user.UserIdInt();
            var canUpdate = await _user.HasPermissionAsync(userId, _permissions.WFHManagement.ManageWfhPolicies);
            if (!canUpdate) return Forbid();
            if (dto == null) return BadRequest(new { message = "WFH policy data cannot be null." });
            dto.EditedBy = userId;
            var updated = await _wfhPolicyService.UpdateWfhPolicyAsync(dto);
            if (updated == null || updated.WfhPolicyId == 0) return NotFound(new { message = "WFH policy not found for update." });
            return Ok(updated);
        }

        /// <summary>
        /// Deletes a WFH policy by ID.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>WFHManagement.ManageWfhPolicies</c>
        /// </remarks>
        /// <param name="id">WFH policy ID to delete.</param>
        /// <returns>HTTP 200 on successful deletion, HTTP 404 if deletion fails.</returns>
        /// <response code="200">If WFH policy was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If WFH policy with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            var userId = _user.UserIdInt();
            var canDelete = await _user.HasPermissionAsync(userId, _permissions.WFHManagement.ManageWfhPolicies);
            if (!canDelete) return Forbid();
            var result = await _wfhPolicyService.DeleteWfhPolicyAsync(id, userId);
            if (!result) return NotFound(new { message = $"WFH policy with ID {id} not found or could not be deleted." });
            return Ok(new { message = "WFH policy deleted successfully." });
        }
    }
}
