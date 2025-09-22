using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Auth
{
    public sealed class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _repo;

        public PermissionService(IPermissionRepository repo) => _repo = repo;

        public async Task<IEnumerable<PermissionDto>> GetPermissionsAsync(CancellationToken ct)
        {
            var list = await _repo.GetPermissionsAsync(ct);
            return list.Select(p => new PermissionDto(p.PermissionId, p.PermissionName, p.Description, p.IsActive));
        }

        public async Task<PermissionDto> CreatePermissionAsync(PermissionCreateDto dto, int userId, CancellationToken ct)
        {
            var entity = new Permission
            {
                PermissionName = dto.PermissionName,
                Description = dto.Description,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };
            var saved = await _repo.CreatePermissionAsync(entity, ct);
            return new PermissionDto(saved.PermissionId, saved.PermissionName, saved.Description, saved.IsActive);
        }

        public async Task<PermissionDto> UpdatePermissionAsync(PermissionUpdateDto dto, int userId, CancellationToken ct)
        {
            var entity = new Permission
            {
                PermissionId = dto.PermissionId,
                PermissionName = dto.PermissionName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                EditedBy = userId,
                EditedAt = DateTime.UtcNow
            };
            var updated = await _repo.UpdatePermissionAsync(entity, ct);
            return new PermissionDto(updated.PermissionId, updated.PermissionName, updated.Description, updated.IsActive);
        }

        public Task<bool> DeletePermissionAsync(int permissionId, int userId, CancellationToken ct) =>
            _repo.DeletePermissionAsync(permissionId, userId, ct);

        public async Task<IEnumerable<RolePermissionDto>> GetRolePermissionsAsync(int roleId, CancellationToken ct)
        {
            var list = await _repo.GetRolePermissionsAsync(roleId, ct);
            return list.Select(rp => new RolePermissionDto(rp.RolePermissionId, rp.RoleId, rp.Role.RoleName, rp.PermissionId, rp.Permission.PermissionName, rp.Permission.Description??string.Empty, rp.IsActive));
        }

        public Task AssignPermissionsToRoleAsync(RolePermissionAssignDto dto, int userId, CancellationToken ct) =>
            _repo.AssignPermissionsToRoleAsync(dto.RoleId, dto.PermissionIds, userId, ct);
    }
}
