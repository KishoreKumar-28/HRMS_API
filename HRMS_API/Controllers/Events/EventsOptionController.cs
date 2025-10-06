using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Events
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EventsOptionController : ControllerBase
    {
        private readonly IEventsOptionService _service;
        private readonly CurrentUserAccessor _user;

        public EventsOptionController(IEventsOptionService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost("create")]        
        public async Task<IActionResult> CreateEventsOption([FromQuery] string eventOptionName, [FromQuery] int userId, CancellationToken ct = default)
        {
           
            var TokenuserId = _user.UserIdInt();
            if (userId <= 0 || userId != TokenuserId)
            {
                AppLogger.Warn("[Controller] Unauthorized CreateEventsOption attempt. Token invalid.");
                return Unauthorized("Invalid user information in token.");
            }

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found in token.");
            }
            if (string.IsNullOrWhiteSpace(eventOptionName))
            {
                return BadRequest("EventOptionName is required.");
            }
            await _service.AddEventsOptionAsync(companyId, eventOptionName, userId, ct);
            AppLogger.Info($"[Controller] EventsOption created by User={userId}");

            return StatusCode(StatusCodes.Status201Created, new { Message = "EventsOption created successfully" });
        }
        
        [HttpPut("update")]
        public async Task<IActionResult> UpdateEventsOption(
            short eventsOptionId,
            [FromQuery] string eventOptionName,
            [FromQuery] int userId,
            [FromQuery] string reason,
            CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            if (userId <= 0 || userId != tokenUserId)
            {
                AppLogger.Warn($"[Controller] Unauthorized UpdateEventsOption attempt for Id={eventsOptionId}");
                return Unauthorized("Invalid user information in token.");
            }
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found in token.");
            }

            await _service.UpdateEventsOptionAsync(eventsOptionId, eventOptionName, reason, companyId, userId, ct);
            AppLogger.Info($"[Controller] EventsOption {eventsOptionId} updated by User={userId}");

            return Ok(new { Message = "EventsOption updated successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetEventsOptions(            
            [FromQuery] short? eventsOptionId,
            CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();            
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found in token.");
            }
            var result = await _service.GetEventsOptionsAsync(companyId, eventsOptionId, ct);

            if (eventsOptionId.HasValue && !result.Any())
                return NotFound("EventsOption not found.");

            AppLogger.Info($"[Controller] Retrieved EventsOptions for Company={companyId}");
            return Ok(result);
        }
        
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteEventsOption(            
            [FromQuery]short eventsOptionId,
            [FromQuery] int userId,
            [FromQuery] string reason,
            CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            if (userId <= 0 || userId != tokenUserId)
            {
                AppLogger.Warn($"[Controller] Unauthorized DeleteEventsOption attempt for Id={eventsOptionId}");
                return Unauthorized("Invalid user information in token.");
            }

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found in token.");
            }

            await _service.DeleteEventsOptionAsync(companyId, eventsOptionId, userId, reason, ct);
            AppLogger.Info($"[Controller] EventsOption {eventsOptionId} deleted by User={userId}");

            return Ok(new { Message = "EventsOption deleted successfully" });
        }
    }
}
