using HRMS_Application.Interfaces.Event;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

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

        public EventTemplateController(IEventTemplateService service, CurrentUserAccessor user, IUserPermissionValidator permissionValidator,IOptions<PermissionSettings> options)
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
        /// <remarks>
        /// This endpoint allows a user (must be SuperAdmin or self) to create a new Event Template.
        /// If the logged-in user is not a SuperAdmin, they can only create templates for themselves.
        /// </remarks>
        /// <response code="201">Event template created successfully.</response>
        /// <response code="401">Invalid user token or unauthorized access.</response>
        /// <response code="403">User does not have permission to create the template.</response>

        [HttpPost("create")]
        public async Task<IActionResult> CreateEventTemplate([FromBody] EventTemplateDto dto, CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (tokenUserId <= 0 || companyId == Guid.Empty)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (dto.CreatedBy <= 0 || dto.CreatedBy != tokenUserId)
            {
                AppLogger.Warn("Unauthorized CreateEventTemplate attempt. Token invalid.");
                return Unauthorized("Invalid user information in token.");
            }

            bool isAdmin = await _user.HasPermissionAsync(tokenUserId, _options.EventTemplate.ManageAdmin);

            bool isHrManager = await _user.HasPermissionAsync(tokenUserId, _options.EventTemplate.ManageHr);

            if (!isAdmin && !isHrManager)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    Message = "You do not have permission to create an event template. Only Admin and HR Manager are allowed."
                });
            }

            dto.CompanyId = companyId;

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
        /// <remarks>
        /// Only the creator or a SuperAdmin can update an event template.
        /// If a user is not a SuperAdmin, they can only update templates they created.
        /// </remarks>
        /// <response code="200">Event template updated successfully.</response>
        /// <response code="401">Invalid user token or unauthorized access.</response>
        /// <response code="403">User does not have permission to update the template.</response>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateEventTemplate([FromBody] EventTemplateDto dto, CancellationToken ct = default)
        {
            var tokenUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (tokenUserId <= 0 || companyId == Guid.Empty)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (dto.CreatedBy <= 0 || dto.CreatedBy != tokenUserId)
            {
                AppLogger.Warn($"Unauthorized UpdateEventTemplate attempt for Id={dto.TemplateId}");
                return Unauthorized("Invalid user information in token.");
            }

            bool isAdmin = await _user.HasPermissionAsync(tokenUserId, _options.EventTemplate.ManageAdmin);
            bool isHrManager = await _user.HasPermissionAsync(tokenUserId, _options.EventTemplate.ManageHr);

            if (!isAdmin && !isHrManager)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    Message = "You do not have permission to update an event template. Only Admin and HR Manager are allowed."
                });
            }

            await _service.UpdateEventTemplateAsync(dto, ct);

            return Ok(new { Message = "Event Template updated successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetEventTemplates(
            [FromQuery] Guid companyId,
            [FromQuery] short eventsOptionId,
            [FromQuery] int? templateId,
            CancellationToken ct = default)
        {           
            
            var result = await _service.GetEventTemplatesAsync(companyId, eventsOptionId, templateId, ct);

            if (templateId.HasValue && !result.Any())
                return NotFound("EventTemplate not found.");

            AppLogger.Info($"[Controller] Retrieved EventTemplates for OptionId={eventsOptionId}, Company={companyId}");
            return Ok(result);
        }


        /// <summary>
        /// Deletes an existing Event Template.
        /// </summary>
        /// <param name="companyId">The company ID associated with the event template.</param>
        /// <param name="id">The unique ID of the event template to delete.</param>
        /// <param name="userId">The ID of the user performing the delete action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// Returns HTTP 200 (OK) if deleted successfully, 
        /// 403 (Forbidden) if the user is not a SuperAdmin,
        /// or 401 (Unauthorized) if the token does not match.
        /// </returns>
        /// <remarks>
        /// This endpoint is **restricted to SuperAdmin users only**.
        /// Any non-SuperAdmin attempting to delete an event template will receive a 403 Forbidden response.
        /// </remarks>
        /// <response code="200">Event template deleted successfully.</response>
        /// <response code="403">User is not authorized to delete event templates.</response>
        /// <response code="401">Invalid user token or token mismatch.</response>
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

            bool isAdmin = await _user.HasPermissionAsync(tokenUserId, _options.EventTemplate.ManageAdmin);
            bool isHrManager = await _user.HasPermissionAsync(tokenUserId, _options.EventTemplate.ManageHr);

            if (!isAdmin && !isHrManager)
            {
                AppLogger.Warn($"Access denied — User {tokenUserId} attempted to delete EventTemplate {id} without proper rights.");
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    Message = "You do not have permission to delete an event template. Only Admin and HR Manager are allowed."
                });
            }

            companyId = tokenCompanyId;

            await _service.DeleteEventTemplateAsync(companyId, id, userId, ct);
            AppLogger.Info($"EventTemplate {id} deleted by User={userId}");

            return Ok(new { Message = "EventTemplate deleted successfully." });
        }
    }
}
