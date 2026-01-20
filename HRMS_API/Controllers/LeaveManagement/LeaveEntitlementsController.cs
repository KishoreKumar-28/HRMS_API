using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave Entitlements.
    /// Provides endpoints to create, read, update, and delete leave entitlements.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 204 for no content, 400 for bad requests, 404 for not found, and 500 for internal errors.
    ///
    /// Requires permission(s):
    /// <list type="bullet">
    /// <item><description><c>LeaveManagement.LeaveEntitlementViewSelf</c> (view own entitlements)</description></item>
    /// <item><description><c>LeaveManagement.LeaveEntitlementViewTeam</c> (view reporting team entitlements)</description></item>
    /// <item><description><c>LeaveManagement.LeaveEntitlementViewCompany</c> (view company entitlements)</description></item>
    /// <item><description><c>LeaveManagement.ManageLeaveEntitlement</c> (create/update/delete entitlements)</description></item>
    /// </list>
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class LeaveEntitlementsController : ControllerBase
    {
        private readonly ILeaveEntitlementService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the LeaveEntitlementsController class.
        /// </summary>
        /// <param name="service">Service for leave entitlements business logic.</param>
        /// <param name="user">Current user accessor for user information.</param>
        /// <param name="permissions">Permissions settings for authorization.</param>
        public LeaveEntitlementsController(ILeaveEntitlementService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Gets a specific leave entitlement by ID.
        /// </summary>
        /// <param name="id">Leave entitlement ID.</param>
        /// <returns>HTTP 200 with LeaveEntitlementDto if found, otherwise HTTP 404.</returns>
        /// <response code="200">Returns the leave entitlement with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave entitlement with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LeaveEntitlementDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetLeaveEntitlementById(int id)
        {
            var userId = _user.UserIdInt();
            var leaveEntitlement = await _service.GetLeaveEntitlementByIdAsync(id);
            if (leaveEntitlement == null)
                return NotFound(new { message = $"Leave entitlement with ID {id} not found" });

            var canManage = await _user.HasPermissionAsync(
                userId,
                PermissionConstants.LeaveManagement.ManageLeaveEntitlement,
                new CancellationToken());

            if (canManage)
                return Ok(leaveEntitlement);

            if (leaveEntitlement.EmpId == userId)
            {
                var canViewSelf = await _user.HasPermissionAsync(
                    userId,
                    PermissionConstants.LeaveManagement.LeaveEntitlementViewSelf,
                    new CancellationToken());

                if (!canViewSelf)
                    return Forbid();

                return Ok(leaveEntitlement);
            }

            var canViewCompany = await _user.HasPermissionAsync(
                userId,
                PermissionConstants.LeaveManagement.LeaveEntitlementViewCompany,
                new CancellationToken());

            if (canViewCompany)
                return Ok(leaveEntitlement);

            var canViewTeam = await _user.HasPermissionAsync(
                userId,
                PermissionConstants.LeaveManagement.LeaveEntitlementViewTeam,
                new CancellationToken());

            if (!canViewTeam)
                return Forbid();

            var teamUserIds = await _user.GetReportingTeamUserIdsAsync(userId, new CancellationToken());
            if (!teamUserIds.Contains(leaveEntitlement.EmpId))
                return Forbid();

            return Ok(leaveEntitlement);
        }

        /// <summary>
        /// Gets leave entitlements filtered by Employee ID, Employee Type ID, Leave Type ID and/or Year.
        /// </summary>
        /// <param name="empId">Employee ID.</param>
        /// <param name="empTypeId">Employee type ID.</param>
        /// <param name="leaveTypeId">Leave Type ID.</param>
        /// <param name="year">Year of entitlement.</param>
        /// <returns>HTTP 200 with LeaveEntitlementDto list if found, otherwise HTTP 404.</returns>
        /// <response code="200">Returns the matching leave entitlements</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If no matching leave entitlements are found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("filter")]
        [ProducesResponseType(typeof(IEnumerable<LeaveEntitlementDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetLeaveEntitlement([FromQuery] int empId,
                                                            [FromQuery] int? empTypeId,
                                                            [FromQuery] int? leaveTypeId,
                                                            [FromQuery] short? year)
        {
            var userId = _user.UserIdInt();

            var canManage = await _user.HasPermissionAsync(
                userId,
                PermissionConstants.LeaveManagement.ManageLeaveEntitlement,
                new CancellationToken());

            if (!canManage)
            {
                if (empId == userId)
                {
                    var canViewSelf = await _user.HasPermissionAsync(
                        userId,
                        PermissionConstants.LeaveManagement.LeaveEntitlementViewSelf,
                        new CancellationToken());

                    if (!canViewSelf)
                        return Forbid();
                }
                else
                {
                    var canViewCompany = await _user.HasPermissionAsync(
                        userId,
                        PermissionConstants.LeaveManagement.LeaveEntitlementViewCompany,
                        new CancellationToken());

                    if (!canViewCompany)
                    {
                        var canViewTeam = await _user.HasPermissionAsync(
                            userId,
                            PermissionConstants.LeaveManagement.LeaveEntitlementViewTeam,
                            new CancellationToken());

                        if (!canViewTeam)
                            return Forbid();

                        var teamUserIds = await _user.GetReportingTeamUserIdsAsync(userId, new CancellationToken());
                        if (!teamUserIds.Contains(empId))
                            return Forbid();
                    }
                }
            }

            var leaveEntitlements = await _service.GetLeaveEntitlementAsync(empId, empTypeId, leaveTypeId, year);
            if (leaveEntitlements == null)
                return NotFound(new { message = "No matching leave entitlements found" });

            return Ok(leaveEntitlements);
        }

        /// <summary>
        /// Updates an existing leave entitlement.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        /// <param name="empId">Employee ID for the leave entitlement.</param>
        /// <param name="leaveEntitlementDto">Updated leave entitlement data.</param>
        /// <returns>HTTP 200 on success with updated entity, HTTP 400/404 on error.</returns>
        /// <response code="200">Returns the updated leave entitlement</response>
        /// <response code="400">If the leave entitlement data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave entitlement for the specified employee is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut("{empId}")]
        [ProducesResponseType(typeof(LeaveEntitlementDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int empId, [FromBody] LeaveEntitlementDto leaveEntitlementDto)
        {
            // Get the current user's ID
            var userId = _user.UserIdInt();

            var canUpdate = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, new CancellationToken());

            if (!canUpdate)
            {
                return Forbid();
            }

            if (leaveEntitlementDto == null)
                return BadRequest(new { message = "Leave entitlement data cannot be null" });
                
            if (empId != leaveEntitlementDto.EmpId)
                return BadRequest(new { message = "Employee ID in route must match Employee ID in request body" });

            var leaveEntitlement = await _service.GetLeaveEntitlementAsync(empId);
            if (leaveEntitlement == null)
                return NotFound(new { message = $"Leave entitlement for employee with ID {empId} not found" });

            leaveEntitlementDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateLeaveEntitlementAsync(leaveEntitlementDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a leave entitlement by ID.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        /// <param name="id">Leave Entitlement ID.</param>
        /// <returns>HTTP 204 on success, HTTP 404 if not found.</returns>
        /// <response code="204">If leave entitlement was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave entitlement with the specified ID is not found</response>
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

            var canDelete = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, new CancellationToken());

            if (!canDelete)
            {
                return Forbid();
            }

            var leaveEntitlement = await _service.GetLeaveEntitlementByIdAsync(id);
            if (leaveEntitlement == null)
                return NotFound(new { message = $"Leave entitlement with ID {id} not found" });

            await _service.DeleteLeaveEntitlementAsync(id, userId);

            return NoContent();
        }
    }
}
