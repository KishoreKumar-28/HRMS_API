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
    /// Controller for managing employee-level attendance policies.
    /// Provides endpoints for retrieving, assigning, updating, activating, and deactivating attendance policies for employees.
    /// </summary>
    [ApiController]
    [Route("api/attendance/employee-policies")]
    [Authorize(Roles = "HR Manager,Super Admin")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class EmployeeAttendancePolicyController : ControllerBase
    {
        private readonly IEmployeeAttendancePolicyService _service;
        private readonly CurrentUserAccessor _me;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeAttendancePolicyController"/> class.
        /// </summary>
        /// <param name="service">Service for managing employee attendance policies.</param>
        /// <param name="me">Accessor for the current logged-in user context.</param>
        public EmployeeAttendancePolicyController(
            IEmployeeAttendancePolicyService service,
            CurrentUserAccessor me)
        {
            _service = service;
            _me = me;
        }

        /// <summary>
        /// Retrieves a specific employee attendance policy by mapping ID, 
        /// or lists all attendance policies assigned to a user.
        /// </summary>
        /// <param name="userId">The employee's UserId to retrieve assigned policies for.</param>
        /// <param name="id">The mapping ID of the employee policy. If provided, returns the specific mapping instead of the full list.</param>
        /// <param name="isActive">Optional filter to include only active or inactive policies. If null, returns all.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing either a single <see cref="EmployeeAttendancePolicyDto"/> if <paramref name="id"/> is provided,
        /// or a list of <see cref="EmployeeAttendancePolicyDto"/> objects if only <paramref name="userId"/> is provided.
        /// </returns>
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetOrList(
            int userId, int? id, [FromQuery] bool? isActive, CancellationToken ct)
        {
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
        /// <param name="dto">The data transfer object containing the details of the new employee-policy mapping.</param>
        /// <param name="reason">The reason for assigning the policy (for audit logging).</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="ActionResult"/> containing the created <see cref="EmployeeAttendancePolicyDto"/>.
        /// Returns <see cref="CreatedAtActionResult"/> with the created mapping.
        /// </returns>
        [HttpPost]
        public async Task<ActionResult<EmployeeAttendancePolicyDto>> Create(
            [FromBody] EmployeeAttendancePolicyCreateDto dto,
            [FromQuery] string reason,
            CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, _me.UserIdInt(), reason, ct);
            return CreatedAtAction(nameof(GetOrList), new { userId = dto.UserId, id = created.MappingId }, created);
        }

        /// <summary>
        /// Updates an existing employee-policy mapping.
        /// </summary>
        /// <param name="id">The mapping ID of the employee-policy relation to update. Must be greater than zero.</param>
        /// <param name="dto">The data transfer object containing updated mapping details.</param>
        /// <param name="reason">The reason for the update (used in audit logging).</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="ActionResult"/> containing the updated <see cref="EmployeeAttendancePolicyDto"/>.
        /// </returns>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeAttendancePolicyDto>> Update(
            int id, [FromBody] EmployeeAttendancePolicyUpdateDto dto,
            [FromQuery] string reason, CancellationToken ct)
        {
            var updated = await _service.UpdateAsync(id, dto, _me.UserIdInt(), reason, ct);
            return Ok(updated);
        }

        /// <summary>
        /// Activates or deactivates an employee-policy mapping.
        /// </summary>
        /// <param name="id">The mapping ID of the employee-policy relation to activate or deactivate. Must be greater than zero.</param>
        /// <param name="active">Boolean indicating whether to activate (true) or deactivate (false).</param>
        /// <param name="reason">The reason for the change, passed in the X-Reason header.</param>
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

            AppLogger.Info($"[Controller] Activating EmployeePolicy {id}, Active={active}, User={uid}");

            await _service.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Soft deletes (deactivates) an employee-policy mapping.
        /// </summary>
        /// <param name="id">The mapping ID of the employee-policy relation to delete. Must be greater than zero.</param>
        /// <param name="reason">The reason for deletion (used for audit logging).</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the deletion operation.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id, [FromQuery] string reason, CancellationToken ct)
        {
            await _service.DeleteAsync(id, _me.UserIdInt(), reason, ct);
            return NoContent();
        }
    }
}
