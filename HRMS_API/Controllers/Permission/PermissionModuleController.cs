using System.Security;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Models.DTOs.Permission;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Validation;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Configuration;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.Permission
{
    /// <summary>
    /// Controller responsible for managing <b>Permission Modules</b> in the HRMS system.
    /// 
    /// <para>
    /// Provides APIs to <b>Create</b>, <b>Update</b>, <b>Delete</b>, and <b>View</b> permission modules.
    /// Each action is protected by the <c>attendance.manage</c> permission.
    /// </para>
    /// </summary>
    [ApiController]
    [Route("api/permission-modules")]
    public sealed class PermissionModuleController : ControllerBase
    {
        private readonly IPermissionModuleService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionModuleController"/> class.
        /// </summary>
        /// <param name="svc">Service responsible for module operations.</param>
        /// <param name="me">Accessor for current logged-in user context.</param>
        /// <param name="permissions"></param>
        public PermissionModuleController(IPermissionModuleService svc, CurrentUserAccessor me, IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Retrieves all active permission modules.
        /// </summary>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>A list of <see cref="PermissionModuleDto"/> objects.</returns>
        /// <response code="200">Returns all modules successfully.</response>
        /// <response code="403">If the user does not have permission to view modules.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PermissionModuleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PermissionModuleDto>>> GetAll(CancellationToken ct)
        {
            var uid = Guard.GetContextUserId(_me);

            // Permission Check
            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to view permission modules.");

            AppLogger.Info($"[PermissionModules] GET ALL | User={uid}");

            var result = await _svc.GetAllAsync(uid, ct);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a permission module by its unique ID.
        /// </summary>
        /// <param name="moduleId">The ID of the module to retrieve.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>The <see cref="PermissionModuleDto"/> if found, otherwise NotFound.</returns>
        /// <response code="200">Returns the requested module.</response>
        /// <response code="404">If the module does not exist.</response>
        /// <response code="403">If the user lacks manage permission.</response>
        [HttpGet("{moduleId}")]
        [ProducesResponseType(typeof(PermissionModuleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PermissionModuleDto>> GetById(short moduleId, CancellationToken ct)
        {
            var uid = Guard.GetContextUserId(_me);

            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to view module details.");

            AppLogger.Info($"[PermissionModules] GET BY ID | User={uid}, Module={moduleId}");

            var module = await _svc.GetByIdAsync(moduleId, uid, ct);
            if (module == null) return NotFound();

            return Ok(module);
        }

        /// <summary>
        /// Creates a new permission module in the system.
        /// </summary>
        /// <param name="dto">The data of the module to create.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>The created <see cref="PermissionModuleDto"/>.</returns>
        /// <response code="201">Module created successfully.</response>
        /// <response code="400">If the input data is invalid or name already exists.</response>
        /// <response code="403">If the user does not have manage permission.</response>
        [HttpPost]
        [ProducesResponseType(typeof(PermissionModuleDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<PermissionModuleDto>> Create([FromBody] PermissionModuleCreateDto dto, CancellationToken ct)
        {
            var uid = Guard.GetContextUserId(_me);

            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to create permission modules.");

            Guard.NotEmpty(dto.ModuleName, nameof(dto.ModuleName));

            AppLogger.Info($"[PermissionModules] CREATE | User={uid}, Name={dto.ModuleName}");

            var created = await _svc.CreateAsync(dto, uid, ct);
            return CreatedAtAction(nameof(GetById), new { moduleId = created.ModuleId }, created);
        }

        /// <summary>
        /// Updates an existing permission module.
        /// </summary>
        /// <param name="dto">The module details to update.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>The updated <see cref="PermissionModuleDto"/>.</returns>
        /// <response code="200">Module updated successfully.</response>
        /// <response code="400">If invalid data or duplicate module name.</response>
        /// <response code="403">If the user lacks manage permission.</response>
        [HttpPut]
        [ProducesResponseType(typeof(PermissionModuleDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<PermissionModuleDto>> Update([FromBody] PermissionModuleUpdateDto dto, CancellationToken ct)
        {
            var uid = Guard.GetContextUserId(_me);

            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to update permission modules.");

            Guard.Positive(dto.ModuleId, nameof(dto.ModuleId));
            Guard.NotEmpty(dto.ModuleName, nameof(dto.ModuleName));

            AppLogger.Info($"[PermissionModules] UPDATE | User={uid}, Id={dto.ModuleId}");

            var updated = await _svc.UpdateAsync(dto, uid, ct);
            return Ok(updated);
        }

        /// <summary>
        /// Deletes (soft deletes) a permission module by ID.
        /// </summary>
        /// <param name="moduleId">The ID of the module to delete.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns><see cref="NoContentResult"/> if deleted successfully, otherwise <see cref="NotFoundResult"/>.</returns>
        /// <response code="204">Module deleted successfully.</response>
        /// <response code="404">If the module was not found.</response>
        /// <response code="403">If the user lacks manage permission.</response>
        [HttpDelete("{moduleId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(short moduleId, CancellationToken ct)
        {
            var uid = Guard.GetContextUserId(_me);

            if (!await _me.HasPermissionAsync(uid, _permissions.PermissionsManagement.ManagePermissions, ct))
                throw new SecurityException("You do not have permission to delete permission modules.");

            AppLogger.Info($"[PermissionModules] DELETE | User={uid}, Id={moduleId}");

            var ok = await _svc.DeleteAsync(moduleId, uid, ct);
            if (!ok) return NotFound();

            return NoContent();
        }
    }
}
