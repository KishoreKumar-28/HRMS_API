using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security;

namespace HRMS_API.Controllers.Auth
{
    /// <summary>
    /// Controller responsible for managing <b>Permissions</b> and <b>Role-Permission assignments</b>.
    /// Provides endpoints for creating, updating, deleting permissions, 
    /// as well as assigning them to roles and retrieving assigned role permissions.
    /// </summary>
    [ApiController]
    [Route("api/auth/permissions")]
    public sealed class PermissionController : ControllerBase
    {
        private readonly IPermissionService _svc;
        private readonly CurrentUserAccessor _me;

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionController"/> class.
        /// </summary>
        /// <param name="svc">The permission service.</param>
        /// <param name="me">The accessor for the current logged-in user.</param>
        public PermissionController(IPermissionService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>
        /// Retrieves the list of all active permissions in the system.
        /// </summary>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>A list of <see cref="PermissionDto"/> objects.</returns>
        /// <response code="200">Returns the list of permissions.</response>
        /// <response code="401">If the user is not authorized.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PermissionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PermissionDto>>> GetPermissions(CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, "permissions.view", ct))
                throw new SecurityException("You do not have permissions to view.");

            var list = await _svc.GetPermissionsAsync(userId, ct);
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
        /// <response code="401">If the user is not authorized.</response>
        [HttpPost]
        [ProducesResponseType(typeof(PermissionDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<PermissionDto>> Create([FromBody] PermissionCreateDto dto, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, "permissions.manage", ct))
                throw new SecurityException("You do not have permissions to manage.");

            var result = await _svc.CreatePermissionAsync(dto, userId, ct);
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
        /// <response code="401">If the user is not authorized.</response>
        [HttpPut]
        [ProducesResponseType(typeof(PermissionDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<PermissionDto>> Update([FromBody] PermissionUpdateDto dto, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, "permissions.manage", ct))
                throw new SecurityException("You do not have permissions to manage.");

            var result = await _svc.UpdatePermissionAsync(dto, userId, ct);
            return Ok(result);
        }

        /// <summary>
        /// Soft deletes a permission by its ID.
        /// Also removes its assignment from all roles (soft delete).
        /// </summary>
        /// <param name="permissionId">The ID of the permission to delete.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>NoContent on success, or NotFound if not found.</returns>
        /// <response code="204">Permission successfully deleted.</response>
        /// <response code="404">Permission not found.</response>
        /// <response code="401">If the user is not authorized.</response>
        [HttpDelete("{permissionId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int permissionId, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, "permissions.manage", ct))
                throw new SecurityException("You do not have permissions to manage.");

            var ok = await _svc.DeletePermissionAsync(permissionId, userId, ct);
            return ok ? NoContent() : NotFound();
        }

        /// <summary>
        /// Retrieves all permissions assigned to a specific role.
        /// </summary>
        /// <param name="roleId">The ID of the role.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>A list of <see cref="RolePermissionDto"/> containing role-permission assignments.</returns>
        /// <response code="200">Returns the list of permissions assigned to the role.</response>
        /// <response code="401">If the user is not authorized.</response>
        [HttpGet("roles/{roleId}")]
        [ProducesResponseType(typeof(IEnumerable<RolePermissionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<RolePermissionDto>>> GetRolePermissions(int roleId, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, "permissions.view", ct))
                throw new SecurityException("You do not have permissions to view.");

            var list = await _svc.GetRolePermissionsAsync(userId, roleId, ct);
            return Ok(list);
        }

        /// <summary>
        /// Assigns one or more permissions to a role.
        /// </summary>
        /// <param name="dto">The role ID and permission IDs to assign.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>HTTP 200 on success.</returns>
        /// <response code="200">Permissions successfully assigned to the role.</response>
        /// <response code="400">If the input data is invalid.</response>
        /// <response code="401">If the user is not authorized.</response>
        [HttpPost("roles/assign")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> Assign([FromBody] RolePermissionAssignDto dto, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, "permissions.manage", ct))
                throw new SecurityException("You do not have permissions to manage.");

            await _svc.AssignPermissionsToRoleAsync(dto, userId, ct);
            return Ok();
        }
    }
}
