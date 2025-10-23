using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Reimbursement
{
    /// <summary>
    /// Controller for handling data reimbursement requests.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class DataReimbursementController : ControllerBase
    {
        private readonly IDataReimbursementService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataReimbursementController"/> class.
        /// </summary>
        /// <param name="service">Service for handling data reimbursement operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="permissionSettings">Permission settings for reimbursement operations.</param>
        public DataReimbursementController(IDataReimbursementService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        /// <summary>
        /// Creates a new data reimbursement request.
        /// </summary>
        /// <param name="dto">The data reimbursement data transfer object.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the status of the creation.</returns>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] DataReimbursementDto dto, CancellationToken cancellationToken)
        {
            var id = await _service.CreateAsync(dto, _user.UserIdInt(), _user.CompanyId(), (short)_user.BranchId(), cancellationToken);
            return StatusCode(201, new { ReimbursementId = id, Message = "Created successfully." });
        }

        /// <summary>
        /// Updates an existing data reimbursement request.
        /// </summary>
        /// <param name="id">The ID of the data reimbursement request to update.</param>
        /// <param name="dto">The updated data reimbursement data transfer object.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the status of the update.</returns>
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DataReimbursementDto dto, CancellationToken cancellationToken)
        {
            dto.DataReimbursementId = id;
            await _service.UpdateAsync(id, dto, _user.UserIdInt(), cancellationToken);
            return Ok(new { Message = "Updated successfully." });
        }

        /// <summary>
        /// Retrieves a data reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the data reimbursement request to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the data reimbursement details.</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return result == null ? NotFound("Not found") : Ok(result);
        }

        /// <summary>
        /// Retrieves all data reimbursement requests with pagination and optional query parameters.
        /// </summary>
        /// <param name="queryParams">The query parameters for pagination and filtering.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of data reimbursements.</returns>
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll(
            [FromQuery] ReimbursementQueryParameters queryParams,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _service.GetAllAsync(_user.CompanyId(), queryParams, cancellationToken);

            return Ok(new
            {
                TotalCount = totalCount,
                PageNumber = queryParams.PageNumber,
                PageSize = queryParams.PageSize,
                Data = items
            });
        }

        /// <summary>
        /// Deletes a data reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the data reimbursement to delete.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the status of the delete operation.</returns>
        /// <exception cref="SecurityException">Thrown if the user does not have permission to delete reimbursements.</exception>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (!await _user.HasPermissionAsync(_user.UserIdInt(), _permissions.Reimbursement.ApproveAsHR, cancellationToken))
                throw new SecurityException("You do not have permission to delete reimbursements.");

            await _service.DeleteAsync(id, _user.UserIdInt(), cancellationToken);
            return Ok(new { Message = "Deleted successfully." });
        }

        /// <summary>
        /// Approves a data reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the data reimbursement to approve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the approval status.</returns>
        [HttpPost("approve/{id}")]
        public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            var currentStatusId = await _service.GetCurrentStatusIdAsync(id, cancellationToken);

            var statusPendingManager = await _service.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var statusPendingHR = await _service.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var statusPendingFinance = await _service.GetStatusIdByNameAsync("Pending Finance", cancellationToken);

            var hasManagerPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsManager, cancellationToken);
            var hasHRPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken);
            var hasFinancePermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            if (currentStatusId == statusPendingManager && !hasManagerPermission)
                return Forbid("You do not have Manager approval rights.");

            if (currentStatusId == statusPendingHR && !hasHRPermission)
                return Forbid("You do not have HR approval rights.");

            if (currentStatusId == statusPendingFinance && !hasFinancePermission)
                return Forbid("You do not have Finance approval rights.");

            await _service.ApproveAsync(id, userId, cancellationToken);
            return Ok(new { Message = "Approved successfully." });
        }

        /// <summary>
        /// Rejects a data reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the data reimbursement to reject.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the rejection status.</returns>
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
            return Ok(new { Message = "Rejected successfully." });
        }

        /// <summary>
        /// Retrieves a list of pending data reimbursement requests for the current user.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of pending reimbursement requests.</returns>
        [HttpGet("get-pending")]
        [Authorize]
        public async Task<IActionResult> GetPendingReimbursements(CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            var result = await _service.GetPendingByUserAsync(userId, cancellationToken);
            return Ok(result);
        }
    }
}
