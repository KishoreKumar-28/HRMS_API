using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Reimbursement
{
    [Route("api/[controller]")]
    [ApiController]
    public class RelocationAllowanceController : ControllerBase
    {
        private readonly IRelocationAllowanceService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public RelocationAllowanceController(IRelocationAllowanceService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] RelocationAllowanceDto dto, CancellationToken cancellationToken)
        {
            var id = await _service.CreateAsync(dto, _user.UserIdInt(), _user.CompanyId(), (short)_user.BranchId(), cancellationToken);
            return StatusCode(201, new { ReimbursementId = id, Message = "Created successfully." });
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RelocationAllowanceDto dto, CancellationToken cancellationToken)
        {
            dto.RelocationAllowancesId = id;
            await _service.UpdateAsync(id, dto, _user.UserIdInt(), cancellationToken);
            return Ok(new { Message = "Updated successfully." });
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, _user.CompanyId(), cancellationToken);
            return result == null ? NotFound(new { Message = "Not found." }) : Ok(result);
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll(
     [FromQuery] string? searchBillNo,
     [FromQuery] int pageNumber = 1,
     [FromQuery] int pageSize = 10,
     CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _service.GetAllAsync(_user.CompanyId(), searchBillNo, pageNumber, pageSize, cancellationToken);

            return Ok(new
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = items
            });
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (!await _user.HasPermissionAsync(_user.UserIdInt(), _permissions.Reimbursement.ApproveAsHR, cancellationToken))
                throw new SecurityException("You do not have permission to delete reimbursements.");

            await _service.DeleteAsync(id, _user.CompanyId(), _user.UserIdInt(), cancellationToken);
            return Ok(new { Message = "Deleted successfully." });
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
            var statusClosed = await _service.GetStatusIdByNameAsync("Approved", cancellationToken);

            var hasManagerPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsManager, cancellationToken);
            var hasHRPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken);
            var hasFinancePermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            if (currentStatusId == statusPendingManager)
            {
                if (!hasManagerPermission)
                    return Forbid("You do not have Manager approval rights.");

                await _service.ApproveAsync(id, userId, cancellationToken);
                return Ok(new { Message = "Approved by Manager. Sent to HR." });
            }

            if (currentStatusId == statusPendingHR)
            {
                if (!hasHRPermission)
                    return Forbid("You do not have HR approval rights.");

                await _service.ApproveAsync(id, userId, cancellationToken);
                return Ok(new { Message = "Approved by HR. Sent to Finance." });
            }

            if (currentStatusId == statusPendingFinance)
            {
                if (!hasFinancePermission)
                    return Forbid("You do not have Finance approval rights.");

                await _service.ApproveAsync(id, userId, cancellationToken);
                return Ok(new { Message = "Approved by Finance. Reimbursement process completed." });
            }

            if (currentStatusId == statusClosed)
            {
                return BadRequest(new { Message = "This request is already closed and cannot be approved further." });
            }

            return BadRequest(new { Message = "Approval not allowed at this stage or already completed." });
        }


        [HttpPost("reject/{id}")]
        [Authorize]
        public async Task<IActionResult> Reject(int id, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();

            var hasPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsManager, cancellationToken)
                                || await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken)
                                || await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            if (!hasPermission)
                throw new SecurityException("You do not have permission to reject reimbursements.");

            await _service.RejectAsync(id, userId, cancellationToken);
            return Ok(new { Message = "Rejected successfully." });
        }

        [HttpGet("get-pending")]
        [Authorize]
        public async Task<IActionResult> GetPendingReimbursements(CancellationToken cancellationToken)
        {
            var result = await _service.GetPendingReimbursementsAsync(_user.UserIdInt(), cancellationToken);
            return Ok(result);
        }
    }
}
