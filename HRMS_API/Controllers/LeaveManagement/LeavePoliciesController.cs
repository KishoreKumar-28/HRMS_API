using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave Policies.
    /// Provides endpoints to create, read, update, and delete leave policies.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LeavePoliciesController : ControllerBase
    {
        private readonly ILeavePolicyService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the LeavePoliciesController class.
        /// </summary>
        /// <param name="service">Service for leave policy business logic.</param>
        public LeavePoliciesController(ILeavePolicyService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets all Leave Policies.
        /// </summary>
        /// <returns>HTTP 200 with LeavePolicyDto.</returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var leavePolicies = await _service.GetAllLeavePolicyAsync();
            return Ok(leavePolicies);
        }

        /// <summary>
        /// Gets a specific leave policy by ID.
        /// </summary>
        /// <param name="id">Leave Policy ID.</param>
        /// <returns>HTTP 200 with LeavePolicyDto if found, otherwise HTTP 404.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var leavePolicy = await _service.GetLeavePolicyByIdAsync(id);
            if (leavePolicy == null)
                return NotFound();
            return Ok(leavePolicy);
        }

        /// <summary>
        /// Gets a specific leave policy by employee type and/or leave type ID.
        /// </summary>
        /// <param name="employeeTypeId">Employee Type ID</param>
        /// <param name="leaveTypeId">Leave Type ID</param>
        /// <returns>HTTP 200 with LeavePolicyDto if found, otherwise HTTP 404.
        /// Returns 400 if neither parameter is provided.</returns>
        [HttpGet("filter")]
        public async Task<IActionResult> GetByEmpAndLeaveId([FromQuery] int? employeeTypeId,
            [FromQuery] int? leaveTypeId)
        {
            if (!employeeTypeId.HasValue && !leaveTypeId.HasValue)
                return BadRequest("At least employeeTypeId or leaveTypeId must be provided.");

            var leavePolicy = await _service.GetLeavePolicyAsync(employeeTypeId, leaveTypeId);

            if (leavePolicy == null)
                return NotFound();

            return Ok(leavePolicy);
        }

        /// <summary>
        /// Creates a new leave policy.
        /// </summary>
        /// <param name="leavePolicyDto">Leave policy data.</param>
        /// <returns>HTTP 201 with created LeavePolicyDto, or HTTP 400/500 on error.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LeavePolicyDto leavePolicyDto)
        {
            if (leavePolicyDto == null)
                return BadRequest();

            leavePolicyDto.CreatedBy = _user.UserIdInt();

            var createdDto = await _service.CreateLeavePolicyAsync(leavePolicyDto);
            if (createdDto == null)
                return StatusCode(500, "A problem happened while handling your request.");

            return CreatedAtAction(nameof(GetById), new { id = createdDto.LeavePolicyId }, createdDto);
        }

        /// <summary>
        /// Updates an existing leave policy.
        /// </summary>
        /// <param name="leavePolicyDto">Updated leave policy data.</param>
        /// <returns>HTTP 204 on success, HTTP 400/404 on error.</returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] LeavePolicyDto leavePolicyDto)
        {
            if (leavePolicyDto == null)
                return BadRequest();

            var leavePolicy = await _service.GetLeavePolicyByIdAsync((int)leavePolicyDto.LeavePolicyId);
            if (leavePolicy == null)
                return NotFound();

            leavePolicyDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateLeavePolicyAsync(leavePolicyDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a leave policy by ID.
        /// </summary>
        /// <param name="id">Leave policy ID.</param>
        /// <returns>HTTP 204 on success, HTTP 404 if not found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var leavePolicy = await _service.GetLeavePolicyByIdAsync(id);
            if (leavePolicy == null)
                return NotFound();
            
            var userId = _user.UserIdInt();

            await _service.DeleteLeavePolicyAsync(id, userId);

            return NoContent();
        }
    }
}