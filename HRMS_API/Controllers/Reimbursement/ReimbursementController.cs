using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.Reimbursement
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReimbursementController : ControllerBase
    {
        private readonly IReimbursementService _service;
        private readonly CurrentUserAccessor _user;

        public ReimbursementController(IReimbursementService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost("create")]
        [Authorize(Roles = "BasicUser, HR, HR Manager")]
        public async Task<IActionResult> Create([FromBody] ReimbursementDto dto, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt(); 
            try
            {
                var id = await _service.CreateAsync(dto, userId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, new { ReimbursementId = id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "BasicUser, HR, HR Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] ReimbursementDto dto, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            try
            {
                await _service.UpdateAsync(id, dto, userId, cancellationToken);
                return Ok("Reimbursement updated successfully.");
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("get/{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, [FromQuery] Guid companyId, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, companyId, cancellationToken);
            if (result == null)
                return NotFound("Reimbursement not found");
            return Ok(result);
        }

        [HttpGet("get-all")]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] Guid companyId, CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(companyId, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "HR, HR Manager")]
        public async Task<IActionResult> Delete(int id, [FromQuery] Guid companyId, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt(); 
            try
            {
                await _service.DeleteAsync(id, companyId, userId, cancellationToken);
                return Ok("Reimbursement soft deleted successfully.");
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
