using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave Policies.
    /// Provides endpoints to create, read, update, and delete leave policies.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 204 for no content, 400 for bad requests, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class LeavePoliciesController : ControllerBase
    {
        private readonly ILeavePolicyService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the LeavePoliciesController class.
        /// </summary>
        /// <param name="service">Service for leave policy business logic.</param>
        /// <param name="user">Current user accessor for user information.</param>
        /// <param name="permissions">Permissions settings for authorization.</param>
        public LeavePoliciesController(ILeavePolicyService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissions.Value ?? throw new ArgumentNullException(nameof(permissions));
        }

        /// <summary>
        /// Gets all Leave Policies.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeavePolicies</c>
        /// </remarks>
        /// <returns>HTTP 200 with collection of leave policies.</returns>
        /// <response code="200">Returns the collection of leave policies</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<LeavePolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get()
        {
            // Get the current user's ID
            var userId = _user.UserIdInt();

            var canView = await _user.HasPermissionAsync(userId, _permissions.LeaveManagement.ManageLeavePolicies, new CancellationToken());

            if (!canView)
            {
                return Forbid();
            }

            var leavePolicies = await _service.GetAllLeavePolicyAsync();
            return Ok(leavePolicies);
        }

        /// <summary>
        /// Gets a specific leave policy by ID.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeavePolicies</c>
        /// </remarks>
        /// <param name="id">Leave Policy ID.</param>
        /// <returns>HTTP 200 with LeavePolicyDto if found, otherwise HTTP 404.</returns>
        /// <response code="200">Returns the leave policy with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave policy with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LeavePolicyDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(long id)
        {
            // Get the current user's ID
            var userId = _user.UserIdInt();

            var canView = await _user.HasPermissionAsync(userId, _permissions.LeaveManagement.ManageLeavePolicies, new CancellationToken());
            if (!canView)
            {
                return Forbid();
            }

            var leavePolicy = await _service.GetLeavePolicyByIdAsync(id);
            if (leavePolicy == null)
                return NotFound(new { message = $"Leave policy with ID {id} not found" });
            return Ok(leavePolicy);
        }

        /// <summary>
        /// Gets leave policies filtered by company, branch, employee type, and/or leave type ID.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeavePolicies</c>
        /// </remarks>
        /// <param name="companyId">Company ID</param>
        /// <param name="branchId">Branch ID</param>
        /// <param name="employeeTypeId">Employee Type ID</param>
        /// <param name="leaveTypeId">Leave Type ID</param>
        /// <param name="gradeId">Employee Grade ID</param>
        /// <returns>HTTP 200 with filtered leave policies, otherwise HTTP 404.
        /// Returns 400 if no filtering parameters are provided.</returns>
        /// <response code="200">Returns the matching leave policies</response>
        /// <response code="400">If no filtering parameters are provided</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If no matching leave policies are found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("filter")]
        [ProducesResponseType(typeof(IEnumerable<LeavePolicyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByEmpAndLeaveId([FromQuery] Guid? companyId,
                                                          [FromQuery] int? branchId,
                                                          [FromQuery] int? employeeTypeId,
                                                          [FromQuery] int? leaveTypeId,
                                                          [FromQuery] long? gradeId)
        {
            // Get the current user's ID
            var userId = _user.UserIdInt();

            var canView = await _user.HasPermissionAsync(userId, _permissions.LeaveManagement.ManageLeavePolicies, new CancellationToken());
            if (!canView)
            {
                return Forbid();
            }

            if (!companyId.HasValue && !branchId.HasValue && !employeeTypeId.HasValue && !leaveTypeId.HasValue && !gradeId.HasValue)
                return BadRequest(new { message = "At least one filter parameter (companyId, branchId, employeeTypeId, leaveTypeId, or gradeId) must be provided." });

            var leavePolicies = await _service.GetLeavePolicyAsync(companyId, branchId, employeeTypeId, leaveTypeId, gradeId);

            if (leavePolicies == null || !leavePolicies.Any())
                return NotFound(new { message = "No matching leave policies found" });

            return Ok(leavePolicies);
        }

        /// <summary>
        /// Creates a new leave policy.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeavePolicies</c>
        /// </remarks>
        /// <param name="leavePolicyDto">Leave policy data.</param>
        /// <returns>HTTP 201 with created LeavePolicyDto, or HTTP 400/500 on error.</returns>
        /// <response code="201">Returns the newly created leave policy</response>
        /// <response code="400">If the leave policy data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(LeavePolicyDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] LeavePolicyDto leavePolicyDto)
        {
            // Get the current user's ID
            var userId = _user.UserIdInt();

            var canCreate = await _user.HasPermissionAsync(userId, _permissions.LeaveManagement.ManageLeavePolicies, new CancellationToken());
            if (!canCreate)
            {
                return Forbid();
            }

            if (leavePolicyDto == null)
                return BadRequest(new { message = "Leave policy data cannot be null" });

            leavePolicyDto.CreatedBy = _user.UserIdInt();

            var createdDto = await _service.CreateLeavePolicyAsync(leavePolicyDto);
            if (createdDto == null)
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "A problem happened while handling your request." });

            return CreatedAtAction(nameof(GetById), new { id = createdDto.LeavePolicyId }, createdDto);
        }

        /// <summary>
        /// Updates an existing leave policy.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeavePolicies</c>
        /// </remarks>
        /// <param name="id">The leave policy ID.</param>
        /// <param name="leavePolicyDto">Updated leave policy data.</param>
        /// <returns>HTTP 200 on success, HTTP 400/404 on error.</returns>
        /// <response code="200">Returns the updated leave policy</response>
        /// <response code="400">If the leave policy data is null or invalid, or if IDs don't match</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave policy with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(LeavePolicyDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(long id, [FromBody] LeavePolicyDto leavePolicyDto)
        {
            // Get the current user's ID
            var userId = _user.UserIdInt();

            var canUpdate = await _user.HasPermissionAsync(userId, _permissions.LeaveManagement.ManageLeavePolicies, new CancellationToken());
            if (!canUpdate)
            {
                return Forbid();
            }

            if (leavePolicyDto == null)
                return BadRequest(new { message = "Leave policy data cannot be null" });
                
            if (id != leavePolicyDto.LeavePolicyId)
                return BadRequest(new { message = "ID in route must match ID in request body" });

            var leavePolicy = await _service.GetLeavePolicyByIdAsync(leavePolicyDto.LeavePolicyId);
            if (leavePolicy == null)
                return NotFound(new { message = $"Leave policy with ID {id} not found" });

            leavePolicyDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateLeavePolicyAsync(leavePolicyDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a leave policy by ID.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeavePolicies</c>
        /// </remarks>
        /// <param name="id">Leave policy ID.</param>
        /// <returns>HTTP 204 on success, HTTP 404 if not found.</returns>
        /// <response code="204">If leave policy was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave policy with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(long id)
        {
            // Get the current user's ID
            var userId = _user.UserIdInt();

            var canDelete = await _user.HasPermissionAsync(userId, _permissions.LeaveManagement.ManageLeavePolicies, new CancellationToken());
            if (!canDelete)
            {
                return Forbid();
            }

            var leavePolicy = await _service.GetLeavePolicyByIdAsync(id);
            if (leavePolicy == null)
                return NotFound(new { message = $"Leave policy with ID {id} not found" });

            await _service.DeleteLeavePolicyAsync(id, userId);

            return NoContent();
        }
    }
}