using System.Security;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller for managing <b>employee-level attendance policies</b>.  
    /// Provides endpoints for retrieving, assigning, updating, activating, and deleting
    /// policies mapped to individual employees.  
    ///
    /// <para>
    /// <b>Permissions:</b>  
    /// - <c>attendance.employee-policy.view</c> → View assigned policies.  
    /// - <c>attendance.employee-policy.manage</c> → Create, update, activate, or delete mappings.  
    /// </para>
    /// </summary>
    [ApiController]
    [Route("api/attendance/employee-policies")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class EmployeeAttendancePolicyController : ControllerBase
    {
        private readonly IEmployeeAttendancePolicyService _service;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeAttendancePolicyController"/> class.
        /// </summary>
        /// <param name="service">Service for managing employee attendance policies.</param>
        /// <param name="me">Accessor for the current logged-in user context.</param>
        /// <param name="permissions">Permission configuration settings injected from appsettings.json.</param>
        public EmployeeAttendancePolicyController(
            IEmployeeAttendancePolicyService service,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _service = service;
            _me = me;
            _permissions = permissions.Value;
        }


        /// <summary>
        /// Retrieves a paginated list of employee attendance policies.
        /// </summary>
        /// <param name="userId">Optional user ID to filter policies by a specific employee.</param>
        /// <param name="isActive">Optional flag to filter policies by their active status.</param>
        /// <param name="search">Optional search term to filter policies by name or description.</param>
        /// <param name="pageNumber">The page number for pagination (default is 1).</param>
        /// <param name="pageSize">The number of items per page for pagination (default is 20).</param>
        /// <param name="ct">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A paginated list of employee attendance policies.</returns>
        /// <response code="200">Returns the list of employee attendance policies.</response>
        /// <response code="403">If the user does not have <c>attendance.employee-policy.view</c> permission.</response>
        [HttpGet("list")]
        public async Task<IActionResult> List(
            [FromQuery] int? userId,
            [FromQuery] bool? isActive,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.EmployeePolicyView, ct))
                throw new SecurityException("You do not have permission to view employee attendance policies.");

            var result = await _service.ListAsync(userId, _me.CompanyId(), (short)_me.BranchId(), isActive, search, pageNumber, pageSize, ct);
            return Ok(result);
        }


        /// <summary>
        /// Creates new employee attendance policy mappings.
        /// </summary>
        /// <param name="dto">The DTO containing details of the policies to be created.</param>
        /// <param name="reason">The reason for creating the policies (used for audit logging).</param>
        /// <param name="ct">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A list of created employee attendance policy mappings.</returns>
        /// <response code="201">Policies created successfully.</response>
        /// <response code="403">If the user does not have <c>attendance.employee-policy.manage</c> permission.</response>
        [HttpPost]
        public async Task<ActionResult<IReadOnlyList<EmployeeAttendancePolicyDto>>> Create(
            [FromBody] EmployeeAttendancePolicyCreateDto dto,
            [FromQuery] string reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.EmployeePolicyManage, ct))
                throw new SecurityException("You do not have permission to assign employee attendance policies.");

            var created = await _service.CreateAsync(dto, uid, reason, _me.CompanyId(), (short)_me.BranchId(), ct);
            return Created(nameof(Create), created);
        }


        /// <summary>
        /// Updates an existing employee attendance policy mapping.
        /// </summary>
        /// <param name="id">The mapping ID to update.</param>
        /// <param name="dto">DTO with updated mapping details.</param>
        /// <param name="reason">The reason for the update (used in audit logging).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated mapping.</returns>
        /// <response code="200">Mapping updated successfully.</response>
        /// <response code="400">If the request body or ID is invalid.</response>
        /// <response code="403">If the user does not have <c>attendance.employee-policy.manage</c> permission.</response>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeAttendancePolicyDto>> Update(
            int id, [FromBody] EmployeeAttendancePolicyUpdateDto dto,
            [FromQuery] string reason, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.EmployeePolicyManage, ct))
                throw new SecurityException("You do not have permission to update employee attendance policies.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");

            var updated = await _service.UpdateAsync(id, dto, uid, reason, ct);
            return Ok(updated);
        }

        /// <summary>
        /// Activates or deactivates a specific employee-policy mapping.
        /// </summary>
        /// <param name="id">The mapping ID.</param>
        /// <param name="active">Whether to activate (<c>true</c>) or deactivate (<c>false</c>).</param>
        /// <param name="reason">Reason for the change, provided in the <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content if successful.</returns>
        /// <response code="204">Mapping activation status updated successfully.</response>
        /// <response code="400">If the ID is invalid.</response>
        /// <response code="403">If the user does not have <c>attendance.employee-policy.manage</c> permission.</response>
        [HttpPost("{id:int}/activate")]
        public async Task<IActionResult> Activate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.EmployeePolicyManage, ct))
                throw new SecurityException("You do not have permission to activate/deactivate employee attendance policies.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = string.IsNullOrWhiteSpace(reason) ? "activation" : reason.Trim();

            AppLogger.Info($"[Controller] Activating EmployeePolicy {id}, Active={active}, User={uid}");

            await _service.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes (soft-deactivates) an employee attendance policy mapping.
        /// </summary>
        /// <param name="id">The mapping ID to delete.</param>
        /// <param name="reason">The reason for deletion (audit logging).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content if successful.</returns>
        /// <response code="204">Mapping deleted successfully.</response>
        /// <response code="400">If the ID is invalid.</response>
        /// <response code="403">If the user does not have <c>attendance.employee-policy.manage</c> permission.</response>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id, [FromQuery] string reason, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.EmployeePolicyManage, ct))
                throw new SecurityException("You do not have permission to delete employee attendance policies.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");

            await _service.DeleteAsync(id, uid, reason, ct);
            return NoContent();
        }
    }
}
