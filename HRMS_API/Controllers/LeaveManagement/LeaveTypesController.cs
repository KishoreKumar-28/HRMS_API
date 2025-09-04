using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.LeaveManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveTypesController : ControllerBase
    {
        private readonly ILeaveTypeService _service;

        public LeaveTypesController(ILeaveTypeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var leaveTypes = await _service.GetAllLeaveTypesAsync();
            return Ok(leaveTypes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var leaveTypes = await _service.GetLeaveTypesAsync(id);
            if (leaveTypes == null || !leaveTypes.Any())
                return NotFound();
            return Ok(leaveTypes.First());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LeaveTypesDto leaveTypeDto)
        {
            if (leaveTypeDto == null)
                return BadRequest();

            var result = await _service.CreateLeaveTypeAsync(leaveTypeDto);
            if (!result)
                return StatusCode(500, "A problem happened while handling your request.");

            return CreatedAtAction(nameof(GetById), new { id = leaveTypeDto.LeaveTypeId }, leaveTypeDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LeaveTypesDto leaveTypeDto)
        {
            if (leaveTypeDto == null || leaveTypeDto.LeaveTypeId != id)
                return BadRequest();

            var result = await _service.UpdateLeaveTypeAsync(leaveTypeDto);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteLeaveTypeAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
