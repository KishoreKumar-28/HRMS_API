using HRMS_Domain.Models.DTOs.Permission;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Permissions
{
    /// <summary>
    /// Repository interface for managing Permission Modules, Permissions, and Role-Permission Mappings.
    /// Handles all database-level operations, including CRUD actions, 
    /// transactional saves, and audit-related persistence.
    /// </summary>
    public interface IPermissionV2Repository
    {
        #region ===== MODULES =====

        /// <summary>
        /// Retrieves all active permission modules from the database.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of permission modules.</returns>
        Task<List<PermissionModule>> GetPermissionModulesAsync(CancellationToken ct);

        #endregion

        #region ===== PERMISSIONS CRUD =====

        /// <summary>
        /// Retrieves a paginated list of permissions with optional filters such as search text, module, and active status.
        /// </summary>
        /// <param name="search">Optional search term for permission name or code.</param>
        /// <param name="moduleId">Optional filter by module ID.</param>
        /// <param name="isActive">Optional filter by active/inactive state.</param>
        /// <param name="page">Current page number for pagination.</param>
        /// <param name="pageSize">Number of records per page.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A tuple containing a list of permissions and the total count.</returns>
        Task<(List<Permission> items, int totalCount)> GetPermissionsPagedAsync(
            string? search,
            short? moduleId,
            short? roleId,
            bool? isActive,
            int page,
            int pageSize,
            CancellationToken ct);

        /// <summary>
        /// Fetches a specific permission by its unique ID.
        /// </summary>
        /// <param name="permissionId">Unique ID of the permission.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The permission entity if found; otherwise null.</returns>
        Task<Permission?> GetPermissionByIdAsync(int permissionId, CancellationToken ct);

        /// <summary>
        /// Creates a new permission entry in the database.
        /// </summary>
        /// <param name="entity">Permission entity to be created.</param>
        /// <param name="userId">User ID performing the operation (for audit).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The newly created permission entity.</returns>
        Task<Permission> CreatePermissionV2Async(Permission entity, int userId, CancellationToken ct);

        /// <summary>
        /// Updates an existing permission record in the database.
        /// </summary>
        /// <param name="entity">Updated permission entity.</param>
        /// <param name="userId">User ID performing the operation (for audit).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated permission entity.</returns>
        Task<Permission> UpdatePermissionV2Async(Permission entity, int userId, CancellationToken ct);

        /// <summary>
        /// Soft deletes (or marks inactive) a permission by its ID.
        /// </summary>
        /// <param name="permissionId">ID of the permission to delete.</param>
        /// <param name="userId">User ID performing the delete operation.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the operation succeeded; otherwise false.</returns>
        Task<bool> DeletePermissionV2Async(int permissionId, int userId, CancellationToken ct);

        #endregion

        #region ===== ROLE-PERMISSION ASSIGNMENTS =====

        /// <summary>
        /// Retrieves all roles for a given company.
        /// </summary>
        /// <param name="companyId">Company identifier.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of roles belonging to the specified company.</returns>
        Task<List<Role>> GetRolesByCompanyAsync(Guid companyId, CancellationToken ct);

        /// <summary>
        /// Fetches all existing role-permission mappings.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of all role-permission relationships.</returns>
        Task<List<RolePermission>> GetAllRolePermissionsAsync(CancellationToken ct);

        /// <summary>
        /// Saves or updates module-role permission mappings in a single transaction.
        /// </summary>
        /// <param name="dto">Role-permission mapping data.</param>
        /// <param name="userId">User ID performing the operation.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The number of records affected.</returns>
        Task<int> SaveModuleRolePermissionsAsync(ModuleRolePermissionSaveDto dto, int userId, CancellationToken ct);

        #endregion
    }
}
