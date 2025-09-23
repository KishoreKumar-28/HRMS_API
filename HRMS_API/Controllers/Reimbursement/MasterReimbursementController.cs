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
        private readonly CurrentUserAccessor _user;

        public MasterReimbursementController(IMasterReimbursementService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        // Create ReimbursementMaster
        [HttpPost("create")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> Create([FromBody] ReimbursementMasterDto dto, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            var id = await _service.CreateAsync(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { ReimbursementMasterId = id });
        }

        // Get ReimbursementMaster by Id
        [HttpGet("get/{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, [FromQuery] Guid companyId, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, companyId, cancellationToken);
            if (result == null) return NotFound("ReimbursementMaster not found");
            return Ok(result);
        }

        // Get all ReimbursementMasters by CompanyId
        [HttpGet("get-all")]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] Guid companyId, CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(companyId, cancellationToken);
            return Ok(result);
        }

        // Update ReimbursementMaster
        [HttpPut("update/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] ReimbursementMasterDto dto, [FromQuery] Guid companyId, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            await _service.UpdateAsync(id, dto, companyId, userId, cancellationToken);
            return Ok("Updated successfully");
        }

        // Soft Delete ReimbursementMaster
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> Delete(int id, [FromQuery] Guid companyId, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            await _service.DeleteAsync(id, companyId, userId, cancellationToken);
            return Ok("Soft Deleted successfully");
        }
    }
}
