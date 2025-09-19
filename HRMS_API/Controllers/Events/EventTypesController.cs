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
                return BadRequest("Invalid event type data");

            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            var id = await _service.CreateEventType(dto, userId, companyId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { EventTypeId = id, Message = "EventType created successfully" });
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> UpdateEventType(short id, [FromBody] EventTypeDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            await _service.UpdateEventType(id, dto, userId, companyId, cancellationToken);
            return Ok("EventType updated successfully");
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetEventTypeById(short id, CancellationToken cancellationToken = default)
        {
            var companyId = _user.CompanyId();

            var eventType = await _service.GetEventTypeById(id, companyId, cancellationToken);
            if (eventType == null)
                return NotFound("EventType not found");

            return Ok(eventType);
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllEventTypes(CancellationToken cancellationToken = default)
        {
            var companyId = _user.CompanyId();
            var eventTypes = await _service.GetAllEventTypes(companyId, cancellationToken);
            return Ok(eventTypes);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "HR,HR Manager")]
        public async Task<IActionResult> DeleteEventType(short id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            await _service.DeleteEventType(id, userId, companyId, cancellationToken);
            return Ok("EventType deleted successfully");
        }
    }
}
