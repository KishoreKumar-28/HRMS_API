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
    /// <summary>
    /// Controller for managing local conveyance reimbursement requests.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LocalConveyanceController : ControllerBase
    {
        private readonly ILocalConveyanceService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalConveyanceController"/> class.
        /// </summary>
        /// <param name="service">Service for handling local conveyance reimbursement operations.</param>
        /// <param name="user">Accessor for retrieving current user information.</param>
        /// <param name="permissionSettings">Permission settings for local conveyance reimbursement operations.</param>
        public LocalConveyanceController(ILocalConveyanceService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        /// <summary>
        /// Creates a new local conveyance reimbursement request.
        /// </summary>
        /// <param name="dto">The local conveyance reimbursement data transfer object (DTO).</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response with status code 201 and the reimbursement ID upon successful creation.</returns>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] LocalConveyanceDto dto, CancellationToken cancellationToken)
        {
            var id = await _service.CreateAsync(dto, _user.UserIdInt(), _user.CompanyId(), (short)_user.BranchId(), cancellationToken);
            return StatusCode(201, new { ReimbursementId = id, Message = "Created successfully." });
        }

        /// <summary>
        /// Updates an existing local conveyance reimbursement request by ID.
        /// </summary>
        /// <param name="id">The ID of the reimbursement request to update.</param>
        /// <param name="dto">The updated local conveyance data transfer object (DTO).</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response indicating the success of the update operation.</returns>
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LocalConveyanceDto dto, CancellationToken cancellationToken)
        {
            dto.LocalConveyanceId = id;
            await _service.UpdateAsync(id, dto, _user.UserIdInt(), cancellationToken);
            return Ok(new { Message = "Updated successfully." });
        }

        /// <summary>
        /// Retrieves a local conveyance reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the reimbursement request to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response with the requested reimbursement details or a 404 Not Found status if not found.</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, _user.CompanyId(), cancellationToken);
            return result == null ? NotFound(new { Message = "Not found." }) : Ok(result);
        }

        /// <summary>
        /// Retrieves all local conveyance reimbursement requests, with optional pagination.
        /// </summary>
        /// <param name="queryParams">The query parameters for pagination and filtering.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response with a list of all local conveyance reimbursements, including pagination details.</returns>
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll(
            [FromQuery] LocalConveyanceQueryParameters queryParams,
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
        /// Deletes a local conveyance reimbursement request by its ID.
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
            return Ok(new { Message = "Deleted successfully." });
        }

        /// <summary>
        /// Approves a local conveyance reimbursement request by its ID.
        /// Depending on the current status, the request will be approved by the appropriate role (Manager, HR, Finance).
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

            return BadRequest(new { Message = "Approval not allowed at this stage or already completed." });
        }

        /// <summary>
        /// Rejects a local conveyance reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the reimbursement request to reject.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A response indicating the rejection status.</returns>
        /// <exception cref="SecurityException">Thrown if the user does not have permission to reject reimbursements.</exception>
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

        /// <summary>
        /// Retrieves a list of all pending local conveyance reimbursement requests.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token to cancel the operation if needed.</param>
        /// <returns>A list of all pending reimbursement requests.</returns>
        [HttpGet("get-pending")]
        [Authorize]
        public async Task<IActionResult> GetPendingReimbursements(CancellationToken cancellationToken)
        {
            var result = await _service.GetPendingReimbursementsAsync(_user.UserIdInt(), cancellationToken);
            return Ok(result);
        }
    }
}
