using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System;
using System.Security;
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
        private readonly PermissionSettings _permissions;


        public ReimbursementController(IReimbursementService service, CurrentUserAccessor user,IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Basic User, HR, HR Manager")]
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

        /// <summary>
        /// Retrieves all pending reimbursements for the current user based on their role.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A list of pending reimbursements.</returns>
        [HttpGet("get-pending")]
        //[Authorize(Roles = "DepartmentHead, HR Manager, Finance")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)] 
        public async Task<IActionResult> GetPendingReimbursements(CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
            {
                throw new SecurityException("You do not have permission to view pending reimbursements.");
            }

            var result = await _service.GetPendingReimbursementsAsync(userId, cancellationToken);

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
