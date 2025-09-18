using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller for managing attendance policies at the company and branch level.
    /// Provides endpoints for retrieving, creating, updating, activating, and deleting attendance policies.
    /// </summary>
    [ApiController]
    [Route("api/attendance/policies")]
    [Authorize(Roles = "Super Admin,HR Manager")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AttendancePolicyController : ControllerBase
    {
        private readonly IAttendancePolicyService _service;
        private readonly CurrentUserAccessor _me;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttendancePolicyController"/> class.
        /// </summary>
        /// <param name="service">The service used to manage attendance policies.</param>
        /// <param name="me">Accessor for the current logged-in user context.</param>
        public AttendancePolicyController(IAttendancePolicyService service, CurrentUserAccessor me)
        {
            _service = service;
            _me = me;
        }

        /// <summary>
        /// Retrieves a specific attendance policy by ID, or lists all policies for the current user's company and branch.
        /// </summary>
        /// <param name="id">The ID of the attendance policy to retrieve. If null, lists all policies for the company and branch.</param>
        /// <param name="isActive">Optional filter to include only active or inactive policies. If null, all policies are included.</param>
        /// <param name="q">An optional query string to filter policies by name. If null or empty, no filtering is applied.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing either a single <see cref="AttendancePolicyDto"/> if <paramref name="id"/> is provided,
        /// or a list of <see cref="AttendancePolicyDto"/> objects if no <paramref name="id"/> is specified.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> GetOrList(
            int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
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
        /// Creates a new attendance policy for the current user's company and branch.
        /// </summary>
        /// <param name="dto">The data transfer object containing details of the new policy.</param>
        /// <param name="reason">The reason for creating the policy (used for audit logging).</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="ActionResult"/> containing the created <see cref="AttendancePolicyDto"/>.
        /// Returns <see cref="CreatedAtActionResult"/> with the created policy details.
        /// </returns>
        [HttpPost]
        public async Task<ActionResult<AttendancePolicyDto>> Create(
            [FromBody] AttendancePolicyCreateDto dto,
            [FromQuery] string reason,
            CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, _me.UserIdInt(), _me.CompanyId(), (short)_me.BranchId(), reason, ct);
            return CreatedAtAction(nameof(GetOrList), new { id = created.PolicyId }, created);
        }

        /// <summary>
        /// Updates an existing attendance policy by ID.
        /// </summary>
        /// <param name="id">The ID of the policy to update. Must be greater than zero.</param>
        /// <param name="dto">The data transfer object containing updated policy details.</param>
        /// <param name="reason">The reason for updating the policy (used for audit logging).</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="ActionResult"/> containing the updated <see cref="AttendancePolicyDto"/>.
        /// </returns>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<AttendancePolicyDto>> Update(
            int id, [FromBody] AttendancePolicyUpdateDto dto,
            [FromQuery] string reason, CancellationToken ct)
        {
            var updated = await _service.UpdateAsync(id, dto, _me.UserIdInt(), reason, ct);
            return Ok(updated);
        }

        /// <summary>
        /// Activates or deactivates an attendance policy.
        /// </summary>
        /// <param name="id">The ID of the policy to activate or deactivate. Must be greater than zero.</param>
        /// <param name="active">Boolean indicating whether to activate (true) or deactivate (false).</param>
        /// <param name="reason">The reason for the activation or deactivation, provided in the X-Reason header.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
        [HttpPost("{id:int}/activate")]
        public async Task<IActionResult> Activate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var uid = _me.UserIdInt();
            var r = string.IsNullOrWhiteSpace(reason) ? "activation" : reason.Trim();

            AppLogger.Info($"[Controller] Activating AttendancePolicy {id}, Active={active}, User={uid}");

            await _service.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Soft deletes (deactivates) an attendance policy.
        /// </summary>
        /// <param name="id">The ID of the policy to delete. Must be greater than zero.</param>
        /// <param name="reason">The reason for deleting the policy (used for audit logging).</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the delete operation.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id, [FromQuery] string reason, CancellationToken ct)
        {
            await _service.DeleteAsync(id, _me.UserIdInt(), reason, ct);
            return NoContent();
        }
    }
}
