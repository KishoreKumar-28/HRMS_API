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
        /// Retrieves a specific employee attendance policy mapping by ID,  
        /// or lists all policies assigned to a given user.
        /// </summary>
        /// <param name="userId">The employee's <c>UserId</c> to retrieve assigned policies for.</param>
        /// <param name="id">Optional mapping ID of the employee-policy. If provided, retrieves only that mapping.</param>
        /// <param name="isActive">Optional filter for active/inactive mappings.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing either a single
        /// <see cref="EmployeeAttendancePolicyDto"/> (if <paramref name="id"/> is provided),
        /// or a list of mappings for the specified <paramref name="userId"/>.
        /// </returns>
        /// <response code="200">Policies retrieved successfully.</response>
        /// <response code="403">If the user does not have <c>attendance.employee-policy.view</c> permission.</response>
        /// <response code="404">If a specific mapping was requested but not found.</response>
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetOrList(
            int userId, int? id, [FromQuery] bool? isActive, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.EmployeePolicyView, ct))
                throw new SecurityException("You do not have permission to view employee attendance policies.");

            AppLogger.Info($"[Controller] EmployeePolicy GetOrList | User={userId}, Id={id}, Active={isActive}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _service.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Controller] EmployeePolicy {id} not found.");
                    return NotFound();
                }
                return Ok(dto);
            }

            var list = await _service.ListAsync(userId, isActive, ct);
            return Ok(list);
        }

        /// <summary>
        /// Assigns a new attendance policy to a user.
        /// </summary>
        /// <param name="dto">The DTO containing mapping details (user and policy).</param>
        /// <param name="reason">The reason for assignment (used in audit logging).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created mapping.</returns>
        /// <response code="201">Mapping created successfully.</response>
        /// <response code="400">If the request body is invalid.</response>
        /// <response code="403">If the user does not have <c>attendance.employee-policy.manage</c> permission.</response>
        [HttpPost]
        public async Task<ActionResult<EmployeeAttendancePolicyDto>> Create(
            [FromBody] EmployeeAttendancePolicyCreateDto dto,
            [FromQuery] string reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.EmployeePolicyManage, ct))
                throw new SecurityException("You do not have permission to assign employee attendance policies.");

            var created = await _service.CreateAsync(dto, uid, reason, ct);
            return CreatedAtAction(nameof(GetOrList), new { userId = dto.UserId, id = created.MappingId }, created);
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
