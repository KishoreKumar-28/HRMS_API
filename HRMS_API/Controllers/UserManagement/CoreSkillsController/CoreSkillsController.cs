using HRMS_Application.Interfaces.UserManagement.CoreSkillsService;
using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HRMS_API.Controllers.UserManagement.CoreSkillsController
{
    [Authorize]
    [Route("api/coreskills")]
    [ApiController]
    public class CoreSkillsController : ControllerBase
    {
        private readonly ICoreSkillsService _service;
        private readonly CurrentUserAccessor _user;
        public CoreSkillsController(ICoreSkillsService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Get Core Skills by Own User
        /// </summary>
        [HttpGet("user")]
        [Authorize(Policy = "create.own")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? skillId, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
    
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var skills = await _service.GetCoreSkills(userId, skillId, cancellationToken);
            if (skills == null || !skills.Any())
            {
                return NotFound("No core skills found.");
            }
            return Ok(skills);
        }


        /// <summary>
        /// Add CoreSkill by User
        /// </summary>

        [HttpPost("user")]
        [Authorize(Policy = "create.own")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddByUser([FromBody] CoreSkillsDto dto, CancellationToken cancellationToken = default)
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
            await _service.AddCoreSkill(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }
        
        /// <summary>
        /// Add CoreSkill by Hr
        /// </summary>

        [HttpPost("Hr")]
        [Authorize(Policy = "create.hr")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddByHr([FromBody] CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
           
            await _service.AddCoreSkill(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Update Core Skills by Own User
        /// </summary>

        [HttpPut("user")]
        [Authorize(Policy = "create.own")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] CoreSkillsDto dto, CancellationToken cancellationToken = default)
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
            await _service.UpdateCoreSkill(dto, userId, cancellationToken);
            return Ok();
        }

        /// <summary>
        /// Delete Core Skills by User
        /// </summary>

        [HttpDelete("user")]
        [Authorize(Policy = "create.own")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int skillId, CancellationToken cancellationToken = default)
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
            await _service.DeleteCoreSkill(skillId, userId, cancellationToken);
            return Ok();
        }

        /// <summary>
        /// patch Core Skills status by HR
        /// </summary>


        [HttpPatch("status")]
        [Authorize(Policy = "create.hr")]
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
            await _service.UpdateCoreSkillStatus(skillId, statusId, userId, cancellationToken);
            return Ok();
        }

        /// <summary>
        /// Get Core Skills list by status and user's by HR
        /// </summary>

        [HttpGet("by-status")]
        [Authorize(Policy = "create.hr")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetCoreSkillByStatus([FromQuery] int? skillId, [FromQuery] int? statusId, [FromQuery] int? userId, [FromQuery] int? pageNo =1 , int? pageSize = 10,  CancellationToken cancellationToken = default)
        {            
            var data = await _service.GetCoreSkillsByStatus(statusId, _user.UserIdInt(), skillId, userId, pageNo, pageSize);
            return Ok(data);
        }
    }
}
