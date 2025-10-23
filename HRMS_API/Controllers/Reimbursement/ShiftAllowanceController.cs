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
    /// Controller for managing shift allowances, including creation, approval, rejection, and deletion.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftAllowanceController : ControllerBase
    {
        private readonly IShiftAllowanceService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="ShiftAllowanceController"/> class.
        /// </summary>
        /// <param name="service">The service that handles shift allowance operations.</param>
        /// <param name="user">The current user accessor for retrieving user-related data.</param>
        /// <param name="permissionSettings">Permission settings related to shift allowance operations.</param>
        public ShiftAllowanceController(IShiftAllowanceService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        /// <summary>
        /// Creates a new shift allowance request.
        /// </summary>
        /// <param name="dto">The data transfer object containing shift allowance details.</param>
        /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
        /// <returns>Returns a status code of 201 with the ID of the newly created shift allowance.</returns>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] ShiftAllowanceDto dto, CancellationToken cancellationToken)
        {
            var id = await _service.CreateAsync(dto, _user.UserIdInt(), _user.CompanyId(), (short)_user.BranchId(), cancellationToken);
            return StatusCode(201, new { ShiftAllowanceId = id, Message = "Created successfully." });
        }

        /// <summary>
        /// Updates an existing shift allowance request by its ID.
        /// </summary>
        /// <param name="id">The ID of the shift allowance to update.</param>
        /// <param name="dto">The data transfer object with updated shift allowance details.</param>
        /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
        /// <returns>Returns a success message indicating that the shift allowance was updated.</returns>
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ShiftAllowanceDto dto, CancellationToken cancellationToken)
        {
            dto.ShiftAllowancesId = id;
            await _service.UpdateAsync(id, dto, _user.UserIdInt(), cancellationToken);
            return Ok(new { Message = "Updated successfully." });
        }

        /// <summary>
        /// Retrieves a shift allowance request by its ID.
        /// </summary>
        /// <param name="id">The ID of the shift allowance to retrieve.</param>
        /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
        /// <returns>Returns the shift allowance request, or a 404 status if not found.</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, _user.CompanyId(), cancellationToken);
            return result == null ? NotFound(new { Message = "Not found." }) : Ok(result);
        }

        /// <summary>
        /// Retrieves a list of shift allowances, with optional search and pagination.
        /// </summary>
        /// <param name="searchTerm">An optional search term for filtering shift allowances.</param>
        /// <param name="pageNumber">The page number for pagination (default is 1).</param>
        /// <param name="pageSize">The number of items per page (default is 10).</param>
        /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
        /// <returns>Returns a paginated list of shift allowances and the total count.</returns>
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? searchTerm,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _service.GetAllAsync(_user.CompanyId(), searchTerm, pageNumber, pageSize, cancellationToken);

            return Ok(new
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = items
            });
        }

        /// <summary>
        /// Deletes a shift allowance request by its ID.
        /// </summary>
        /// <param name="id">The ID of the shift allowance to delete.</param>
        /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
        /// <returns>Returns a success message indicating the shift allowance was deleted.</returns>
        /// <exception cref="SecurityException">Thrown if the user does not have the required permission to delete a shift allowance.</exception>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (!await _user.HasPermissionAsync(_user.UserIdInt(), _permissions.Reimbursement.ApproveAsHR, cancellationToken))
                throw new SecurityException("You do not have permission to delete allowances.");

            await _service.DeleteAsync(id, _user.CompanyId(), _user.UserIdInt(), cancellationToken);
            return Ok(new { Message = "Deleted successfully." });
        }

        /// <summary>
        /// Approves a shift allowance request based on its current status.
        /// </summary>
        /// <param name="id">The ID of the shift allowance to approve.</param>
        /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
        /// <returns>Returns a success message indicating the shift allowance was approved.</returns>
        [HttpPost("approve/{id}")]
        [Authorize]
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
        /// Rejects a shift allowance request by its ID.
        /// </summary>
        /// <param name="id">The ID of the shift allowance to reject.</param>
        /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
        /// <returns>Returns a success message indicating the shift allowance was rejected.</returns>
        /// <exception cref="SecurityException">Thrown if the user does not have permission to reject a shift allowance.</exception>
        [HttpPost("reject/{id}")]
        [Authorize]
        public async Task<IActionResult> Reject(int id, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            var hasPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsManager, cancellationToken)
                                || await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken)
                                || await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            if (!hasPermission)
                throw new SecurityException("You do not have permission to reject allowances.");

            await _service.RejectAsync(id, userId, cancellationToken);
            return Ok(new { Message = "Rejected successfully." });
        }

        /// <summary>
        /// Retrieves a list of all pending shift allowances for the current user.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the operation if needed.</param>
        /// <returns>Returns a list of pending shift allowance requests.</returns>
        [HttpGet("get-pending")]
        [Authorize]
        public async Task<IActionResult> GetPendingReimbursements(CancellationToken cancellationToken)
        {
            var result = await _service.GetPendingReimbursementsAsync(_user.UserIdInt(), cancellationToken);
            return Ok(result);
        }
    }
}
