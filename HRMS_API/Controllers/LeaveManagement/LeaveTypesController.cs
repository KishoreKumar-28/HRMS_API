using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Services.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave Types.
    /// Provides endpoints to create, read, update, and delete leave types.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveTypesController : ControllerBase
    {
        private readonly ILeaveTypeService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the LeaveTypesController class.
        /// </summary>
        /// <param name="service">Service for leave type business logic.</param>
        public LeaveTypesController(ILeaveTypeService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets all leave types.
        /// </summary>
        /// <returns>HTTP 200 with IEnumerable&lt;LeaveTypesDto&gt;.</returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var leaveTypes = await _service.GetAllLeaveTypesAsync();
            return Ok(leaveTypes);
        }

        /// <summary>
        /// Gets a specific leave type by ID.
        /// </summary>
        /// <param name="id">Leave type ID.</param>
        /// <returns>HTTP 200 with LeaveTypesDto if found, otherwise HTTP 404.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var leaveType = await _service.GetLeaveTypeAsync(id);
            if (leaveType == null)
                return NotFound();
            return Ok(leaveType);
        }

        /// <summary>
        /// Creates a new leave type.
        /// </summary>
        /// <param name="leaveTypeDto">Leave type data.</param>
        /// <returns>HTTP 201 with created LeaveTypesDto, or HTTP 400/500 on error.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LeaveTypeDto leaveTypeDto)
        {
            if (leaveTypeDto == null)
                return BadRequest();

            if (int.TryParse(_user.UserId, out int userId))
            {
                leaveTypeDto.CreatedBy = userId;
            }

            var createdDto = await _service.CreateLeaveTypeAsync(leaveTypeDto);
            if (createdDto == null)
                return StatusCode(500, "A problem happened while handling your request.");

            return CreatedAtAction(nameof(GetById), new { id = createdDto.LeaveTypeId }, createdDto);
        }

        /// <summary>
        /// Updates an existing leave type.
        /// </summary>
        /// <param name="id">Leave type ID.</param>
        /// <param name="leaveTypeDto">Updated leave type data.</param>
        /// <returns>HTTP 204 on success, HTTP 400/404 on error.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LeaveTypeDto leaveTypeDto)
        {
            if (leaveTypeDto == null || leaveTypeDto.LeaveTypeId != id)
                return BadRequest();

            var leaveType = await _service.GetLeaveTypeAsync(id);
            if (leaveType == null)
                return NotFound();

            if (int.TryParse(_user.UserId, out int userId))
            {
                leaveTypeDto.EditedBy = userId;
            }

            var result = await _service.UpdateLeaveTypeAsync(leaveTypeDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a leave type by ID.
        /// </summary>
        /// <param name="id">Leave type ID.</param>
        /// <returns>HTTP 204 on success, HTTP 404 if not found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var leaveType = await _service.GetLeaveTypeAsync(id);
            if (leaveType == null)
                return NotFound();

            await _service.DeleteLeaveTypeAsync(id);

            return NoContent();
        }
    }
}
