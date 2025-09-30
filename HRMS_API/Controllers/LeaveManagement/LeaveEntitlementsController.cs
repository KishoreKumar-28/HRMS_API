using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave Entitlements.
    /// Provides endpoints to create, read, update, and delete leave entitlements.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveEntitlementsController : ControllerBase
    {
        private readonly ILeaveEntitlementService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the LeaveEntitlementsController class.
        /// </summary>
        /// <param name="service">Service for leave entitlements business logic.</param>
        /// <param name="user">API User</param>
        public LeaveEntitlementsController(ILeaveEntitlementService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets a specific leave entitlement by ID.
        /// </summary>
        /// <param name="id">Leave entitlement ID.</param>
        /// <returns>HTTP 200 with LeaveEntitlementDto if found, otherwise HTTP 404.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLeaveEntitlementById(int id)
        {
            var leaveEntitlement = await _service.GetLeaveEntitlementByIdAsync(id);
            if (leaveEntitlement == null)
                return NotFound();

            return Ok(leaveEntitlement);
        }


        /// <summary>
        /// Gets a specific leave entitlement by ID or Employee Id or/and EmployeeTypeId or/and LeaveTypeId.
        /// </summary>
        /// <param name="empId">Employee ID.</param>
        /// <param name="empTypeId">Employee type ID.</param>
        /// <param name="leaveTypeId">Leave Type ID.</param>
        /// <param name="year">Year of entitlement.</param>
        /// <returns>HTTP 200 with LeaveEntitlementDto list if found, otherwise HTTP 404.</returns>
        [HttpGet("filter")]
        public async Task<IActionResult> GetLeaveEntitlement([FromQuery] int empId,
                                                            [FromQuery] int? empTypeId,
                                                            [FromQuery] int? leaveTypeId,
                                                            [FromQuery] short? year)
        {
            var leaveEntitlements = await _service.GetLeaveEntitlementAsync(empId, empTypeId, leaveTypeId, year);
            if (leaveEntitlements == null)
                return NotFound();

            return Ok(leaveEntitlements);
        }

        /// <summary>
        /// Creates a new leave entitlement.
        /// </summary>
        /// <param name="leaveEntitlementDto">Leave entitlement data.</param>
        /// <returns>HTTP 201 with created LeaveEntitlementDto, or HTTP 400/500 on error.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LeaveEntitlementDto leaveEntitlementDto)
        {
            if (leaveEntitlementDto == null)
                return BadRequest();

            leaveEntitlementDto.CreatedBy = _user.UserIdInt();

            var createdDto = await _service.CreateLeaveEntitlementAsync(leaveEntitlementDto);
            if (createdDto == null)
                return StatusCode(500, "A problem happened while handling your request.");

            return CreatedAtAction(nameof(GetLeaveEntitlementById), new { id = createdDto.LeaveEntitlementId }, createdDto);
        }

        /// <summary>
        /// Updates an existing leave entitlement.
        /// </summary>
        /// <param name="empId">Employee ID leave entitlement data.</param>
        /// <param name="leaveEntitlementDto">Updated leave entitlement data.</param>
        /// <returns>HTTP 204 on success, HTTP 400/404 on error.</returns>
        [HttpPut("{empId}")]
        public async Task<IActionResult> Update(int empId, [FromBody] LeaveEntitlementDto leaveEntitlementDto)
        {
            if (leaveEntitlementDto == null)
                return BadRequest();

            var leaveEntitlement = await _service.GetLeaveEntitlementAsync(empId);
            if (leaveEntitlement == null)
                return NotFound();

            leaveEntitlementDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateLeaveEntitlementAsync(leaveEntitlementDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a leave entitlement by ID.
        /// </summary>
        /// <param name="id">Leave Entitlement ID.</param>
        /// <returns>HTTP 204 on success, HTTP 404 if not found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            // Should I delete by empId too?
            var leaveEntitlement = await _service.GetLeaveEntitlementByIdAsync(id);
            if (leaveEntitlement == null)
                return NotFound();

            var userId = _user.UserIdInt();

            await _service.DeleteLeaveEntitlementAsync(id, userId);

            return NoContent();
        }
    }
}
