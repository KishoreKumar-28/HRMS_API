using HRMS_Application.Interfaces.UserManagement.EmployeeAchievementService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.UserManagement.EmployeeAchievementController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeAchievementController : ControllerBase
    {
        private readonly IEmployeeAchievementService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public EmployeeAchievementController(IEmployeeAchievementService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        /// <summary>
        /// Add EmployeeAchievements by own User as well as Hr
        /// </summary>
        [HttpPost]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] EmployeeAchievementDto dto, CancellationToken cancellationToken = default)
        {           
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId == userId)
                {
                    await _service.AddEmployeeAchievement(dto, userId);
                }
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                await _service.AddEmployeeAchievement(dto, userId);
            }


            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Update Employee Achievements by own User as well as Hr 
        /// </summary>

        [HttpPut]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] EmployeeAchievementDto dto, CancellationToken cancellationToken = default)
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

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId == userId)
                {
                    await _service.UpdateEmployeeAchievement(dto, userId);
                }
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                await _service.UpdateEmployeeAchievement(dto, userId);
            }
            return Ok();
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
