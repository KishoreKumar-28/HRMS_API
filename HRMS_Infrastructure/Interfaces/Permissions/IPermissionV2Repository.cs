using HRMS_Domain.Models.DTOs.Permission;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Permissions
{
    /// <summary>
    /// Repository interface for managing Permission Modules, Permissions, and Role-Permission Mappings.
    /// Contains transactional operations, audit logging, and validation responsibilities.
    /// </summary>
    public interface IPermissionV2Repository
    {
        #region ===== MODULES =====

        Task<List<PermissionModule>> GetPermissionModulesAsync(CancellationToken ct);

        #endregion

        #region ===== PERMISSIONS CRUD =====
        Task<(List<Permission> items, int totalCount)> GetPermissionsPagedAsync(
            string? search,
            short? moduleId,
            bool? isActive,
            int page,
            int pageSize,
            CancellationToken ct);

        Task<Permission?> GetPermissionByIdAsync(int permissionId, CancellationToken ct);

        Task<Permission> CreatePermissionV2Async(Permission entity, int userId, CancellationToken ct);

        Task<Permission> UpdatePermissionV2Async(Permission entity, int userId, CancellationToken ct);

        Task<bool> DeletePermissionV2Async(int permissionId, int userId, CancellationToken ct);

        #endregion

        #region ===== ROLE-PERMISSION ASSIGNMENTS =====

        Task<List<Role>> GetRolesByCompanyAsync(Guid companyId, CancellationToken ct);

        Task<List<RolePermission>> GetAllRolePermissionsAsync(CancellationToken ct);

        Task<int> SaveModuleRolePermissionsAsync(ModuleRolePermissionSaveDto dto, int userId, CancellationToken ct);

        #endregion
    }
}
