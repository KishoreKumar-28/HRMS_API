using System.Security;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Permission;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.Permission
{
    /// <summary>
    /// Controller for managing Permission Modules, Permissions, and Role-Permission assignments (V2).
    /// </summary>
    [ApiController]
    [Route("api/auth/permissions-v2")]
    public sealed class PermissionV2Controller : ControllerBase
    {
        private readonly IPermissionV2Service _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;
        /// <summary>  
        /// Initializes a new instance of the <see cref="PermissionV2Controller"/> class.  
        /// </summary>  
        /// <param name="svc">The service for managing permissions.</param>  
        /// <param name="me">The current user accessor.</param>  
        /// <param name="permissions">The permission settings.</param>  

        public PermissionV2Controller(
            IPermissionV2Service svc,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        #region ===== MODULES & ROLE MAPPINGS =====

        /// <summary>
        /// Retrieves all permission modules and their associated permissions.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ModulePermissionListDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ModulePermissionListDto>>> GetModulePermissionList(CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to view permission modules.");

            AppLogger.Info($"[PermissionsV2] GetModulePermissionList | User={uid}");
            var list = await _svc.GetModulePermissionListAsync(uid, ct);
            return Ok(list);
        }

        /// <summary>
        /// Retrieves all roles and their assigned permissions grouped by module.
        /// Only Super Admins can query any company; others are restricted to their own company.
        /// </summary>
        /// <param name="companyId">The company ID to filter roles (required).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Modules with role-permission mappings filtered by company.</returns>
        [HttpGet("roles")]
        [ProducesResponseType(typeof(IEnumerable<ModuleRolePermissionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ModuleRolePermissionDto>>> GetModuleRolePermissions(
            [FromQuery] Guid companyId,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            // Permission check
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to view role-permission mappings.");

            // Access control
            bool isSuperAdmin = _me.IsSuperAdmin();
            var currentCompany = _me.CompanyId();

            if (!isSuperAdmin && companyId != currentCompany)
                throw new SecurityException("You are not authorized to view other company data.");

            AppLogger.Info($"[PermissionsV2] GetModuleRolePermissions | User={uid}, Company={companyId}");

            var result = await _svc.GetModuleRolePermissionsAsync(uid, companyId, ct);
            return Ok(result);
        }


        /// <summary>
        /// Bulk saves role-permission mappings across multiple modules.
        /// Each module is processed in its own transaction.
        /// </summary>
        [HttpPost("roles-assign")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> SaveModuleRolePermissions(
            [FromBody] IEnumerable<ModuleRolePermissionSaveDto> dtos,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to manage role-permission assignments.");

            if (dtos == null || !dtos.Any())
                return BadRequest("Module role-permission payload cannot be empty.");

            AppLogger.Info($"[PermissionsV2] Bulk SaveModuleRolePermissions | User={uid}, Modules={dtos.Count()}");

            var totalCount = await _svc.SaveMultipleModuleRolePermissionsAsync(dtos, uid, ct);

            return Ok(new
            {
                message = "Role-permission mappings saved successfully for all modules.",
                modulesProcessed = dtos.Count(),
                totalAssignments = totalCount
            });
        }


        #endregion

        #region ===== PERMISSIONS CRUD =====

        /// <summary>
        /// Retrieves paginated permissions with optional filters (search, module, status).
        /// </summary>
        [HttpGet("permissions")]
        [ProducesResponseType(typeof(IEnumerable<PermissionV2Dto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> GetPermissions(
            [FromQuery] string? search,
            [FromQuery] short? moduleId,
            [FromQuery] short? roleId,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to view permissions.");

            AppLogger.Info($"[PermissionsV2] GetPermissions | User={uid}, Search={search}");
            var (items, total) = await _svc.GetPermissionsPagedAsync(search, moduleId, roleId, isActive, page, pageSize, uid, ct);
            return Ok(new { total, items });
        }

        /// <summary>
        /// Retrieves a single permission by ID.
        /// </summary>
        [HttpGet("permissions/{id}")]
        [ProducesResponseType(typeof(PermissionV2Dto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PermissionV2Dto>> GetPermissionById(int id, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to view permissions.");

            var permission = await _svc.GetPermissionByIdAsync(id, uid, ct);
            return permission == null ? NotFound() : Ok(permission);
        }

        /// <summary>
        /// Creates a new permission linked to a module.
        /// </summary>
        [HttpPost("permissions")]
        [ProducesResponseType(typeof(PermissionV2Dto), StatusCodes.Status201Created)]
        public async Task<ActionResult<PermissionV2Dto>> CreatePermission([FromBody] PermissionV2CreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to manage permissions.");

            AppLogger.Info($"[PermissionsV2] CreatePermission | User={uid}, Name={dto.PermissionName}");
            var created = await _svc.CreatePermissionAsync(dto, uid, ct);
            return CreatedAtAction(nameof(GetPermissionById), new { id = created.PermissionId }, created);
        }

        /// <summary>
        /// Updates an existing permission.
        /// </summary>
        [HttpPut("permissions")]
        [ProducesResponseType(typeof(PermissionV2Dto), StatusCodes.Status200OK)]
        public async Task<ActionResult<PermissionV2Dto>> UpdatePermission([FromBody] PermissionV2UpdateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to update permissions.");

            AppLogger.Info($"[PermissionsV2] UpdatePermission | User={uid}, Id={dto.PermissionId}");
            var updated = await _svc.UpdatePermissionAsync(dto, uid, ct);
            return Ok(updated);
        }

        /// <summary>
        /// Deletes a permission by ID (soft delete).
        /// </summary>
        [HttpDelete("permissions/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePermission(int id, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to delete permissions.");

            AppLogger.Info($"[PermissionsV2] DeletePermission | User={uid}, Id={id}");
            var ok = await _svc.DeletePermissionAsync(id, uid, ct);
            return ok ? NoContent() : NotFound();
        }

        #endregion
    }
}
