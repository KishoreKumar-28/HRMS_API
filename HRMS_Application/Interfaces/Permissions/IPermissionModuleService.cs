using HRMS_Domain.Models.DTOs.Permission;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Permissions
{
    /// <summary>
    /// Service contract for managing Permission Module master operations.
    /// </summary>
    public interface IPermissionModuleService
    {
        /// <summary>
        /// Retrieves all permission modules.
        /// </summary>
        /// <param name="userId">User performing the action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of <see cref="PermissionModuleDto"/>.</returns>
        Task<IEnumerable<PermissionModuleDto>> GetAllAsync(int userId, CancellationToken ct);

        /// <summary>
        /// Retrieves a single permission module by ID.
        /// </summary>
        /// <param name="moduleId">Module ID.</param>
        /// <param name="userId">User performing the action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Matching <see cref="PermissionModuleDto"/> if found; otherwise null.</returns>
        Task<PermissionModuleDto?> GetByIdAsync(short moduleId, int userId, CancellationToken ct);

        /// <summary>
        /// Creates a new permission module.
        /// </summary>
        /// <param name="dto">Module create DTO.</param>
        /// <param name="userId">User performing action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Created <see cref="PermissionModuleDto"/>.</returns>
        Task<PermissionModuleDto> CreateAsync(PermissionModuleCreateDto dto, int userId, CancellationToken ct);

        /// <summary>
        /// Updates an existing permission module.
        /// </summary>
        /// <param name="dto">Update DTO.</param>
        /// <param name="userId">User performing action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Updated <see cref="PermissionModuleDto"/>.</returns>
        Task<PermissionModuleDto> UpdateAsync(PermissionModuleUpdateDto dto, int userId, CancellationToken ct);

        /// <summary>
        /// Deletes a permission module (soft delete).
        /// </summary>
        /// <param name="moduleId">Module ID.</param>
        /// <param name="userId">User performing action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if delete succeeded; otherwise false.</returns>
        Task<bool> DeleteAsync(short moduleId, int userId, CancellationToken ct);
    }
}
