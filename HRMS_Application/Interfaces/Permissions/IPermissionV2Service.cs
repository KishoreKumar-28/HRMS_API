using HRMS_Domain.Models.DTOs.Permission;

namespace HRMS_Application.Interfaces.Permissions
{
    /// <summary>
    /// Interface for Permission V2 business operations —
    /// manages Permission Modules, Permissions, and Role-Permission mappings.
    /// </summary>
    public interface IPermissionV2Service
    {
        /// <summary>
        /// Gets the list of module permissions available for a specific user.
        /// </summary>
        Task<IEnumerable<ModulePermissionListDto>> GetModulePermissionListAsync(int userId, CancellationToken ct);

        /// <summary>
        /// Retrieves module-role permission mappings for a given user and company.
        /// </summary>
        Task<IEnumerable<ModuleRolePermissionDto>> GetModuleRolePermissionsAsync(
            int userId, Guid companyId, CancellationToken ct);

        /// <summary>
        /// Saves multiple role-permission mappings for modules in a single transaction.
        /// </summary>
        Task<int> SaveMultipleModuleRolePermissionsAsync(
            IEnumerable<ModuleRolePermissionSaveDto> dtos, int userId, CancellationToken ct);

        /// <summary>
        /// Gets paginated permissions with optional filters.
        /// </summary>
        Task<(IEnumerable<PermissionV2Dto> items, int total)> GetPermissionsPagedAsync(
            string? search,
            short? moduleId,
            short? roleId,
            bool? isActive,
            int page,
            int pageSize,
            int userId,
            CancellationToken ct);

        /// <summary>
        /// Fetches a specific permission by its ID.
        /// </summary>
        Task<PermissionV2Dto?> GetPermissionByIdAsync(int id, int userId, CancellationToken ct);

        /// <summary>
        /// Creates a new permission record.
        /// </summary>
        Task<PermissionV2Dto> CreatePermissionAsync(PermissionV2CreateDto dto, int userId, CancellationToken ct);

        /// <summary>
        /// Updates an existing permission record.
        /// </summary>
        Task<PermissionV2Dto> UpdatePermissionAsync(PermissionV2UpdateDto dto, int userId, CancellationToken ct);

        /// <summary>
        /// Deletes a permission by its ID.
        /// </summary>
        Task<bool> DeletePermissionAsync(int permissionId, int userId, CancellationToken ct);
    }
}
