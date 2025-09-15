using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _service;

        public EventsController(IEventService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] EventDto dto, [FromQuery] int userId)
        {
            var id = await _service.CreateEvent(dto, userId);
            return Ok(new { EventId = id, Message = "Event created successfully" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventDto dto, [FromQuery] int userId)
        {
            await _service.UpdateEvent(id, dto, userId);
            return Ok("Event updated successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(int id)
        {
            var ev = await _service.GetEventById(id);
            return ev == null ? NotFound("Event not found") : Ok(ev);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEvents()
        {
            var events = await _service.GetAllEvents();
            return Ok(events);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id, [FromQuery] int userId)
        {
            await _service.DeleteEvent(id, userId);
            return Ok("Event deleted successfully");
        }
    }
}
