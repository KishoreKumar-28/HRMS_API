using HRMS_Domain.Models.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Permissions
{
    [Obsolete("This interface is deprecated and will be removed in future versions. Please use the new IPermissionV2Service instead.")]
    public interface IPermissionService
    {
        Task<IEnumerable<PermissionDto>> GetPermissionsAsync(int userId, CancellationToken ct);
        Task<PermissionDto> CreatePermissionAsync(PermissionCreateDto dto, int userId, CancellationToken ct);
        Task<PermissionDto> UpdatePermissionAsync(PermissionUpdateDto dto, int userId, CancellationToken ct);
        Task<bool> DeletePermissionAsync(int permissionId, int userId, CancellationToken ct);

        Task<IEnumerable<RolePermissionDto>> GetRolePermissionsAsync(int userId, int roleId, CancellationToken ct);
        Task AssignPermissionsToRoleAsync(RolePermissionAssignDto dto, int userId, CancellationToken ct);

    }
}
