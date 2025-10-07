using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _service;
        private readonly CurrentUserAccessor _user;

        public EventsController(IEventService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost("create")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> CreateEvent([FromBody] EventDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                AppLogger.Warn($"[Controller] CreateEvent failed: dto was null. User={_user.UserIdInt()}");
                return BadRequest("Invalid event data");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn($"[Controller] Unauthorized CreateEvent attempt. Token invalid.");
                return Unauthorized("Invalid user information in token");
            }

            var id = await _service.CreateEvent(dto, userId, cancellationToken);
            AppLogger.Info($"[Controller] Event {id} created by User={userId}");

            return StatusCode(StatusCodes.Status201Created, new { EventId = id, Message = "Event created successfully" });
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn($"[Controller] Unauthorized UpdateEvent attempt for Event={id}");
                return Unauthorized("Invalid user information in token");
            }

            await _service.UpdateEvent(id, dto, userId, cancellationToken);
            AppLogger.Info($"[Controller] Event {id} updated by User={userId}");

            return Ok("Event updated successfully");
        }

        [HttpGet("get/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> GetEventById(int id, CancellationToken cancellationToken = default)
        {
            var ev = await _service.GetEventById(id, cancellationToken);

            if (ev == null)
            {
                AppLogger.Warn($"[Controller] Event {id} not found");
                return NotFound("Event not found");
            }

            AppLogger.Info($"[Controller] Event {id} retrieved successfully");
            return Ok(ev);
        }

        [HttpGet("get-all")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> GetAllEvents(
        [FromQuery] bool? isActive,
        [FromQuery] string? title,
        CancellationToken cancellationToken = default)
        {
            var events = await _service.GetAllEvents(isActive, title, cancellationToken);

            AppLogger.Info($"[Controller] Retrieved {events.Count()} events by User={_user.UserIdInt()}");
            return Ok(events);
        }


        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> DeleteEvent(int id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn($"[Controller] Unauthorized DeleteEvent attempt for Event={id}");
                return Unauthorized("Invalid user information in token");
            }

            await _service.DeleteEvent(id, userId, cancellationToken);
            AppLogger.Info($"[Controller] Event {id} deleted by User={userId}");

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

            var result = await _service.GetWhatsNewAsync(companyId, branchId, ct);

            if (result == null || !result.Any())
            {
                AppLogger.Info($"No 'What's New' events found for Company={companyId}, Branch={branchId}");
                return NotFound("No 'What's New' data available for this branch.");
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
