using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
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

            var id = await _service.CreateEvent(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { EventId = id, Message = "Event created successfully" });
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
    }
}
