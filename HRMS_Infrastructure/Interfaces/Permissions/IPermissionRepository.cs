using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Permissions
{
    [Obsolete("This interface is deprecated and will be removed in future versions. Please use the new IPermissionV2Repository instead.")]
    public interface IPermissionRepository
    {
        Task<List<Permission>> GetPermissionsAsync(CancellationToken ct);
        Task<Permission> CreatePermissionAsync(Permission entity, CancellationToken ct);
        Task<Permission> UpdatePermissionAsync(Permission entity, CancellationToken ct);
        Task<bool> DeletePermissionAsync(int permissionId, int userId, CancellationToken ct);

        Task<List<RolePermission>> GetRolePermissionsAsync(int roleId, CancellationToken ct);
        Task AssignPermissionsToRoleAsync(short roleId, List<int> permissionIds, int userId, CancellationToken ct);
    }
}
