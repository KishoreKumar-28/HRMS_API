using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.CoreSkillsService;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserManagement.CoreSkillsController
{
    /// <summary>
    /// Controller for managing core skills of users, including add, update, delete, and retrieval operations.
    /// </summary>
    [Authorize]
    [Route("api/coreskills")]
    [ApiController]
    public class CoreSkillsController : ControllerBase
    {
        private readonly ICoreSkillsService _service;
        private readonly CurrentUserAccessor _user;
        /// <summary>
        /// Permission settings options for user management.
        /// </summary>
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CoreSkillsController"/> class.
        /// </summary>
        /// <param name="service">The core skills service.</param>
        /// <param name="user">The current user accessor.</param>
        /// <param name="options">The permission settings options.</param>
        /// <param name="userPermissionValidator">The user permission validator.</param>
        /// <param name="userManagementService">The user management service.</param>
        public CoreSkillsController(
            ICoreSkillsService service,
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
        /// Add CoreSkill by User
        /// </summary>

        [HttpPost]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCoreSkill([FromBody] CoreSkillsDto dto, CancellationToken cancellationToken = default)
        {
            
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (dto.UserId == 0)
            {
                return BadRequest("UserId cannot be 0.");
            }


            if (await _permissionValidator.IsSuperAdmin(dto.UserId))
            {
                if (dto.UserId != userId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });
                }
                await _service.AddCoreSkill(dto, userId);
                return StatusCode(StatusCodes.Status201Created);
            }

            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.AddCoreSkill(dto, userId);
                return StatusCode(StatusCodes.Status201Created);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                if (dto.UserId != userId)
                {
                    return NotFound($"User {dto.UserId} not found or not accessible.");
                }

                await _service.AddCoreSkill(dto, userId);
                return StatusCode(StatusCodes.Status201Created);
            }
            

            return Forbid();
        }


        /// <summary>
        /// Update Core Skills by own User as well as Hr
        /// </summary>
        [HttpPut]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] CoreSkillsDto dto, CancellationToken cancellationToken = default)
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
                await _service.UpdateCoreSkill(dto, userId);
                return StatusCode(StatusCodes.Status200OK);
            }

           else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, cancellationToken);
                if (targetUser.CompanyId != companyId)
                    throw new ForbiddenException("You can only update core skill data of users for your own company.");

                await _service.UpdateCoreSkill(dto, userId);
                return Ok("Core skill updated successfully.");
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                if (dto.UserId != userId)
                {
                    AppLogger.Warn($"[CoreSkillController] Unauthorized update attempt. TokenUser={userId}, PayloadUser={dto.UserId}");
                    return Forbid("You are not allowed to update skills for another user.");
                }

                await _service.UpdateCoreSkill(dto, userId);
                return Ok("Core skill updated successfully.");
            }

            AppLogger.Warn($"[CoreSkillController] Forbidden update attempt by User={userId}");
            return Forbid("You do not have permission to update core skills.");
        }


        /// <summary>
        /// Delete Core Skills by User
        /// </summary>

        [HttpDelete]        
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int skillId, [FromQuery] string reasonText, CancellationToken cancellationToken = default)
        {
            if (skillId <= 0)
            {
                return BadRequest("Invalid skillId.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.DeleteCoreSkill(skillId, userId, reasonText, cancellationToken);
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                await _service.DeleteCoreSkill(skillId, userId, reasonText, cancellationToken);
            }
            
            return NoContent();
        }

        /// <summary>
        /// patch Core Skills status by HR
        /// </summary>


        [HttpPatch("status")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int skillId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (skillId <= 0)
            {
                return BadRequest("Invalid skillId.");
            }
            if (statusId <= 0)
            {
                return BadRequest("Invalid statusId.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.UpdateCoreSkillStatus(skillId, statusId, userId, cancellationToken);
            }
            
            return Ok();
        }
         
        /// <summary>
        /// Get Core Skills list for user's and  HR's 
        /// </summary>

        [HttpGet]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetCoreSkill([FromQuery] int? skillId, [FromQuery] int? targetUserId, [FromQuery] string? searchText, [FromQuery] int? pageNo =1 , int? pageSize = 10,  CancellationToken cancellationToken = default)
        {
            if (skillId.HasValue)
            {
                Guard.Positive(skillId.Value, nameof(skillId));
            }            

            var callerUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (callerUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");                
            }

            // HR flow → ManageCoreSkills
            if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ManageHr, cancellationToken))
            {
                var data = await _service.GetCoreSkillsAsync(
                    callerUserId, skillId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);

                return Ok(data);
            }
            
            else if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                // User cannot pass targetUserId
                if (targetUserId.HasValue && targetUserId.Value > 0)
                    return Forbid("You are not allowed to filter by targetUserId.");

                var data = await _service.GetCoreSkillsAsync(
                    callerUserId, skillId, null, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);

                return Ok(data);
            }

            return Forbid();
        }
    }
}
