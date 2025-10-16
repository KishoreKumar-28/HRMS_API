using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Reimbursement
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileBillReimbursementController : ControllerBase
    {
        private readonly IMobileBillReimbursementService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public MobileBillReimbursementController(IMobileBillReimbursementService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        [HttpPost("create")]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] MobileBillReimbursementDto dto, CancellationToken cancellationToken)
        {
            var id = await _service.CreateAsync(dto, _user.UserIdInt(), _user.CompanyId(), (short)_user.BranchId(), cancellationToken);
            return StatusCode(201, new { ReimbursementId = id });
        }

        [HttpPut("update/{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] MobileBillReimbursementDto dto, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(id, dto, _user.UserIdInt(), cancellationToken);
            return Ok("Updated successfully.");
        }

        [HttpGet("get/{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, _user.CompanyId(), cancellationToken);
            return result == null ? NotFound("Not found") : Ok(result);
        }

        [HttpGet("get-all")]
        [Authorize]
        public async Task<IActionResult> GetAll(
      [FromQuery] string? searchBillNo = null,
      [FromQuery] int pageNumber = 1,
      [FromQuery] int pageSize = 10,
      CancellationToken cancellationToken = default)
        {
            var companyId = _user.CompanyId();

            var (items, totalCount) = await _service.GetAllAsync(companyId, searchBillNo, pageNumber, pageSize, cancellationToken);

            Response.Headers.Add("X-Total-Count", totalCount.ToString());

            return Ok(new
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (!await _user.HasPermissionAsync(_user.UserIdInt(), _permissions.Reimbursement.ApproveAsHR, cancellationToken))
                throw new SecurityException("You do not have permission to delete reimbursements.");

            await _service.DeleteAsync(id, _user.CompanyId(), _user.UserIdInt(), cancellationToken);
            return Ok("Deleted successfully.");
        }


        [HttpPost("approve/{id}")]
        [Authorize]
        public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            var currentStatusId = await _service.GetCurrentStatusIdAsync(id, cancellationToken);

            var statusPendingManager = await _service.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var statusPendingHR = await _service.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var statusPendingFinance = await _service.GetStatusIdByNameAsync("Pending Finance", cancellationToken);

            if (currentStatusId == statusPendingManager)
            {
                var creatorReportingTo = await _service.GetCreatorReportingToAsync(id, cancellationToken); 
                if (userId != creatorReportingTo)
                {
                    return Forbid("Only the reporting head can approve this stage.");
                }
            }
            else if (currentStatusId == statusPendingHR)
            {
                var hasHRPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken);
                if (!hasHRPermission)
                {
                    return Forbid("You do not have HR approval rights.");
                }
            }
            else if (currentStatusId == statusPendingFinance)
            {
                var hasFinancePermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);
                if (!hasFinancePermission)
                {
                    return Forbid("You do not have Finance approval rights.");
                }
            }

            await _service.ApproveAsync(id, userId, cancellationToken);
            return Ok(new { Message = "Approved successfully." });
        }




        [HttpPost("reject/{id}")]
        public async Task<IActionResult> Reject(int id, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();

            var hasPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsManager, cancellationToken)
                                || await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken)
                                || await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            if (!hasPermission)
                throw new SecurityException("You do not have permission to reject reimbursements.");

            await _service.RejectAsync(id, userId, cancellationToken);
            return Ok(new { Message = "Rejected." });
        }

        [HttpGet("get-pending")]
        [Authorize]
        public async Task<IActionResult> GetPendingReimbursements([FromQuery] string statusName, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            if (string.IsNullOrWhiteSpace(statusName))
                return BadRequest("Status name is required.");

            // Optional: Validate permission here if needed

            var result = await _service.GetPendingReimbursementsAsync(userId, statusName, cancellationToken);
            return Ok(result);
        }

    }
}
