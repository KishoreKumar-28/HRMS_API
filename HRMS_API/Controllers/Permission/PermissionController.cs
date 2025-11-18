using System.Security;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.Permission
{
    /// <summary>
    /// Controller responsible for managing <b>Permissions</b> and <b>Role-Permission assignments</b>.
    /// 
    /// <para>
    /// <b>Permissions:</b><br/>
    /// - <c>permissions.view</c> → Allows viewing all permissions and role-permission mappings.<br/>
    /// - <c>permissions.manage</c> → Allows creating, updating, deleting permissions and assigning them to roles.<br/>
    /// </para>
    /// </summary>
    [Obsolete("This controller is deprecated and will be removed in future versions. Please use the new PermissionV2Controller instead.")]
    [ApiController]
    [Route("api/auth/permissions")]
    public sealed class PermissionController : ControllerBase
    {
        private readonly IPermissionService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionController"/> class.
        /// </summary>
        /// <param name="svc">Service responsible for permission-related operations.</param>
        /// <param name="me">Accessor for the current logged-in user.</param>
        /// <param name="permissions">Strongly-typed injected permission settings.</param>
        public PermissionController(
            IPermissionService svc,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Retrieves the list of all active permissions in the system.
        /// </summary>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>A list of <see cref="PermissionDto"/> objects.</returns>
        /// <response code="200">Returns the list of permissions.</response>
        /// <response code="403">If the user does not have <c>permissions.view</c>.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PermissionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PermissionDto>>> GetPermissions(CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to view system permissions.");

            AppLogger.Info($"[Permissions] Get list | User={uid}");

            var list = await _svc.GetPermissionsAsync(uid, ct);
            return Ok(list);
        }

        /// <summary>
        /// Creates a new permission in the system.
        /// </summary>
        /// <param name="dto">The details of the permission to create.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>The newly created <see cref="PermissionDto"/>.</returns>
        /// <response code="201">Permission successfully created.</response>
        /// <response code="400">If the input data is invalid.</response>
        /// <response code="403">If the user does not have <c>permissions.manage</c>.</response>
        [HttpPost]
        [ProducesResponseType(typeof(PermissionDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<PermissionDto>> Create([FromBody] PermissionCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to manage system permissions.");

            AppLogger.Info($"[Permissions] Create | User={uid}, Name={dto.PermissionName}");

            var result = await _svc.CreatePermissionAsync(dto, uid, ct);
            return CreatedAtAction(nameof(GetPermissions), new { id = result.PermissionId }, result);
        }

        /// <summary>
        /// Updates an existing permission.
        /// </summary>
        /// <param name="dto">The updated permission details.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>The updated <see cref="PermissionDto"/>.</returns>
        /// <response code="200">Permission successfully updated.</response>
        /// <response code="404">If the permission does not exist.</response>
        /// <response code="403">If the user does not have <c>permissions.manage</c>.</response>
        [HttpPut]
        [ProducesResponseType(typeof(PermissionDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<PermissionDto>> Update([FromBody] PermissionUpdateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to manage system permissions.");

            AppLogger.Info($"[Permissions] Update | User={uid}, Id={dto.PermissionId}");

            var result = await _svc.UpdatePermissionAsync(dto, uid, ct);
            return Ok(result);
        }

        /// <summary>
        /// Soft deletes a permission by its ID.
        /// Also removes its assignment from all roles.
        /// </summary>
        /// <param name="permissionId">The ID of the permission to delete.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>NoContent on success, or NotFound if not found.</returns>
        /// <response code="204">Permission successfully deleted.</response>
        /// <response code="404">Permission not found.</response>
        /// <response code="403">If the user does not have <c>permissions.manage</c>.</response>
        [HttpDelete("{permissionId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int permissionId, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to manage system permissions.");

            AppLogger.Info($"[Permissions] Delete | User={uid}, Id={permissionId}");

            var ok = await _svc.DeletePermissionAsync(permissionId, uid, ct);
            return ok ? NoContent() : NotFound();
        }

        /// <summary>
        /// Retrieves all permissions assigned to a specific role.
        /// </summary>
        /// <param name="roleId">The ID of the role.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>A list of <see cref="RolePermissionDto"/> objects containing role-permission assignments.</returns>
        /// <response code="200">Returns the list of role permissions.</response>
        /// <response code="403">If the user does not have <c>permissions.view</c>.</response>
        [HttpGet("roles/{roleId}")]
        [ProducesResponseType(typeof(IEnumerable<RolePermissionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<RolePermissionDto>>> GetRolePermissions(int roleId, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to view role permissions.");

            AppLogger.Info($"[Permissions] GetRolePermissions | User={uid}, Role={roleId}");

            var list = await _svc.GetRolePermissionsAsync(uid, roleId, ct);
            return Ok(list);
        }

        /// <summary>
        /// Assigns one or more permissions to a role.
        /// </summary>
        /// <param name="dto">The role ID and permission IDs to assign.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>HTTP 200 on success.</returns>
        /// <response code="200">Permissions successfully assigned to the role.</response>
        /// <response code="403">If the user does not have <c>permissions.manage</c>.</response>
        [HttpPost("roles/assign")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> Assign([FromBody] RolePermissionAssignDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to manage role permissions.");

            AppLogger.Info($"[Permissions] Assign | User={uid}, Role={dto.RoleId}, Count={dto.PermissionIds.Count}");

            await _svc.AssignPermissionsToRoleAsync(dto, uid, ct);
            return Ok();
        }
    }
}
