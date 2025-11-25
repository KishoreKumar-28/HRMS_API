using HRMS_Application.Interfaces.TemplateType;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Template;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Templatemanagement
{
    /// <summary>
    /// API controller for template type management.
    /// </summary>
    [ApiController]
    [Route("api/templates/types")]
    public sealed class TemplateTypesController : ControllerBase
    {
        private readonly ITemplateTypeService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="TemplateTypesController"/> class.
        /// </summary>
        /// <param name="svc">Service for template type operations.</param>
        /// <param name="me">Accessor for current user information.</param>
        /// <param name="permissions">Permission settings.</param>
        public TemplateTypesController(ITemplateTypeService svc, CurrentUserAccessor me, IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Gets a template type by ID or lists all template types.
        /// </summary>
        /// <param name="id">Template type ID (optional).</param>
        /// <param name="isActive">Filter by active status (optional).</param>
        /// <param name="q">Search query (optional).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Template type or list of template types.</returns>
        [HttpGet]
        public async Task<IActionResult> GetOrList([FromQuery] int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ViewTypes, ct))
                throw new SecurityException("You do not have permission to view template types.");

            AppLogger.Info($"[Controller] GetOrList TemplateTypes called. Id={id}, IsActive={isActive}, Q={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _svc.GetAsync(id.Value, ct);
                if (dto is null) return NotFound();
                return Ok(dto);
            }

            return Ok(await _svc.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        /// <summary>
        /// Creates a new template type.
        /// </summary>
        /// <param name="dto">Template type creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Created template type.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TemplateTypeCreateDto dto, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ManageTypes, ct))
                throw new SecurityException("You do not have permission to create template types.");

            RequireUserId(out var uid);
            ValidateCreate(dto);
            var reason = "create template type";

            AppLogger.Info($"[Controller] Creating TemplateType {dto.Name} by User={uid}");
            var result = await _svc.CreateAsync(dto, uid, reason, ct);
            return Ok(result);
        }

        /// <summary>
        /// Updates an existing template type.
        /// </summary>
        /// <param name="id">Template type ID.</param>
        /// <param name="dto">Template type update data.</param>
        /// <param name="reason">Reason for update (from header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Updated template type.</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TemplateTypeUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ManageTypes, ct))
                throw new SecurityException("You do not have permission to update template types.");

            if (id <= 0) return BadRequest("id must be greater than zero.");
            ValidateUpdate(dto);
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Updating TemplateType {id} by User={uid}, Reason={r}");
            return Ok(await _svc.UpdateAsync(id, dto, uid, r, ct));
        }

        /// <summary>
        /// Activates or deactivates a template type.
        /// </summary>
        /// <param name="id">Template type ID.</param>
        /// <param name="active">Activation status.</param>
        /// <param name="reason">Reason for activation/deactivation (from header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        [HttpPost("{id:int}/activate")]
        public async Task<IActionResult> Activate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ManageTypes, ct))
                throw new SecurityException("You do not have permission to activate/deactivate template types.");

            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Activating TemplateType={id}, Active={active}, By User={uid}");
            await _svc.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes a template type.
        /// </summary>
        /// <param name="id">Template type ID.</param>
        /// <param name="reason">Reason for deletion (from header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ManageTypes, ct))
                throw new SecurityException("You do not have permission to delete template types.");

            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting TemplateType={id}, By User={uid}, Reason={r}");
            await _svc.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Ensures a valid reason is provided.
        /// </summary>
        /// <param name="reason">Reason string.</param>
        /// <returns>Trimmed reason string.</returns>
        /// <exception cref="ArgumentException">Thrown if reason is invalid.</exception>
        private static string RequireReason(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                throw new ArgumentException("X-Reason header is required (min 3 chars).");
            return reason.Trim();
        }

        /// <summary>
        /// Ensures a valid user ID is available.
        /// </summary>
        /// <param name="userId">Output user ID.</param>
        /// <exception cref="UnauthorizedAccessException">Thrown if user ID is invalid.</exception>
        private void RequireUserId(out int userId)
        {
            if (_me.User == null || string.IsNullOrEmpty(_me.UserId))
                throw new UnauthorizedAccessException("Invalid or expired user token.");
            if (!int.TryParse(_me.UserId, out userId) || userId <= 0)
                throw new UnauthorizedAccessException("Invalid user id in token.");
        }

        /// <summary>
        /// Validates template type creation data.
        /// </summary>
        /// <param name="dto">Template type creation DTO.</param>
        /// <exception cref="ArgumentNullException">Thrown if DTO is null.</exception>
        /// <exception cref="ArgumentException">Thrown if name is invalid.</exception>
        private static void ValidateCreate(TemplateTypeCreateDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            if (string.IsNullOrWhiteSpace(dto.Name)) throw new ArgumentException("Name is required.");
            if (dto.Name.Length > 255) throw new ArgumentException("Name max length is 255.");
        }

        /// <summary>
        /// Validates template type update data.
        /// </summary>
        /// <param name="dto">Template type update DTO.</param>
        /// <exception cref="ArgumentNullException">Thrown if DTO is null.</exception>
        /// <exception cref="ArgumentException">Thrown if name is invalid.</exception>
        private static void ValidateUpdate(TemplateTypeUpdateDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            ValidateCreate(new TemplateTypeCreateDto(dto.Name, dto.IsActive));
        }
    }
}
