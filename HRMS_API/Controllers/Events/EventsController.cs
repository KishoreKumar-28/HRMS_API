using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers
{
    /// <summary>
    /// Handles operations related to events, including creating, updating, retrieving, and deleting events.
    /// </summary>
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

        /// <summary>
        /// Creates a new event.
        /// </summary>
        /// <param name="dto">The event data transfer object (DTO) containing the event details.</param>
        /// <param name="cancellationToken">Cancellation token to manage request cancellation.</param>
        /// <returns>Returns a status code indicating the result of the event creation.</returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateEvent([FromBody] CreateEventDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid event data");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Events.EventCreate))
                throw new SecurityException("You do not have permission to create events.");

            var eventIds = await _service.CreateEvent(dto, userId, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, new
            {
                EventIds = eventIds,
                Message = eventIds.Count == 1 ? "Event created successfully" : $"{eventIds.Count} events created successfully"
            });
        }

        /// <summary>
        /// Updates an existing event.
        /// </summary>
        /// <param name="id">The ID of the event to update.</param>
        /// <param name="dto">The event data transfer object (DTO) containing the updated event details.</param>
        /// <param name="cancellationToken">Cancellation token to manage request cancellation.</param>
        /// <returns>Returns a status code indicating the result of the event update.</returns>
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] UpdateEventDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid event data");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Events.EventUpdate))
                throw new SecurityException("You do not have permission to update events.");

            await _service.UpdateEvent(id, dto, userId, cancellationToken);
            return Ok("Event updated successfully");
        }

        /// <summary>
        /// Retrieves an event by its ID.
        /// </summary>
        /// <param name="id">The ID of the event to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token to manage request cancellation.</param>
        /// <returns>Returns the event details or a 404 if the event is not found.</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetEventById(int id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Events.EventView))
                throw new SecurityException("You do not have permission to view events.");

            var ev = await _service.GetEventById(id, cancellationToken);
            if (ev == null) return NotFound("Event not found");

            return Ok(ev);
        }

        /// <summary>
        /// Retrieves a list of all events, with optional filters for activity status and title.
        /// </summary>
        /// <param name="isActive">Optional filter to include only active events.</param>
        /// <param name="title">Optional filter to search for events by title.</param>
        /// <param name="cancellationToken">Cancellation token to manage request cancellation.</param>
        /// <returns>Returns a list of events that match the given criteria.</returns>
        [HttpGet("get-all")]
        [Authorize]
        public async Task<IActionResult> GetAllEvents([FromQuery] bool? isActive, [FromQuery] string? title, CancellationToken cancellationToken = default)
        {
            // Assuming the current user's ID is fetched from the authenticated context
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Events.EventView))
                return Forbid("You do not have permission to view events.");

            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Events.EventView))
                return Forbid("You do not have permission to view events.");

            // Fetch events based on user ID, active status, and title.
            var events = await _service.GetAllEvents(isActive, userId, title, cancellationToken);

            return Ok(events);
        }


        /// <summary>
        /// Deletes an event by its ID.
        /// </summary>
        /// <param name="id">The ID of the event to delete.</param>
        /// <param name="cancellationToken">Cancellation token to manage request cancellation.</param>
        /// <returns>Returns a status code indicating the result of the event deletion.</returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteEvent(int id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Events.EventDelete))
                throw new SecurityException("You do not have permission to delete events.");

            await _service.DeleteEvent(id, userId, cancellationToken);
            return Ok("Event deleted successfully");
        }

        /// <summary>
        /// Retrieves a list of 'What's New' events for a specific company and branch, based on the token information.
        /// </summary>
        /// <param name="ct">Cancellation token to manage request cancellation.</param>
        /// <returns>Returns a list of 'What's New' events.</returns>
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

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Events.EventView, ct))
                throw new SecurityException("You do not have permission to view events.");

            var result = await _service.GetWhatsNewAsync(companyId, branchId, userId, ct);

            if (result == null || !result.Any())
            {
                AppLogger.Info($"No 'What's New' events found for Company={companyId}, Branch={branchId}");
                return Ok(Array.Empty<WhatsNewDto>());
            }

            return Ok(result);
        }

        /// <summary>
        /// Retrieves the details of a specific 'What's New' event for a user and section.
        /// </summary>
        /// <param name="companyId">The company ID associated with the event.</param>
        /// <param name="userId">The user ID requesting the event details.</param>
        /// <param name="section">The section of the event details to retrieve.</param>
        /// <param name="ct">Cancellation token to manage request cancellation.</param>
        /// <returns>Returns the details of the specified 'What's New' event.</returns>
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
                AppLogger.Warn($"[Controller] Unauthorized GetWhatsNewDetail attempt for User={userId}");
                return Unauthorized("Invalid user information in token");
            }

            var result = await _service.GetWhatsNewByUserAsync(userId, section, companyId, ct);

            if (result == null)
                return NotFound($"No event found for UserId {userId} in section {section}");

            return Ok(result);
        }

        /// <summary>
        /// Retrieves a detailed leave report (Casual, Sick, Comp Off) for a user.
        /// </summary>
        /// <param name="userId">The user ID to retrieve the leave report for.</param>
        /// <param name="ct">Cancellation token to manage request cancellation.</param>
        /// <returns>Returns the leave report for the specified user.</returns>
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

                if (!await _user.HasPermissionAsync(userId, PermissionConstants.Events.EventViewOwn, ct))
                    throw new SecurityException("You do not have permission to view your own leave report.");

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
