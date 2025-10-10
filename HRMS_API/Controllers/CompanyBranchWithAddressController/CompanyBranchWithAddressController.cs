using HRMS_Application.Interfaces.CompanyBranchWithAddress;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.CompanyBranchController
{
    [Route("api/companybranchwithaddress")]
    [Authorize]
    [ApiController]
    public class CompanyBranchWithAddressController : ControllerBase
    {
        private readonly ICompanyBranchWithAddressService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public CompanyBranchWithAddressController(ICompanyBranchWithAddressService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        #region GET BRANCHES (WITH ADDRESS)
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

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters))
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

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters))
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

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters))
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
