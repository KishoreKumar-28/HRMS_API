using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Models.DTOs.Permission;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Permissions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Permissions
{
    /// <inheritdoc cref="IPermissionV2Service"/>
    public sealed class PermissionV2Service : IPermissionV2Service
    {
        private readonly IPermissionV2Repository _repo;

        public PermissionV2Service(IPermissionV2Repository repo)
        {
            _repo = repo;
        }
        /// <inheritdoc />
        public async Task<IEnumerable<ModulePermissionListDto>> GetModulePermissionListAsync(int userId, CancellationToken ct)
        {
            var modules = await _repo.GetPermissionModulesAsync(ct);
            var (permissions, _) = await _repo.GetPermissionsPagedAsync(null, null, null, true, 1, int.MaxValue, ct);

            return modules.Select(m => new ModulePermissionListDto
            {
                ModuleId = m.ModuleId,
                ModuleName = m.ModuleName,
                Permissions = permissions
                    .Where(p => p.ModuleId == m.ModuleId)
                    .Select(p => new PermissionItemDto
                    {
                        PermissionId = p.PermissionId,
                        PermissionName = p.PermissionName
                    }).ToList()
            });
        }
        /// <inheritdoc />
        public async Task<(IEnumerable<PermissionV2Dto> items, int total)> GetPermissionsPagedAsync(
            string? search, short? moduleId, short? roleId, bool? isActive, int page, int pageSize, int userId, CancellationToken ct)
        {
            var (list, total) = await _repo.GetPermissionsPagedAsync(search, moduleId, roleId, isActive, page, pageSize, ct);
            return (list.Select(p => new PermissionV2Dto
            {
                PermissionId = p.PermissionId,
                PermissionName = p.PermissionName,
                Description = p.Description,
                ModuleId = p.ModuleId,
                ModuleName = p.Module?.ModuleName,
                IsActive = p.IsActive
            }), total);
        }
        /// <inheritdoc />
        public async Task<PermissionV2Dto?> GetPermissionByIdAsync(int id, int userId, CancellationToken ct)
        {
            var p = await _repo.GetPermissionByIdAsync(id, ct);
            return p == null ? null : new PermissionV2Dto
            {
                PermissionId = p.PermissionId,
                PermissionName = p.PermissionName,
                Description = p.Description,
                ModuleId = p.ModuleId,
                ModuleName = p.Module?.ModuleName,
                IsActive = p.IsActive
            };
        }
        /// <inheritdoc />
        public async Task<PermissionV2Dto> CreatePermissionAsync(PermissionV2CreateDto dto, int userId, CancellationToken ct)
        {
            var entity = new Permission
            {
                PermissionName = dto.PermissionName.Trim(),
                Description = Guard.Normalize(dto.Description),
                ModuleId = dto.ModuleId
            };

            var saved = await _repo.CreatePermissionV2Async(entity, userId, ct);
            return new PermissionV2Dto
            {
                PermissionId = saved.PermissionId,
                PermissionName = saved.PermissionName,
                Description = saved.Description,
                ModuleId = saved.ModuleId,
                IsActive = saved.IsActive
            };
        }
        /// <inheritdoc />
        public async Task<PermissionV2Dto> UpdatePermissionAsync(PermissionV2UpdateDto dto, int userId, CancellationToken ct)
        {
            var entity = new Permission
            {
                PermissionId = dto.PermissionId,
                PermissionName = dto.PermissionName.Trim(),
                Description = Guard.Normalize(dto.Description),
                ModuleId = dto.ModuleId,
                IsActive = dto.IsActive
            };

            var updated = await _repo.UpdatePermissionV2Async(entity, userId, ct);
            return new PermissionV2Dto
            {
                PermissionId = updated.PermissionId,
                PermissionName = updated.PermissionName,
                Description = updated.Description,
                ModuleId = updated.ModuleId,
                IsActive = updated.IsActive
            };
        }
        /// <inheritdoc />
        public async Task<bool> DeletePermissionAsync(int permissionId, int userId, CancellationToken ct)
            => await _repo.DeletePermissionV2Async(permissionId, userId, ct);
        /// <inheritdoc />
        public async Task<IEnumerable<ModuleRolePermissionDto>> GetModuleRolePermissionsAsync(
            int userId, Guid companyId, CancellationToken ct)
        {
            AppLogger.Info($"[PermissionV2Service] GetModuleRolePermissions | Company={companyId}");

            var modules = await _repo.GetPermissionModulesAsync(ct);
            var roles = await _repo.GetRolesByCompanyAsync(companyId, ct);
            var rolePerms = await _repo.GetAllRolePermissionsAsync(ct);
            var (permissions, _) = await _repo.GetPermissionsPagedAsync(null, null, null, true, 1, int.MaxValue, ct);

            return modules.Select(module => new ModuleRolePermissionDto
            {
                ModuleId = module.ModuleId,
                ModuleName = module.ModuleName,
                Roles = roles.Select(role => new RoleAssignedPermissionDto
                {
                    RoleId = role.RoleId,
                    RoleName = role.RoleName,
                    AssignedPermissionIds = rolePerms
                        .Where(rp => rp.RoleId == role.RoleId &&
                                     rp.Permission.ModuleId == module.ModuleId &&
                                     rp.IsActive)
                        .Select(rp => rp.PermissionId)
                        .ToList()
                }).ToList()
            });
        }
        /// <inheritdoc />
        public async Task<int> SaveMultipleModuleRolePermissionsAsync(
            IEnumerable<ModuleRolePermissionSaveDto> dtos, int userId, CancellationToken ct)
        {
            if (dtos == null || !dtos.Any())
                return 0;

            AppLogger.Info($"[PermissionV2Service] Bulk Save Started | User={userId} | Modules={dtos.Count()}");

            int totalCount = 0;

            // Process modules sequentially to avoid DbContext transaction conflicts
            foreach (var dto in dtos)
            {
                AppLogger.Info($"[PermissionV2Service] Processing Module={dto.ModuleId} | User={userId}");

                var count = await _repo.SaveModuleRolePermissionsAsync(dto, userId, ct);
                totalCount += count;

                AppLogger.Info($"[PermissionV2Service] Completed Module={dto.ModuleId} | Count={count}");
            }

            AppLogger.Info($"[PermissionV2Service] Bulk Save Completed | User={userId}, Modules={dtos.Count()}, TotalAssigned={totalCount}");
            return totalCount;
        }

    }
}
