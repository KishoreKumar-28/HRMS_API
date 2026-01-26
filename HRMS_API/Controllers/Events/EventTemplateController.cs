using HRMS_Application.Interfaces.Event;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Events
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class EventTemplateController : ControllerBase
    {
        private readonly IEventTemplateService _service;
        private readonly CurrentUserAccessor _user;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly PermissionSettings _options;

        public EventTemplateController(IEventTemplateService service, CurrentUserAccessor user, IUserPermissionValidator permissionValidator, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _permissionValidator = permissionValidator;
            _options = options.Value;
        }

        /// <summary>
        /// Creates a new event template.
        /// </summary>
        /// <param name="dto">The event template data to be created.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns HTTP 201 (Created) when successful, 
        /// or HTTP 401/403 when unauthorized.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateEventTemplate([FromBody] EventTemplateDto dto, CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (tokenUserId <= 0 || companyId == Guid.Empty)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(tokenUserId, PermissionConstants.EventTemplates.EventTemplateCreate))
                throw new SecurityException("You do not have permission to create event templates.");

            dto.CompanyId = companyId;
            dto.CreatedBy = tokenUserId;

            var templateId = await _service.AddEventTemplateAsync(dto, ct);

            return StatusCode(StatusCodes.Status201Created, new
            {
                Message = "Event Template created successfully.",
                TemplateId = templateId
            });
        }

        /// <summary>
        /// Updates an existing event template.
        /// </summary>
        /// <param name="dto">The updated event template data.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns HTTP 200 (OK) when successful, 
        /// or HTTP 401/403 when unauthorized.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateEventTemplate([FromBody] EventTemplateDto dto, CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (tokenUserId <= 0 || companyId == Guid.Empty)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(tokenUserId, PermissionConstants.EventTemplates.EventTemplateUpdate))
                throw new SecurityException("You do not have permission to update event templates.");

            await _service.UpdateEventTemplateAsync(dto, ct);

            return Ok(new { Message = "Event Template updated successfully." });
        }

        /// <summary>
        /// Retrieves event templates.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetEventTemplates(
            [FromQuery] Guid companyId,
            [FromQuery] short eventsOptionId,
            [FromQuery] int? templateId,
            CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();

            if (!await _user.HasPermissionAsync(tokenUserId, PermissionConstants.EventTemplates.EventTemplateView))
                throw new SecurityException("You do not have permission to view event templates.");

            var result = await _service.GetEventTemplatesAsync(companyId, eventsOptionId, templateId, ct);

            if (templateId.HasValue && !result.Any())
                return NotFound("EventTemplate not found.");

            AppLogger.Info($"[Controller] Retrieved EventTemplates for OptionId={eventsOptionId}, Company={companyId}");
            return Ok(result);
        }

        /// <summary>
        /// Deletes an existing Event Template.
        /// </summary>
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteEventTemplate(
            [FromQuery] Guid companyId,
            int id,
            [FromQuery] int userId,
            CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            var tokenCompanyId = _user.CompanyId();

            if (userId <= 0 || userId != tokenUserId)
            {
                AppLogger.Warn($"Unauthorized DeleteEventTemplate attempt for Id={id}");
                return Unauthorized("Invalid user information in token.");
            }

            if (tokenCompanyId == Guid.Empty)
            {
                return Unauthorized("Invalid CompanyId in token.");
            }

            if (!await _user.HasPermissionAsync(tokenUserId, PermissionConstants.EventTemplates.EventTemplateDelete))
                throw new SecurityException("You do not have permission to delete event templates.");

            await _service.DeleteEventTemplateAsync(tokenCompanyId, id, tokenUserId, ct);
            AppLogger.Info($"EventTemplate {id} deleted by User={tokenUserId}");

            return Ok(new { Message = "EventTemplate deleted successfully." });
        }
    }
}
