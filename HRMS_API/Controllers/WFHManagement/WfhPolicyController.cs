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
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class WfhPolicyController : ControllerBase
    {
        private readonly IWfhPolicyService _wfhPolicyService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;


        public WfhPolicyController(IWfhPolicyService wfhPolicyService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _wfhPolicyService = wfhPolicyService;
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(permissions));
        }

        /// <summary>
        /// Gets all WFH policies.
        /// </summary>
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
