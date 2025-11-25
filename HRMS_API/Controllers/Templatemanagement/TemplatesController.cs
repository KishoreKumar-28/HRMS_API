using HRMS_Application.Interfaces.Template;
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
    /// Controller for managing templates.
    /// </summary>
    [ApiController]
    [Route("api/templates/masters")]
    public sealed class TemplatesController : ControllerBase
    {
        private readonly ITemplateService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="TemplatesController"/> class.
        /// </summary>
        /// <param name="svc">The template service.</param>
        /// <param name="me">The current user accessor.</param>
        /// <param name="permissions">The permission settings.</param>
        public TemplatesController(ITemplateService svc, CurrentUserAccessor me, IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Retrieves a template by ID or lists templates based on filters.
        /// </summary>
        /// <param name="id">The template ID (optional).</param>
        /// <param name="templateTypeId">The template type ID (optional).</param>
        /// <param name="isActive">The active status filter (optional).</param>
        /// <param name="q">The search query (optional).</param>
        /// <param name="companyId"></param>
        /// <param name="branchId"></param>
        /// <param name="page">The page number (default is 1).</param>
        /// <param name="pageSize">The page size (default is 20).</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The action result containing the template(s).</returns>
        [HttpGet]
        public async Task<IActionResult> GetOrList(
                 [FromQuery] int? id,
                 [FromQuery] int? templateTypeId,
                 [FromQuery] bool? isActive,
                 [FromQuery] string? q,
                 [FromQuery] Guid? companyId,
                 [FromQuery] short? branchId,
                 [FromQuery] int page = 1,
                 [FromQuery] int pageSize = 20,
                 CancellationToken ct = default)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view templates.");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _svc.GetAsync(id.Value, ct);
                if (dto is null) return NotFound();
                return Ok(dto);
            }

            bool isSuperAdmin = _me.IsSuperAdmin();
            Guid userCompanyId = _me.CompanyId();
            short? userBranchId = (short)_me.BranchId();

            // Non-superadmin CANNOT override company/branch filters
            if (!isSuperAdmin)
            {
                companyId = userCompanyId;
                branchId = userBranchId;
            }

            var result = await _svc.PagedListAsync(
                templateTypeId,
                isActive,
                q,
                page,
                pageSize,
                isSuperAdmin,
                companyId ?? userCompanyId,
                branchId,
                ct);

            return Ok(result);
        }

        /// <summary>
        /// Creates a new template.
        /// </summary>
        /// <param name="dto">The data transfer object containing template details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The action result containing the created template.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TemplateCreateDto dto, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ManageMasters, ct))
                throw new SecurityException("You do not have permission to create templates.");

            RequireUserId(out var uid);
            ValidateCreate(dto, _me.IsSuperAdmin());

            // Determine company/branch depending on role
            var isSuperAdmin = _me.IsSuperAdmin();
            var userCompanyId = _me.CompanyId();
            var userBranchId = (short)_me.BranchId();

            var reason = "create template";
            AppLogger.Info($"[Controller] Creating Template {dto.Name} by User={uid}, IsSuperAdmin={isSuperAdmin}");

            var result = await _svc.CreateAsync(dto, uid, isSuperAdmin, userCompanyId, userBranchId, reason, ct);
            return Ok(result);
        }

        /// <summary>
        /// Updates an existing template.
        /// </summary>
        /// <param name="dto">The data transfer object containing updated template details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The action result containing the updated template.</returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] TemplateUpdateDto dto, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ManageMasters, ct))
                throw new SecurityException("You do not have permission to update templates.");

            if (dto.TemplateId <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(dto.Reason);

            ValidateUpdate(dto, _me.IsSuperAdmin());

            var isSuperAdmin = _me.IsSuperAdmin();
            var userCompanyId = _me.CompanyId();
            var userBranchId = (short)_me.BranchId();

            AppLogger.Info($"[Controller] Updating Template {dto.TemplateId} by User={uid}, IsSuperAdmin={isSuperAdmin}, Reason={r}");

            return Ok(await _svc.UpdateAsync(dto.TemplateId, dto, uid, isSuperAdmin, userCompanyId, userBranchId, r, ct));
        }

        /// <summary>
        /// Activates or deactivates a template.
        /// </summary>
        /// <param name="id">The ID of the template to activate or deactivate.</param>
        /// <param name="active">The activation status to set (true for activate, false for deactivate).</param>
        /// <param name="reason">The reason for the activation or deactivation, provided in the "X-Reason" header.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A no-content result indicating the operation was successful.</returns>
        [HttpPost("{id:int}/activate")]
        public async Task<IActionResult> Activate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ManageMasters, ct))
                throw new SecurityException("You do not have permission to activate/deactivate templates.");

            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Activating Template={id}, Active={active}, By User={uid}");
            await _svc.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes a template.
        /// </summary>
        /// <param name="id">The ID of the template to delete.</param>
        /// <param name="reason">The reason for deletion, provided in the "X-Reason" header.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A no-content result indicating the operation was successful.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Template.ManageMasters, ct))
                throw new SecurityException("You do not have permission to delete templates.");

            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting Template={id}, By User={uid}, Reason={r}");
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
        /// Validates template creation data.
        /// </summary>
        /// <param name="dto">Template creation DTO.</param>
        /// <param name="isSuperAdmin">Indicates if the user is a super admin.</param>
        /// <exception cref="ArgumentNullException">Thrown if DTO is null.</exception>
        /// <exception cref="ArgumentException">Thrown if required fields are missing or invalid.</exception>
        private static void ValidateCreate(TemplateCreateDto dto, bool isSuperAdmin)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            if (dto.TemplateTypeId <= 0) throw new ArgumentException("TemplateTypeId is required.");
            if (string.IsNullOrWhiteSpace(dto.Name)) throw new ArgumentException("Name is required.");
            if (string.IsNullOrWhiteSpace(dto.TemplateUrl)) throw new ArgumentException("TemplateUrl is required.");
            if (dto.Name.Length > 255) throw new ArgumentException("Name max length is 255.");

            if (isSuperAdmin)
            {
                if (!dto.CompanyId.HasValue) throw new ArgumentException("CompanyId required for Super Admin when creating template.");
            }
        }

        /// <summary>
        /// Validates template update data.
        /// </summary>
        /// <param name="dto">Template update DTO.</param>
        /// <param name="isSuperAdmin">Indicates if the user is a super admin.</param>
        /// <exception cref="ArgumentNullException">Thrown if DTO is null.</exception>
        /// <exception cref="ArgumentException">Thrown if required fields are missing or invalid.</exception>
        private static void ValidateUpdate(TemplateUpdateDto dto, bool isSuperAdmin)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            ValidateCreate(new TemplateCreateDto(dto.TemplateTypeId, dto.Name, dto.TemplateUrl, dto.CompanyId, dto.BranchId, dto.IsActive), isSuperAdmin);
        }
    }
}
