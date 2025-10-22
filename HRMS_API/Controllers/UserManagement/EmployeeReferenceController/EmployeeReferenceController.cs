using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.ComponentModel.Design;

namespace HRMS_API.Controllers.UserManagement.EmployeeReferenceController
{
    /// <summary>
    /// Controller for managing employee references, including add, update, delete, and status operations.
    /// </summary>
    [Authorize]
    [Route("api/employeereference")]
    [ApiController]
    public class EmployeeReferenceController : ControllerBase
    {
        private readonly IEmployeeReferenceService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeReferenceController"/> class.
        /// </summary>
        /// <param name="service">The employee reference service.</param>
        /// <param name="user">The current user accessor.</param>
        /// <param name="options">The permission settings options.</param>
        /// <param name="userPermissionValidator">The user permission validator.</param>
        /// <param name="userManagementService">The user management service.</param>
        public EmployeeReferenceController(
            IEmployeeReferenceService service,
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
        /// Add Employee Reference by own User as well as Hr
        /// </summary>
        [HttpPost]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] EmployeeReferenceDto dto, CancellationToken cancellationToken)
        {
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
                await _service.AddEmployeeReference(dto, userId);
                return StatusCode(StatusCodes.Status201Created);
            }

            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                await _service.AddEmployeeReference(dto, userId, cancellationToken);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId == userId)
                {
                    await _service.AddEmployeeReference(dto, userId, cancellationToken);
                }
            }

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Update Employee Reference by own User as well as Hr 
        /// </summary>
        [HttpPut]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] EmployeeReferenceDto dto, CancellationToken cancellationToken)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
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
                await _service.UpdateEmployeeReference(dto, userId);
                return StatusCode(StatusCodes.Status201Created);
            }

            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, cancellationToken);
                if (targetUser.CompanyId != companyId)
                    throw new ForbiddenException("You can only update core skill data of users for your own company.");

                await _service.UpdateEmployeeReference(dto, userId, cancellationToken);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId == userId)
                {
                    await _service.UpdateEmployeeReference(dto, userId, cancellationToken);
                }
            }

            return Ok();
        }

        /// <summary>
        /// Get Employee Reference by Own User as well as HR use
        /// </summary>
        [HttpGet]        
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? referenceId, [FromQuery] int? targetUserId, [FromQuery] string? searchText, [FromQuery] int? pageNo = 1, [FromQuery] int? pageSize = 10, CancellationToken cancellationToken = default)
        {
            var callerUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (callerUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ManageHr, cancellationToken))
            {
                var data = await _service.GetEmployeeReferencesAsync(
                    callerUserId, referenceId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);
                return Ok(data);
            }
            else if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                var data = await _service.GetEmployeeReferencesAsync(
                    callerUserId, referenceId, null, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);
                return Ok(data);
            }

            return Forbid();
        }

        /// <summary>
        /// Deletes an employee reference by reference ID and reason text.
        /// </summary>
        /// <param name="referenceId">The reference ID to delete.</param>
        /// <param name="reasonText">The reason for deletion.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>No content result if successful.</returns>
        [HttpDelete]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int referenceId, string reasonText, CancellationToken cancellationToken = default)
        {
            if (referenceId <= 0)
            {
                throw new ArgumentNullException(nameof(referenceId));
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.DeleteEmployeeReference(referenceId, userId, reasonText, cancellationToken);
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                await _service.DeleteEmployeeReference(referenceId, userId, reasonText, cancellationToken);
            }
            
            return NoContent();
        }

        /// <summary>
        /// Updates the status of an employee reference.
        /// </summary>
        /// <param name="referenceId">The reference ID to update.</param>
        /// <param name="statusId">The new status ID.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>OK result if successful.</returns>
        [HttpPatch("status")]        
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int referenceId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (referenceId <= 0)
            {
                throw new ArgumentException("ReferenceId must be greater than zero", nameof(referenceId));
            }
            if (statusId <= 0)
            {
                throw new ArgumentException("StatusId must be greater than zero", nameof(statusId));
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.UpdateEmployeeReferenceStatus(referenceId, statusId, userId, cancellationToken);
            }

            return Ok();
        }       
    }
}
