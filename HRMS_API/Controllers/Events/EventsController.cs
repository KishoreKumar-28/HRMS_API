using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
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
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateEvent([FromBody] EventDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid event data");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            var id = await _service.CreateEvent(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { EventId = id, Message = "Event created successfully" });
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid event data");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            await _service.UpdateEvent(id, dto, userId, cancellationToken);
            return Ok("Event updated successfully");
        }

        [HttpGet("get/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEventById(int id, CancellationToken cancellationToken = default)
        {
            var ev = await _service.GetEventById(id, cancellationToken);
            return ev == null ? NotFound("Event not found") : Ok(ev);
        }

        [HttpGet("get-all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllEvents(CancellationToken cancellationToken = default)
        {
            var events = await _service.GetAllEvents(cancellationToken);
            return Ok(events);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteEvent(int id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token");

            await _service.DeleteEvent(id, userId, cancellationToken);
            return Ok("Event deleted successfully");
        }
    }
}
