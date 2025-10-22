using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserManagement.EmployeeBankInfoController
{
    /// <summary>
    /// Controller for managing employee bank information, including add, update, get, delete, and status update operations.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeBankInfoController : ControllerBase
    {
        private readonly IEmployeeBankInfoService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeBankInfoController"/> class.
        /// </summary>
        /// <param name="service">Service for employee bank info operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        /// <param name="userPermissionValidator">Validator for user permissions.</param>
        /// <param name="userManagementService">Service for user management operations.</param>
        public EmployeeBankInfoController(
            IEmployeeBankInfoService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options,
            IUserPermissionValidator userPermissionValidator,
            IUserManagementService userManagementService)
        {
            _service = service;
            _user = user;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
            _userManagementService = userManagementService;
        }

        /// <summary>
        /// Add Employee Bank Account by User.
        /// </summary>
        [HttpPost]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] EmployeeBankInfoDto dto, CancellationToken cancellationToken = default)
        {
            AppLogger.Info($"Attempting to add Employee Bank Info for UserId: {dto?.UserId}");

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _permissionValidator.IsSuperAdmin(dto.UserId))
            {
                if (dto.UserId != userId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });
                }
                await _service.AddEmployeeBankInfo(dto, userId);
                return StatusCode(StatusCodes.Status201Created);
            }

            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                await _service.AddEmployeeBankInfo(dto, userId, cancellationToken);
                AppLogger.Info($"Employee Bank Info added successfully by HR user {userId} for employee {dto.UserId}.");
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId != userId)
                {
                    AppLogger.Warn($"User {userId} attempted to add bank info for another user without permission.");
                    return Forbid("You do not have permission to add bank info for other employees.");
                }

                await _service.AddEmployeeBankInfo(dto, userId, cancellationToken);
                AppLogger.Info($"Employee Bank Info added successfully for user {userId} (self).");
            }
            else
            {
                AppLogger.Warn($"User {userId} attempted to add bank info without sufficient permission.");
                return Forbid("You do not have permission to manage employee bank information.");
            }

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Update Employee Bank by own User as well as Hr
        /// </summary>

        /// <summary>
        /// Update Employee Bank Info (Self or HR).
        /// </summary>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] EmployeeBankInfoDto dto, CancellationToken cancellationToken = default)
        {
            AppLogger.Info($"Attempting to update Employee Bank Info for UserId: {dto?.UserId}");
           
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.BankInfoId <= 0)
            {
                AppLogger.Warn("BankInfoId is invalid or missing in the request payload.");
                return BadRequest("Valid BankInfoId is required for update.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var companyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(dto.UserId))
            {
                if (dto.UserId != userId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });
                }
                await _service.UpdateEmployeeBankInfo(dto, userId);
                return StatusCode(StatusCodes.Status201Created);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, cancellationToken);

                if (targetUser.CompanyId != companyId)
                    throw new ForbiddenException("You can only update core skill data of users for your own company.");

                await _service.UpdateEmployeeBankInfo(dto, userId, cancellationToken);
                AppLogger.Info($"Employee Bank Info updated successfully by HR user {userId} for employee {dto.UserId}.");
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId != userId)
                {
                    AppLogger.Warn($"User {userId} attempted to update another user's bank info (TargetUserId={dto.UserId}).");
                    return Forbid("You can only update your own bank information.");
                }

                await _service.UpdateEmployeeBankInfo(dto, userId, cancellationToken);
                AppLogger.Info($"Employee Bank Info updated successfully by self user {userId}.");
            }
            else
            {
                AppLogger.Warn($"User {userId} attempted to update bank info without sufficient permissions.");
                return Forbid("You do not have permission to update employee bank information.");
            }

            return Ok(new { Message = "Employee Bank Info updated successfully." });
        }


        /// <summary>
        /// Gets EmployeeBankInfo for own user or HR (with targetUserId). Supports search and pagination.
        /// </summary>
        [HttpGet]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? bankInfoId, [FromQuery] int? targetUserId, [FromQuery] string? searchText, [FromQuery] int? pageNo = null, [FromQuery] int? pageSize = null, CancellationToken cancellationToken = default)
        {
            var callerUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (callerUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ManageHr, cancellationToken))
            {
                var data = await _service.GetEmployeeBankInfosAsync(
                    callerUserId, bankInfoId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);
                return Ok(data);
            }
            else if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                var data = await _service.GetEmployeeBankInfosAsync(
                    callerUserId, bankInfoId, null, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);
                return Ok(data);
            }

            return Forbid();
        }

        /// <summary>
        /// Delete Employee bank by User.
        /// </summary>
        [HttpDelete]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int bankInfoId, string reasonText, CancellationToken cancellationToken = default)
        {
            if (bankInfoId <= 0)
            {
                return BadRequest("Invalid bankInfoId");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.DeleteEmployeeBankInfo(bankInfoId, userId, reasonText, cancellationToken);
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                await _service.DeleteEmployeeBankInfo(bankInfoId, userId, reasonText, cancellationToken);
            }
            
            return StatusCode(StatusCodes.Status204NoContent);
        }

        /// <summary>
        /// Updates the status of an employee bank info record.
        /// </summary>
        /// <param name="bankInfoId">The bank info ID.</param>
        /// <param name="statusId">The new status ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>An IActionResult indicating the result of the operation.</returns>
        [HttpPatch("status")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int bankInfoId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (bankInfoId <= 0)
            {
                return BadRequest("Invalid bankInfoId");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.UpdateEmployeeBankStatus(bankInfoId, statusId, userId, cancellationToken);
            }
            
            return Ok();
        }       
    }
}
