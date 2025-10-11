using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public EventsController(IEventService service, CurrentUserAccessor user,
            IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateEvent([FromBody] EventDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid event data");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to create events.");

            var eventIds = await _service.CreateEvent(dto, userId, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, new
            {
                EventIds = eventIds,
                Message = eventIds.Count == 1 ? "Event created successfully" : $"{eventIds.Count} events created successfully"
            });
        }


        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid event data");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to update events.");

            await _service.UpdateEvent(id, dto, userId, cancellationToken);
            return Ok("Event updated successfully");
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetEventById(int id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ViewUsers, cancellationToken))
                throw new SecurityException("You do not have permission to view events.");

            var ev = await _service.GetEventById(id, cancellationToken);
            if (ev == null) return NotFound("Event not found");

            return Ok(ev);
        }

        [HttpGet("get-all")]
        [Authorize]
        public async Task<IActionResult> GetAllEvents([FromQuery] bool? isActive, [FromQuery] string? title, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            //if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageUsers, cancellationToken))
            //    throw new SecurityException("You do not have permission to view events.");

            var events = await _service.GetAllEvents(isActive, title, cancellationToken);
            return Ok(events);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteEvent(int id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to delete events.");

            await _service.DeleteEvent(id, userId, cancellationToken);
            return Ok("Event deleted successfully");
        }


        /// <summary>
        /// Get list of a WhatsNew event by Company and Branch from the token 
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetWhatsNew(CancellationToken ct)
        {
            var companyId = _user.CompanyId();

            if (companyId == Guid.Empty)
            {
                AppLogger.Warn($"[Controller] Unauthorized GetWhatsNew attempt for Company={companyId}");
                return Unauthorized("Invalid company information in token.");
            }

            var branchId = (short)_user.BranchId();

            if (branchId <= 0)
            {
                AppLogger.Warn("[Controller] Missing or invalid BranchId.");
                return BadRequest("BranchId is mandatory and must be greater than zero.");
            }

            var userId = _user.UserIdInt();


            var result = await _service.GetWhatsNewAsync(companyId, branchId, userId, ct);

            if (result == null || !result.Any())
            {
                AppLogger.Info($"No 'What's New' events found for Company={companyId}, Branch={branchId}");
                return Ok(Array.Empty<WhatsNewDto>());
            }

            return Ok(result);
        }


        /// <summary>
        /// Get detail of a specific WhatsNew event by UserId and Section
        /// </summary>
        [HttpGet("{companyId:guid}/{userId:int}/{section}")]
        public async Task<ActionResult<WhatsNewDto>> GetWhatsNewDetail(Guid companyId, int userId, string section, CancellationToken ct)
        {

            var TokenCompanyId = _user.CompanyId();

            if (companyId == Guid.Empty || companyId != TokenCompanyId)
            {
                AppLogger.Warn($"[Controller] Unauthorized GetWhatsNew attempt for Company={companyId}");
                return Unauthorized("Invalid company information in token");
            }

            var TokenUserId = _user.UserIdInt();
            if (userId <= 0 || userId != TokenUserId)
            {
                AppLogger.Warn($"[Controller] Unauthorized DeleteEvent attempt for Event={userId}");
                return Unauthorized("Invalid user information in token");
            }

            var result = await _service.GetWhatsNewByUserAsync(userId, section, companyId, ct);

            if (result == null)
                return NotFound($"No event found for UserId {userId} in section {section}");

            return Ok(result);
        }

        /// <summary>
        /// Get detailed leave report (Casual, Sick, Comp Off) for a user
        /// </summary>
        /// <param name="userId">The UserId of the employee</param>
        /// <param name="ct">Cancellation token</param>
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetEventsWhatsNewLeaveReport(int userId, CancellationToken ct)
        {
            try
            {
                var tokenUser = _user.UserIdInt();
                if (userId <= 0 || userId != tokenUser)
                {
                    AppLogger.Warn($"[Controller] Unauthorized GetEventsWhatsNewLeaveReport attempt for User={userId}");
                    return Unauthorized("Invalid user information in token");
                }
                var result = await _service.GetUserLeaveReportAsync(userId, ct);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
