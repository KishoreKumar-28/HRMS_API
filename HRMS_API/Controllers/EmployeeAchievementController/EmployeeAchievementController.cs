using HRMS_Application.Interfaces.EmployeeAchievementService;
using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeAchievementController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeAchievementController : ControllerBase
    {
        private readonly IEmployeeAchievementService _service;
        private readonly CurrentUserAccessor _user;

        public EmployeeAchievementController(IEmployeeAchievementService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost()]
        [Authorize(Roles = "BasicUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] EmployeeAchievementDto dto, CancellationToken cancellationToken = default)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            await _service.AddEmployeeAchievement(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        [Authorize(Roles = "BasicUser")]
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
            await _service.UpdateEmployeeAchievement(dto, userId, cancellationToken);
            return Ok();
        }

        [HttpGet]
        [Authorize(Roles = "BasicUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? achievementId = null, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var result = await _service.GetEmployeeAchievements(userId, achievementId, cancellationToken);
            return Ok(result);
        }

        [HttpDelete]
        [Authorize(Roles = "BasicUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int achievementId, CancellationToken cancellationToken = default)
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
            await _service.DeleteEmployeeAchievement(achievementId, userId, cancellationToken);
            return StatusCode(StatusCodes.Status204NoContent);
        }

        [HttpPatch("status")]
        [Authorize(Roles = "HR Manager")]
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
            await _service.UpdateEmployeeAchievement(achievementId, statusId, _user.UserIdInt(), cancellationToken);
            return Ok();
        }

        [Authorize(Roles = "HR Manager")]
        [HttpGet("by-status")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeAchievementByStatus([FromQuery] int statusId, [FromQuery] int? achievementId = null, CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
            {
                return BadRequest("Invalid statusId.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var result = await _service.GetEmployeeAchievementsByStatus(achievementId, statusId, userId, cancellationToken);
            return Ok(result);
        }
    }
}
