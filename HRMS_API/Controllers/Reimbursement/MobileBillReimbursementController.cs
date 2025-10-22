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
    /// <summary>
    /// Controller for handling mobile bill reimbursement requests.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class MobileBillReimbursementController : ControllerBase
    {
        private readonly IMobileBillReimbursementService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="MobileBillReimbursementController"/> class.
        /// </summary>
        /// <param name="service">Service for handling mobile bill reimbursement operations.</param>
        /// <param name="user">Accessor for retrieving current user information.</param>
        /// <param name="permissionSettings">Permission settings for mobile bill reimbursement operations.</param>
        public MobileBillReimbursementController(IMobileBillReimbursementService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        /// <summary>
        /// Creates a new mobile bill reimbursement request.
        /// </summary>
        /// <param name="dto">The mobile bill reimbursement data transfer object (DTO) containing the details of the request.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response with the status code 201 and the reimbursement ID upon successful creation.</returns>
        [HttpPost("create")]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] MobileBillReimbursementDto dto, CancellationToken cancellationToken)
        {
            var id = await _service.CreateAsync(dto, _user.UserIdInt(), _user.CompanyId(), (short)_user.BranchId(), cancellationToken);
            return StatusCode(201, new { ReimbursementId = id });
        }

        /// <summary>
        /// Updates an existing mobile bill reimbursement request by ID.
        /// </summary>
        /// <param name="id">The ID of the reimbursement request to update.</param>
        /// <param name="dto">The updated mobile bill reimbursement data transfer object (DTO).</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response indicating the success of the update operation.</returns>
        [HttpPut("update/{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] MobileBillReimbursementDto dto, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(id, dto, _user.UserIdInt(), cancellationToken);
            return Ok("Updated successfully.");
        }

        /// <summary>
        /// Retrieves a mobile bill reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the reimbursement request to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response with the requested reimbursement details or a 404 Not Found status if not found.</returns>
        [HttpGet("get/{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, _user.CompanyId(), cancellationToken);
            return result == null ? NotFound("Not found") : Ok(result);
        }

        /// <summary>
        /// Retrieves all mobile bill reimbursement requests, with optional search and pagination.
        /// </summary>
        /// <param name="searchBillNo">Optional search filter for the bill number.</param>
        /// <param name="pageNumber">The page number for pagination (default is 1).</param>
        /// <param name="pageSize">The number of items per page (default is 10).</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response with a list of all mobile bill reimbursements, including pagination details.</returns>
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

        /// <summary>
        /// Deletes a mobile bill reimbursement request by ID.
        /// </summary>
        /// <param name="id">The ID of the reimbursement request to delete.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response indicating the status of the deletion operation.</returns>
        /// <exception cref="SecurityException">Thrown if the user does not have permission to delete reimbursements.</exception>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (!await _user.HasPermissionAsync(_user.UserIdInt(), _permissions.Reimbursement.ApproveAsHR, cancellationToken))
                throw new SecurityException("You do not have permission to delete reimbursements.");

            await _service.DeleteAsync(id, _user.CompanyId(), _user.UserIdInt(), cancellationToken);
            return Ok("Deleted successfully.");
        }

        /// <summary>
        /// Approves a mobile bill reimbursement request by ID.
        /// The approval process is based on the current status of the request.
        /// </summary>
        /// <param name="id">The ID of the reimbursement request to approve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response indicating the approval status and progress to the next approval step.</returns>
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

        /// <summary>
        /// Rejects a mobile bill reimbursement request by ID.
        /// </summary>
        /// <param name="id">The ID of the reimbursement request to reject.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response indicating the rejection status.</returns>
        /// <exception cref="SecurityException">Thrown if the user does not have permission to reject reimbursements.</exception>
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

        /// <summary>
        /// Retrieves all pending mobile bill reimbursement requests based on the provided status.
        /// </summary>
        /// <param name="statusName">The status name of the reimbursement requests to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response with a list of pending reimbursement requests.</returns>
        [HttpGet("get-pending")]
        [Authorize]
        public async Task<IActionResult> GetPendingReimbursements([FromQuery] string statusName, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            if (string.IsNullOrWhiteSpace(statusName))
                return BadRequest("Status name is required.");

            var result = await _service.GetPendingReimbursementsAsync(userId, statusName, cancellationToken);
            return Ok(result);
        }
    }
}
