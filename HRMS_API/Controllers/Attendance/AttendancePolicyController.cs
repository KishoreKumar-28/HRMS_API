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
    /// Controller for managing <b>Attendance Policies</b> at the company and branch level.
    /// 
    /// <para>
    /// <b>Authorization:</b>  
    /// - Users with <c>attendance.masters.view</c> can view policies.  
    /// - Users with <c>attendance.masters.manage</c> can create, update, delete, activate/deactivate policies.  
    /// </para>
    /// 
    /// <para>
    /// <b>Rate Limiting:</b>  
    /// - General requests use token bucket.  
    /// - Read operations (GET) use sliding window.  
    /// - Write operations (POST/PUT/DELETE) use concurrency limiter.  
    /// </para>
    /// </summary>
    [ApiController]
    [Route("api/attendance/policies")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AttendancePolicyController : ControllerBase
    {
        private readonly IAttendancePolicyService _service;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttendancePolicyController"/> class.
        /// </summary>
        /// <param name="service">Service used to manage attendance policies.</param>
        /// <param name="me">Accessor for current user context.</param>
        /// <param name="permissions">Permission settings injected from configuration.</param>
        public AttendancePolicyController(
            IAttendancePolicyService service,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _service = service;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Retrieves a specific <b>Attendance Policy</b> by ID, or lists all policies for the current user's company and branch.
        /// </summary>
        /// <param name="id">Optional ID of the policy. If null, lists all company/branch policies.</param>
        /// <param name="isActive">Optional filter to include only active/inactive policies.</param>
        /// <param name="q">Optional query string to filter by policy name.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// A single <see cref="AttendancePolicyDto"/> if <paramref name="id"/> is provided,  
        /// or a list of <see cref="AttendancePolicyDto"/> otherwise.
        /// </returns>
        /// <response code="200">Returns the requested policy or list of policies.</response>
        /// <response code="403">If the user does not have <c>attendance.masters.view</c> permission.</response>
        /// <response code="404">If a requested policy by ID is not found.</response>
        [HttpGet]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> GetOrList(
            int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ViewPolicies, ct))
                throw new SecurityException("You do not have permission to view attendance policies.");

            AppLogger.Info($"[Controller] AttendancePolicy GetOrList | Id={id}, Active={isActive}, Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _service.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Controller] AttendancePolicy {id} not found.");
                    return NotFound();
                }
                return Ok(dto);
            }

            var list = await _service.ListAsync(_me.CompanyId(), (short)_me.BranchId(), isActive, q, ct);
            return Ok(list);
        }

        /// <summary>
        /// Creates a new <b>Attendance Policy</b> for the current user's company and branch.
        /// Requires <c>attendance.masters.manage</c> permission.
        /// </summary>
        /// <param name="dto">DTO containing new policy details.</param>
        /// <param name="reason">Reason for creation (used in audit log).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// The created <see cref="AttendancePolicyDto"/> wrapped in <see cref="CreatedAtActionResult"/>.
        /// </returns>
        /// <response code="201">Policy created successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">If the user does not have manage permission.</response>
        [HttpPost]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<ActionResult<AttendancePolicyDto>> Create(
            [FromBody] AttendancePolicyCreateDto dto,
            [FromQuery] string reason,
            CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ManagePolicies, ct))
                throw new SecurityException("You do not have permission to create attendance policies.");

            var created = await _service.CreateAsync(dto, userId, _me.CompanyId(), (short)_me.BranchId(), reason, ct);
            return CreatedAtAction(nameof(GetOrList), new { id = created.PolicyId }, created);
        }

        /// <summary>
        /// Updates an existing <b>Attendance Policy</b> by ID.
        /// Requires <c>attendance.masters.manage</c> permission.
        /// </summary>
        /// <param name="id">Policy ID (must be > 0).</param>
        /// <param name="dto">DTO containing updated policy details.</param>
        /// <param name="reason">Reason for update (audit logging).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated <see cref="AttendancePolicyDto"/>.</returns>
        /// <response code="200">Policy updated successfully.</response>
        /// <response code="400">Invalid ID or request data.</response>
        /// <response code="403">If the user does not have manage permission.</response>
        [HttpPut("{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<ActionResult<AttendancePolicyDto>> Update(
            int id, [FromBody] AttendancePolicyUpdateDto dto,
            [FromQuery] string reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ManagePolicies, ct))
                throw new SecurityException("You do not have permission to update attendance policies.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");

            var updated = await _service.UpdateAsync(id, dto, userId, reason, ct);
            return Ok(updated);
        }

        /// <summary>
        /// Activates or deactivates an <b>Attendance Policy</b>.
        /// Requires <c>attendance.masters.manage</c> permission.
        /// </summary>
        /// <param name="id">Policy ID (must be > 0).</param>
        /// <param name="active">True = activate, False = deactivate.</param>
        /// <param name="reason">Reason for activation/deactivation (from X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">Policy successfully activated/deactivated.</response>
        /// <response code="400">Invalid ID.</response>
        /// <response code="403">If the user does not have manage permission.</response>
        [HttpPost("{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> Activate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ManagePolicies, ct))
                throw new SecurityException("You do not have permission to activate/deactivate attendance policies.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = string.IsNullOrWhiteSpace(reason) ? "activation" : reason.Trim();

            AppLogger.Info($"[Controller] Activating AttendancePolicy {id}, Active={active}, User={userId}");

            await _service.ActivateAsync(id, active, userId, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes (soft-deactivates) an <b>Attendance Policy</b>.
        /// Requires <c>attendance.masters.manage</c> permission.
        /// </summary>
        /// <param name="id">Policy ID (must be > 0).</param>
        /// <param name="reason">Reason for deletion (audit logging).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">Policy successfully deleted.</response>
        /// <response code="400">Invalid ID.</response>
        /// <response code="403">If the user does not have manage permission.</response>
        [HttpDelete("{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> Delete(
            int id, [FromQuery] string reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ManagePolicies, ct))
                throw new SecurityException("You do not have permission to delete attendance policies.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");

            await _service.DeleteAsync(id, userId, reason, ct);
            return NoContent();
        }
    }
}
