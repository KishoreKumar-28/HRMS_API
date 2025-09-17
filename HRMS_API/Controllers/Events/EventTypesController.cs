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
    public class EventTypesController : ControllerBase
    {
        private readonly IEventTypeService _service;
        private readonly CurrentUserAccessor _user;

        public EventTypesController(IEventTypeService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost("create")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> CreateEventType([FromBody] EventTypeDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                AppLogger.Warn($"[Controller] CreateEventType failed: dto was null. User={_user.UserIdInt()}");
                return BadRequest("Invalid event type data");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn($"[Controller] Unauthorized CreateEventType attempt. Token invalid.");
                return Unauthorized("Invalid user information in token");
            }

            var id = await _service.CreateEventType(dto, userId, cancellationToken);
            AppLogger.Info($"[Controller] EventType {id} created by User={userId}");

            return StatusCode(StatusCodes.Status201Created, new { EventTypeId = id, Message = "EventType created successfully" });
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> UpdateEventType(short id, [FromBody] EventTypeDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                AppLogger.Warn($"[Controller] UpdateEventType failed: dto was null. EventType={id}, User={_user.UserIdInt()}");
                return BadRequest("Invalid event type data");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn($"[Controller] Unauthorized UpdateEventType attempt for EventType={id}");
                return Unauthorized("Invalid user information in token");
            }

            await _service.UpdateEventType(id, dto, userId, cancellationToken);
            AppLogger.Info($"[Controller] EventType {id} updated by User={userId}");

            return Ok("EventType updated successfully");
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetEventTypeById(short id, CancellationToken cancellationToken = default)
        {
            var eventType = await _service.GetEventTypeById(id, cancellationToken);

            if (eventType == null)
            {
                AppLogger.Warn($"[Controller] EventType {id} not found");
                return NotFound("EventType not found");
            }

            AppLogger.Info($"[Controller] EventType {id} retrieved successfully");
            return Ok(eventType);
        }

        [HttpGet("get-all/{companyId}")]
        public async Task<IActionResult> GetAllEventTypes(Guid companyId, CancellationToken cancellationToken = default)
        {
            var eventTypes = await _service.GetAllEventTypes(companyId, cancellationToken);

            AppLogger.Info($"[Controller] Retrieved {eventTypes.Count()} EventTypes for Company={companyId} by User={_user.UserIdInt()}");
            return Ok(eventTypes);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> DeleteEventType(short id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn($"[Controller] Unauthorized DeleteEventType attempt for EventType={id}");
                return Unauthorized("Invalid user information in token");
            }

            await _service.DeleteEventType(id, userId, cancellationToken);
            AppLogger.Info($"[Controller] EventType {id} deleted by User={userId}");

            return Ok("EventType deleted successfully");
        }
    }
}
