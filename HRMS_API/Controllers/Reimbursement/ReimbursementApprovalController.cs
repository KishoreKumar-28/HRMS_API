using HRMS_Application.Services;
using HRMS_Domain.Models.DTOs.Reimbursement;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HRMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReimbursementApprovalController : ControllerBase
    {
        private readonly IReimbursementApprovalService _service;

        public ReimbursementApprovalController(IReimbursementApprovalService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var approvalDto = await _service.GetByIdAsync(id);
            if (approvalDto == null) return NotFound();
            return Ok(approvalDto);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var approvals = await _service.GetAllAsync();
            return Ok(approvals);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApprovalUpdateDto approvalDto)
        {
            var created = await _service.CreateAsync(approvalDto);
            return CreatedAtAction(nameof(GetById), new { id = created.ReimbursementApprovalId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ApprovalUpdateDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
