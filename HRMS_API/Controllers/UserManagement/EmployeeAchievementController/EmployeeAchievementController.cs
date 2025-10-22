using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.EmployeeAchievementService;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserManagement.EmployeeAchievementController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    /// <summary>
    /// Controller for managing employee achievements, including add, update, get, delete, and status update operations.
    /// </summary>
    public class EmployeeAchievementController : ControllerBase
    {
        private readonly IEmployeeAchievementService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeAchievementController"/> class.
        /// </summary>
        /// <param name="service">Service for employee achievement operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        /// <param name="userPermissionValidator">Validator for user permissions.</param>
        /// <param name="userManagementService">Service for user management operations.</param>
        public EmployeeAchievementController(
            IEmployeeAchievementService service,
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
        /// Add EmployeeAchievements by own User as well as Hr
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] EmployeeAchievementDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid request payload.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (dto.UserId <= 0)
                return BadRequest("UserId in payload must be a valid positive integer.");

            if (await _permissionValidator.IsSuperAdmin(dto.UserId))
            {
                if (dto.UserId != userId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });
                }
                await _service.AddEmployeeAchievement(dto, userId);
                return StatusCode(StatusCodes.Status201Created);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.AddEmployeeAchievement(dto, userId);
                return StatusCode(StatusCodes.Status201Created, "Achievement added successfully.");
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                if (dto.UserId != userId)
                {
                    AppLogger.Warn($"[EmployeeAchievementController] Unauthorized add attempt. TokenUser={userId}, PayloadUser={dto.UserId}");
                    return Forbid("You are not allowed to add achievements for another user.");
                }

                await _service.AddEmployeeAchievement(dto, userId);
                return StatusCode(StatusCodes.Status201Created, "Achievement added successfully.");
            }

            AppLogger.Warn($"[EmployeeAchievementController] Forbidden add attempt by User={userId}");
            return Forbid("You do not have permission to add employee achievements.");
        }


        /// <summary>
        /// Update Employee Achievements by own User as well as Hr 
        /// </summary>

        [HttpPut]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] EmployeeAchievementDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid request payload.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (dto.UserId <= 0)
                return BadRequest("UserId in payload must be a valid positive integer.");

            var companyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(dto.UserId))
            {
                if (dto.UserId != userId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });
                }
                await _service.UpdateEmployeeAchievement(dto, userId);
                return StatusCode(StatusCodes.Status200OK);
            }

            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, cancellationToken);
                if (targetUser.CompanyId != companyId)
                    throw new ForbiddenException("You can only update employee achievements data of users for your own company.");

                await _service.UpdateEmployeeAchievement(dto, userId);
                return Ok("Achievement updated successfully.");
            }

            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                if (dto.UserId != userId)
                {
                    AppLogger.Warn($"[EmployeeAchievementController] Unauthorized update attempt. TokenUser={userId}, PayloadUser={dto.UserId}");
                    return Forbid("You are not allowed to update achievements for another user.");
                }

                await _service.UpdateEmployeeAchievement(dto, userId);
                return Ok("Achievement updated successfully.");
            }


            AppLogger.Warn($"[EmployeeAchievementController] Forbidden update attempt by User={userId}");
            return Forbid("You do not have permission to update employee achievements.");
        }


        /// <summary>
        /// Get EmployeeAchievement by Own User as well as HR use
        /// </summary>
        [HttpGet]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? achievementId, [FromQuery] int? targetUserId, [FromQuery] string? searchText, int? pageNo = 1, int? pageSize = 10, CancellationToken cancellationToken = default)
        {
            var callerUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (callerUserId <= 0)
                return Unauthorized("Invalid user information in token.");
            
            if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ManageHr, cancellationToken))
            {
                var data = await _service.GetEmployeeAchievementsAsync(
                    callerUserId, achievementId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);
                return Ok(data);
            }
            
            else if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ViewOwn, cancellationToken))
            {                
                var data = await _service.GetEmployeeAchievementsAsync(
                    callerUserId, achievementId, null, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);
                return Ok(data);
            }

            return Forbid();
        }

        /// <summary>
        /// Delete certificate by User
        /// </summary>
        
        [HttpDelete]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int achievementId, [FromQuery] string reasonText, CancellationToken cancellationToken = default)
        {
            if (achievementId <= 0)
            {
                return BadRequest("AchievementId must be greater than zero.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.DeleteEmployeeAchievement(achievementId, userId, reasonText);
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                await _service.DeleteEmployeeAchievement(achievementId, userId, reasonText);
            }


            return StatusCode(StatusCodes.Status204NoContent);
        }

        /// <summary>
        /// patch Employee Achievements status by HR
        /// </summary>

        // HR use

        [HttpPatch("status")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int achievementId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
            {
                return BadRequest("Invalid statusId.");
            }

            var userId = _user.UserIdInt();

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.UpdateEmployeeAchievement(achievementId, statusId, userId, cancellationToken);
            }
            
            return Ok();
        }               
    }
}
