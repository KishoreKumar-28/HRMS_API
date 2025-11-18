using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Infrastructure.Interfaces.Permissions;

namespace HRMS_Application.Services.Permissions
{
    /// <summary>
    /// Service layer for managing Permissions and Role-Permission assignments.
    /// Handles business rules, audit logging, and delegates DB operations to repository layer.
    /// </summary>
    [Obsolete("This service is deprecated and will be removed in future versions. Please use the new PermissionV2Service instead.")]
    public sealed class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _repo;
        private readonly IAuditRepository _audit;

        public PermissionService(IPermissionRepository repo, IAuditRepository audit)
        {
            _repo = repo;
            _audit = audit;
        }

        /// <summary>
        /// Retrieves all active permissions.
        /// </summary>
        public async Task<IEnumerable<PermissionDto>> GetPermissionsAsync(int userId, CancellationToken ct)
        {
            var list = await _repo.GetPermissionsAsync(ct);

            await _audit.AddAsync(
                "Permissions",
                "LIST",
                null,
                new { list.Count },
                "[GET] Permission list",
                userId,
                ct);

            return list.Select(p => new PermissionDto(p.PermissionId, p.PermissionName, p.Description, p.IsActive));
        }

        /// <summary>
        /// Creates a new permission and logs the audit.
        /// </summary>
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

            await _audit.AddAsync(
                "Permissions",
                saved.PermissionId.ToString(),
                null,
                saved,
                "[CREATE] Permission",
                userId,
                ct);

            return new PermissionDto(saved.PermissionId, saved.PermissionName, saved.Description, saved.IsActive);
        }

        /// <summary>
        /// Updates an existing permission and logs the audit.
        /// </summary>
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

            await _audit.AddAsync(
                "Permissions",
                updated.PermissionId.ToString(),
                null,
                updated,
                "[UPDATE] Permission",
                userId,
                ct);

            return new PermissionDto(updated.PermissionId, updated.PermissionName, updated.Description, updated.IsActive);
        }

        /// <summary>
        /// Soft deletes a permission (and cascades role-permission) and logs the audit.
        /// </summary>
        public async Task<bool> DeletePermissionAsync(int permissionId, int userId, CancellationToken ct)
        {
            var ok = await _repo.DeletePermissionAsync(permissionId, userId, ct);

            await _audit.AddAsync(
                "Permissions",
                permissionId.ToString(),
                new { Status = "Active" },
                new { Status = "Deleted" },
                "[DELETE] Permission",
                userId,
                ct);

            return ok;
        }

        /// <summary>
        /// Retrieves all permissions assigned to a role and logs the audit.
        /// </summary>
        public async Task<IEnumerable<RolePermissionDto>> GetRolePermissionsAsync(int userId, int roleId, CancellationToken ct)
        {
            var list = await _repo.GetRolePermissionsAsync(roleId, ct);

            await _audit.AddAsync(
                "RolePermissions",
                roleId.ToString(),
                null,
                new { list.Count },
                "[GET] Role Permissions",
                userId,
                ct);

            return list.Select(rp => new RolePermissionDto(
                rp.RolePermissionId,
                rp.RoleId,
                rp.Role.RoleName,
                rp.PermissionId,
                rp.Permission.PermissionName,
                rp.Permission.Description ?? string.Empty,
                rp.IsActive));
        }

        /// <summary>
        /// Assigns permissions to a role and logs the audit.
        /// </summary>
        public async Task AssignPermissionsToRoleAsync(RolePermissionAssignDto dto, int userId, CancellationToken ct)
        {
            await _repo.AssignPermissionsToRoleAsync(dto.RoleId, dto.PermissionIds, userId, ct);

            await _audit.AddAsync(
                "RolePermissions",
                dto.RoleId.ToString(),
                null,
                new { dto.PermissionIds },
                "[ASSIGN] Role Permissions",
                userId,
                ct);
        }
    }
}
