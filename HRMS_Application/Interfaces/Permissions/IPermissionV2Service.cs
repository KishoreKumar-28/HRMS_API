using HRMS_Domain.Models.DTOs.Permission;

namespace HRMS_Application.Interfaces.Permissions
{
    /// <summary>
    /// Interface for Permission V2 business operations — 
    /// manages Permission Modules, Permissions, and Role-Permission mappings.
    /// </summary>
    public interface IPermissionV2Service
    {
        // ===== MODULE & ROLE-PERMISSIONS =====
        Task<IEnumerable<ModulePermissionListDto>> GetModulePermissionListAsync(int userId, CancellationToken ct);
        Task<IEnumerable<ModuleRolePermissionDto>> GetModuleRolePermissionsAsync(
            int userId, Guid companyId, CancellationToken ct);
        Task<int> SaveMultipleModuleRolePermissionsAsync(
                    IEnumerable<ModuleRolePermissionSaveDto> dtos, int userId, CancellationToken ct);
        // ===== PERMISSIONS CRUD =====
        Task<(IEnumerable<PermissionV2Dto> items, int total)> GetPermissionsPagedAsync(
            string? search,
            short? moduleId,
            bool? isActive,
            int page,
            int pageSize,
            int userId,
            CancellationToken ct);

        Task<PermissionV2Dto?> GetPermissionByIdAsync(int id, int userId, CancellationToken ct);
        Task<PermissionV2Dto> CreatePermissionAsync(PermissionV2CreateDto dto, int userId, CancellationToken ct);
        Task<PermissionV2Dto> UpdatePermissionAsync(PermissionV2UpdateDto dto, int userId, CancellationToken ct);
        Task<bool> DeletePermissionAsync(int permissionId, int userId, CancellationToken ct);
    }
}
