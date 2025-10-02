using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Events
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class EventTemplateController : ControllerBase
    {
        private readonly IEventTemplateService _service;
        private readonly CurrentUserAccessor _user;

        public EventTemplateController(IEventTemplateService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateEventTemplate([FromBody] EventTemplateDto dto, CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            if (dto.CreatedBy <= 0 || dto.CreatedBy != tokenUserId)
            {
                AppLogger.Warn("[Controller] Unauthorized CreateEventTemplate attempt. Token invalid.");
                return Unauthorized("Invalid user information in token.");
            }

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty || dto.CompanyId != companyId)
            {
                return BadRequest("CompanyId not found or mismatched.");
            }

            var templateId = await _service.AddEventTemplateAsync(dto, ct);
            AppLogger.Info($"[Controller] EventTemplate {templateId} created by User={dto.CreatedBy}");

            return StatusCode(StatusCodes.Status201Created, new { Message = "EventTemplate created successfully", TemplateId = templateId });
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateEventTemplate([FromBody] EventTemplateDto dto, CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            if (dto.CreatedBy <= 0 || dto.CreatedBy != tokenUserId)
            {
                AppLogger.Warn($"[Controller] Unauthorized UpdateEventTemplate attempt for Id={dto.TemplateId}");
                return Unauthorized("Invalid user information in token.");
            }

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty || dto.CompanyId != companyId)
            {
                return BadRequest("CompanyId not found or mismatched.");
            }

            await _service.UpdateEventTemplateAsync(dto, ct);
            AppLogger.Info($"[Controller] EventTemplate {dto.TemplateId} updated by User={dto.CreatedBy}");

            return Ok(new { Message = "EventTemplate updated successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetEventTemplates(
            [FromQuery] short eventsOptionId,
            [FromQuery] int? templateId,
            CancellationToken ct = default)
        {           
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found in token.");
            }

            var result = await _service.GetEventTemplatesAsync(companyId, eventsOptionId, templateId, ct);

            if (templateId.HasValue && !result.Any())
                return NotFound("EventTemplate not found.");

            AppLogger.Info($"[Controller] Retrieved EventTemplates for OptionId={eventsOptionId}, Company={companyId}");
            return Ok(result);
        }

        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteEventTemplate(
            int id,
            [FromQuery] int userId,
            CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            if (userId <= 0 || userId != tokenUserId)
            {
                AppLogger.Warn($"[Controller] Unauthorized DeleteEventTemplate attempt for Id={id}");
                return Unauthorized("Invalid user information in token.");
            }

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found in token.");
            }

            await _service.DeleteEventTemplateAsync(companyId, id, userId, ct);
            AppLogger.Info($"[Controller] EventTemplate {id} deleted by User={userId}");

            return Ok(new { Message = "EventTemplate deleted successfully" });
        }
    }
}
