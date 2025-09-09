using HRMS_Application.Interfaces.CoreSkillsService;
using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.CoreSkillsRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.CoreSkillsController
{
    [Authorize]
    [Route("api/[controller]")]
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

        [HttpGet]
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

        [HttpPost]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] CoreSkillsDto dto, CancellationToken cancellationToken = default)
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

        [HttpPut]
        [Authorize]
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

        [HttpDelete]
        [Authorize]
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

        [HttpPatch]
        [Authorize(Roles = "HR Manager")]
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

        [HttpGet("by-status")]
        [Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetCoreSkillByStatus([FromQuery] int? skillId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
            {
                return BadRequest("Invalid statusId.");
            }
            var data = await _service.GetCoreSkillByStatus(skillId, statusId, _user.UserIdInt(), cancellationToken);
            return Ok(data);
        }
    }
}
