using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Models.DTOs.Permission;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Permissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Permissions
{
    /// <summary>
    /// Handles business logic for Permission Module Master CRUD operations.
    /// </summary>
    public sealed class PermissionModuleService : IPermissionModuleService
    {
        private readonly IPermissionModuleRepository _repo;

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionModuleService"/> class.
        /// </summary>
        /// <param name="repo">The repository handling data operations for permission modules.</param>
        public PermissionModuleService(IPermissionModuleRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Retrieves all permission modules in the system.
        /// </summary>
        /// <param name="userId">The ID of the user performing the action.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>A collection of <see cref="PermissionModuleDto"/>.</returns>
        public async Task<IEnumerable<PermissionModuleDto>> GetAllAsync(int userId, CancellationToken ct)
        {
            AppLogger.Info($"[PermissionModules] GET ALL | User={userId}");

            var modules = await _repo.GetAllAsync(ct);
            return modules.Select(m => new PermissionModuleDto
            {
                ModuleId = m.ModuleId,
                ModuleName = m.ModuleName,
                Description = m.Description,
                IsActive = m.IsActive
            });
        }

        /// <summary>
        /// Retrieves a specific permission module by its ID.
        /// </summary>
        /// <param name="moduleId">The module ID.</param>
        /// <param name="userId">The user performing the action.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>The <see cref="PermissionModuleDto"/> if found; otherwise, null.</returns>
        public async Task<PermissionModuleDto?> GetByIdAsync(short moduleId, int userId, CancellationToken ct)
        {
            Guard.Positive(moduleId, nameof(moduleId));
            AppLogger.Info($"[PermissionModules] GET BY ID | User={userId}, Id={moduleId}");

            var entity = await _repo.GetByIdAsync(moduleId, ct);
            return entity == null
                ? null
                : new PermissionModuleDto
                {
                    ModuleId = entity.ModuleId,
                    ModuleName = entity.ModuleName,
                    Description = entity.Description,
                    IsActive = entity.IsActive
                };
        }

        /// <summary>
        /// Creates a new permission module.
        /// </summary>
        /// <param name="dto">The details of the permission module to create.</param>
        /// <param name="userId">The ID of the user performing the action.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>The newly created <see cref="PermissionModuleDto"/>.</returns>
        public async Task<PermissionModuleDto> CreateAsync(PermissionModuleCreateDto dto, int userId, CancellationToken ct)
        {
            Guard.NotEmpty(dto.ModuleName, nameof(dto.ModuleName), 150);
            AppLogger.Info($"[PermissionModules] CREATE | User={userId}, Name={dto.ModuleName}");

            var entity = new PermissionModule
            {
                ModuleName = dto.ModuleName.Trim(),
                Description = Guard.Normalize(dto.Description),
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repo.CreateAsync(entity, userId, ct);

            return new PermissionModuleDto
            {
                ModuleId = created.ModuleId,
                ModuleName = created.ModuleName,
                Description = created.Description,
                IsActive = created.IsActive
            };
        }

        /// <summary>
        /// Updates an existing permission module.
        /// </summary>
        /// <param name="dto">The updated module details.</param>
        /// <param name="userId">The user performing the action.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>The updated <see cref="PermissionModuleDto"/>.</returns>
        public async Task<PermissionModuleDto> UpdateAsync(PermissionModuleUpdateDto dto, int userId, CancellationToken ct)
        {
            Guard.Positive(dto.ModuleId, nameof(dto.ModuleId));
            Guard.NotEmpty(dto.ModuleName, nameof(dto.ModuleName), 150);
            AppLogger.Info($"[PermissionModules] UPDATE | User={userId}, Id={dto.ModuleId}");

            var entity = new PermissionModule
            {
                ModuleId = dto.ModuleId,
                ModuleName = dto.ModuleName.Trim(),
                Description = Guard.Normalize(dto.Description),
                IsActive = dto.IsActive,
                EditedBy = userId,
                EditedAt = DateTime.UtcNow
            };

            var updated = await _repo.UpdateAsync(entity, userId, ct);

            return new PermissionModuleDto
            {
                ModuleId = updated.ModuleId,
                ModuleName = updated.ModuleName,
                Description = updated.Description,
                IsActive = updated.IsActive
            };
        }

        /// <summary>
        /// Soft-deletes a permission module (marks as inactive).
        /// </summary>
        /// <param name="moduleId">The module ID to delete.</param>
        /// <param name="userId">The user performing the action.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns><c>true</c> if deleted successfully; otherwise <c>false</c>.</returns>
        public async Task<bool> DeleteAsync(short moduleId, int userId, CancellationToken ct)
        {
            Guard.Positive(moduleId, nameof(moduleId));
            AppLogger.Info($"[PermissionModules] DELETE | User={userId}, Id={moduleId}");
            return await _repo.DeleteAsync(moduleId, userId, ct);
        }
    }
}
