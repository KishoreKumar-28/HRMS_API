using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Permissions
{
    /// <summary>
    /// Repository contract for managing Permission Module master data.
    /// </summary>
    public interface IPermissionModuleRepository
    {
        /// <summary>
        /// Retrieves all active permission modules.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of <see cref="PermissionModule"/>.</returns>
        Task<List<PermissionModule>> GetAllAsync(CancellationToken ct);

        /// <summary>
        /// Retrieves a permission module by its ID.
        /// </summary>
        /// <param name="moduleId">The module identifier.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The matching <see cref="PermissionModule"/> if found; otherwise null.</returns>
        Task<PermissionModule?> GetByIdAsync(short moduleId, CancellationToken ct);

        /// <summary>
        /// Creates a new permission module.
        /// </summary>
        /// <param name="entity">The module entity to create.</param>
        /// <param name="userId">User performing the action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created <see cref="PermissionModule"/>.</returns>
        Task<PermissionModule> CreateAsync(PermissionModule entity, int userId, CancellationToken ct);

        /// <summary>
        /// Updates an existing permission module.
        /// </summary>
        /// <param name="entity">Updated entity.</param>
        /// <param name="userId">User performing the action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated <see cref="PermissionModule"/>.</returns>
        Task<PermissionModule> UpdateAsync(PermissionModule entity, int userId, CancellationToken ct);

        /// <summary>
        /// Soft deletes a permission module by marking it inactive.
        /// </summary>
        /// <param name="moduleId">Module identifier.</param>
        /// <param name="userId">User performing the action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        Task<bool> DeleteAsync(short moduleId, int userId, CancellationToken ct);
    }
}
