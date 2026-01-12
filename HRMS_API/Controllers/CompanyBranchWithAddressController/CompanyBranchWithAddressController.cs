using HRMS_Application.Interfaces.CompanyBranchWithAddress;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.CompanyBranchController
{
    /// <summary>
    /// Controller for managing company branches with their addresses.
    /// </summary>
    [Route("api/companybranchwithaddress")]
    [Authorize]
    [ApiController]
    public class CompanyBranchWithAddressController : ControllerBase
    {
        private readonly ICompanyBranchWithAddressService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyBranchWithAddressController"/> class.
        /// </summary>
        /// <param name="service">Service for branch and address operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        public CompanyBranchWithAddressController(ICompanyBranchWithAddressService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        #region GET BRANCHES (WITH ADDRESS)
        /// <summary>
        /// Gets a paged list of company branches with their addresses.
        /// </summary>
        /// <param name="companyId">Optional company ID to filter branches.</param>
        /// <param name="branchId">Optional branch ID to filter branches.</param>
        /// <param name="searchTerm">Optional search term for branch name or address.</param>
        /// <param name="pageNo">Page number for pagination.</param>
        /// <param name="pageSize">Page size for pagination.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Paged result of branches with addresses.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get(
            [FromQuery] Guid? companyId,
            [FromQuery] short? branchId,
            [FromQuery] string? searchTerm = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var branches = await _service.GetBranchesAsync(companyId, branchId, searchTerm, pageNo, pageSize, cancellationToken);

            if (branches == null || !branches.Items.Any())
            {
                AppLogger.Warn("No branches found.");
                return NotFound("No branch records found.");
            }

            return Ok(branches);
        }
        #endregion

        #region ADD BRANCH (MANDATORY ADDRESS)
        /// <summary>
        /// Adds a new company branch with its address.
        /// </summary>
        /// <param name="dto">Branch and address data transfer object.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Status of the creation operation.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] BranchAddressDto dto, CancellationToken cancellationToken = default)
        {
            AppLogger.Info($"Attempting to create new branch with address for company: {dto.CompanyId}");

            if (dto == null)
            {
                AppLogger.Warn("BranchAddressDto is null.");
                return BadRequest("Invalid branch data.");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage))
            {
                AppLogger.Warn($"User {userId} attempted to create branch without permission.");
                return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission to manage branch master data." });
            }

            await _service.AddBranchWithAddressAsync(dto, userId, cancellationToken);

            AppLogger.Info($"Branch '{dto.BranchName}' created successfully by User={userId}");
            return StatusCode(StatusCodes.Status201Created, "Branch created successfully with address.");
        }
        #endregion

        #region UPDATE BRANCH (AND ADDRESS)
        /// <summary>
        /// Updates an existing company branch and its address.
        /// </summary>
        /// <param name="dto">Branch and address data transfer object.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Status of the update operation.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] BranchAddressDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null || dto.BranchId <= 0)
            {
                AppLogger.Warn("Invalid branch data for update.");
                return BadRequest("Branch ID and valid data are required.");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage))
            {
                AppLogger.Warn($"User {userId} attempted to update branch without permission.");                
                return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission to manage branch master data." });
            }

            await _service.UpdateBranchWithAddressAsync(dto, userId, cancellationToken);

            AppLogger.Info($"Branch '{dto.BranchId}' updated successfully by User={userId}");
            return Ok("Branch and address updated successfully.");
        }
        #endregion

        #region DELETE (SOFT DELETE)
        /// <summary>
        /// Soft deletes a company branch.
        /// </summary>
        /// <param name="branchId">Branch ID to delete.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Status of the delete operation.</returns>
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] short branchId, CancellationToken cancellationToken = default)
        {
            if (branchId <= 0)
            {
                AppLogger.Warn("Invalid branch ID for delete.");
                return BadRequest("Invalid branchId.");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage))
            {
                AppLogger.Warn($"User {userId} attempted to delete branch without permission.");                
                return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission to manage branch master data." });
            }

            await _service.DeleteBranchAsync(branchId, userId, cancellationToken);

            AppLogger.Info($"Branch {branchId} soft deleted by User={userId}");
            return NoContent();
        }
        #endregion
    }
}
