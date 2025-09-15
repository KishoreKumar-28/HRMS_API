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
    public class LeavePolicyController : ControllerBase
    {
        private readonly ILeavePolicyService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the LeavePolicyController class.
        /// </summary>
        /// <param name="service">Service for leave policy business logic.</param>
        public LeavePolicyController(ILeavePolicyService service, CurrentUserAccessor user)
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
            var leavePolicy = await _service.GetLeavePolicyAsync(id);
            if (leavePolicy == null)
                return NotFound();
            return Ok(leavePolicy);
        }

        /// <summary>
        /// Gets a specific leave policy by employee type ID.
        /// </summary>
        /// <param name="id">Emmployee type ID.</param>
        /// <returns>HTTP 200 with LeavePolicyDto if found, otherwise HTTP 404.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByEmpId(int id)
        {
            var leavePolicy = await _service.GetLeavePolicyAsync(id);
            if (leavePolicy == null)
                return NotFound();
            return Ok(leavePolicy);
        }


        /// <summary>
        /// Gets a leave policy by leave type ID.
        /// </summary>
        /// <param name="leavetypeid">Leave type ID.</param>
        /// <returns>HTTP 200 with LeavePolicyDto if found, otherwise HTTP 404.</returns>
        [HttpGet("{leavetypeid}")]
        public async Task<IActionResult> GetByLeaveTypeId(int leavetypeid)
        {
            var leavePolicy = await _service.GetLeavePolicyByLeaveTypeIdAsync(leavetypeid);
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

            var leavePolicy = await _service.GetLeavePolicyAsync((int)leavePolicyDto.LeavePolicyId);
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
            var leavePolicy = await _service.GetLeavePolicyAsync(id);
            if (leavePolicy == null)
                return NotFound();

            await _service.DeleteLeavePolicyAsync(id);

            return NoContent();
        }
    }
}