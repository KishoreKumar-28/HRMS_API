using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Reimbursement
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterReimbursementController : ControllerBase
    {
        private readonly IMasterReimbursementService _service;

        public MasterReimbursementController(IMasterReimbursementService service)
        {
            _service = service;
        }

        // Create ReimbursementMaster
        [HttpPost("create")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> Create([FromBody] ReimbursementMasterDto dto, CancellationToken cancellationToken)
        {
            var id = await _service.CreateAsync(dto, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { ReimbursementMasterId = id });
        }

        // Get ReimbursementMaster by Id
        [HttpGet("get/{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound("ReimbursementMaster not found");
            return Ok(result);
        }

        // Get all ReimbursementMasters
        [HttpGet("get-all")]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);
            return Ok(result);
        }

        // Update ReimbursementMaster
        [HttpPut("update/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] ReimbursementMasterDto dto, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(id, dto, cancellationToken);
            return Ok("Updated successfully");
        }

        // Soft Delete ReimbursementMaster
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(id, cancellationToken);
            return Ok("Soft Deleted successfully");
        }
    }
}
