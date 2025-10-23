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
    /// Controller for handling certificate reimbursement requests.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CertificateReimbursementController : ControllerBase
    {
        private readonly ICertificateReimbursementService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateReimbursementController"/> class.
        /// </summary>
        /// <param name="service">Service for handling certificate reimbursement operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="permissionSettings">Permission settings.</param>
        public CertificateReimbursementController(
            ICertificateReimbursementService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        /// <summary>
        /// Creates a new certificate reimbursement request.
        /// </summary>
        /// <param name="dto">The certificate reimbursement data transfer object.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the status of the creation.</returns>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CertificateReimbursementDto dto, CancellationToken cancellationToken)
        {
            var id = await _service.CreateAsync(dto, _user.UserIdInt(), _user.CompanyId(), (short)_user.BranchId(), cancellationToken);
            return StatusCode(201, new { CertificateReimbursementId = id, Message = "Created successfully." });
        }

        /// <summary>
        /// Updates an existing certificate reimbursement request.
        /// </summary>
        /// <param name="id">The ID of the certificate reimbursement to update.</param>
        /// <param name="dto">The updated certificate reimbursement data transfer object.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the status of the update.</returns>
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CertificateReimbursementDto dto, CancellationToken cancellationToken)
        {
            dto.CertificateReimbursementId = id;
            await _service.UpdateAsync(id, dto, _user.UserIdInt(), cancellationToken);
            return Ok(new { Message = "Updated successfully." });
        }

        /// <summary>
        /// Retrieves a certificate reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the certificate reimbursement to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the certificate reimbursement details.</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, _user.CompanyId(), cancellationToken);
            return result == null ? NotFound(new { Message = "Not found." }) : Ok(result);
        }

        /// <summary>
        /// Retrieves all certificate reimbursement requests with pagination and optional search.
        /// </summary>
        /// <param name="searchCertificateName">Optional search term for certificate name.</param>
        /// <param name="pageNumber">Page number for pagination (default is 1).</param>
        /// <param name="pageSize">Number of items per page (default is 10).</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing a paginated list of certificate reimbursements.</returns>
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? searchCertificateName,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _service.GetAllAsync(_user.CompanyId(), searchCertificateName, pageNumber, pageSize, cancellationToken);

            return Ok(new
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = items
            });
        }

        /// <summary>
        /// Deletes a certificate reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the certificate reimbursement to delete.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the status of the delete operation.</returns>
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
        /// Approves a certificate reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the certificate reimbursement to approve.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the approval status.</returns>
        [HttpPost("approve/{id}")]
        [Authorize]
        public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();

            var currentStatusId = await _service.GetCurrentStatusIdAsync(id, cancellationToken);

            var statusPendingManager = await _service.GetStatusIdByNameAsync("Pending Dept Head", cancellationToken);
            var statusPendingHR = await _service.GetStatusIdByNameAsync("Pending HR", cancellationToken);
            var statusPendingFinance = await _service.GetStatusIdByNameAsync("Pending Finance", cancellationToken);
            var statusApproved = await _service.GetStatusIdByNameAsync("Approved", cancellationToken);

            var hasHRPermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsHR, cancellationToken);
            var hasFinancePermission = await _user.HasPermissionAsync(userId, _permissions.Reimbursement.ApproveAsFinance, cancellationToken);

            if (currentStatusId == statusPendingManager)
            {
                var creatorReportingTo = await _service.GetCreatorReportingToAsync(id, cancellationToken);

                if (userId != creatorReportingTo)
                {
                    return Forbid("Only the reporting head can approve this stage.");
                }

                await _service.ApproveAsync(id, userId, cancellationToken);
                return Ok(new { Message = "Approved by Manager. Sent to HR." });
            }

            if (currentStatusId == statusPendingHR)
            {
                if (!hasHRPermission)
                {
                    return Forbid("You do not have HR approval rights.");
                }

                await _service.ApproveAsync(id, userId, cancellationToken);
                return Ok(new { Message = "Approved by HR. Sent to Finance." });
            }

            if (currentStatusId == statusPendingFinance)
            {
                if (!hasFinancePermission)
                {
                    return Forbid("You do not have Finance approval rights.");
                }

                await _service.ApproveAsync(id, userId, cancellationToken);
                return Ok(new { Message = "Approved by Finance. Reimbursement process completed." });
            }

            if (currentStatusId == statusApproved)
            {
                return BadRequest(new { Message = "This request has already been approved." });
            }

            return BadRequest(new { Message = "Approval not allowed at this stage." });
        }

        /// <summary>
        /// Rejects a certificate reimbursement request by its ID.
        /// </summary>
        /// <param name="id">The ID of the certificate reimbursement to reject.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the rejection status.</returns>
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
        /// Retrieves a list of pending certificate reimbursement requests.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of pending reimbursement requests.</returns>
        [HttpGet("get-pending")]
        [Authorize]
        public async Task<IActionResult> GetPendingReimbursements(CancellationToken cancellationToken)
        {
            var result = await _service.GetPendingReimbursementsAsync(_user.UserIdInt(), cancellationToken);
            return Ok(result);
        }
    }
}
