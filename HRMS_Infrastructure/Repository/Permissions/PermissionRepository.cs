using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Permissions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Permissions
{
    [Obsolete("This repository is deprecated and will be removed in future versions. Please use the new PermissionV2Repository instead.")]
    public sealed class PermissionRepository : IPermissionRepository
    {
        private readonly HRMSDbContext _db;
        public PermissionRepository(HRMSDbContext db) => _db = db;

        public async Task<List<Permission>> GetPermissionsAsync(CancellationToken ct) =>
            await _db.Permissions.AsNoTracking().ToListAsync(ct);

        public async Task<Permission> CreatePermissionAsync(Permission entity, CancellationToken ct)
        {
            _db.Permissions.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<Permission> UpdatePermissionAsync(Permission entity, CancellationToken ct)
        {
            var existing = await _db.Permissions.FindAsync(new object[] { entity.PermissionId }, ct);
            if (existing == null) throw new KeyNotFoundException("Permission not found.");

            existing.PermissionName = entity.PermissionName;
            existing.Description = entity.Description;
            existing.IsActive = entity.IsActive;
            existing.EditedBy = entity.EditedBy;
            existing.EditedAt = entity.EditedAt;

            await _db.SaveChangesAsync(ct);
            return existing;
        }

        public async Task<bool> DeletePermissionAsync(int permissionId, int editedBy, CancellationToken ct)
        {
            var entity = await _db.Permissions.Include(p => p.RolePermissions)
                .FirstOrDefaultAsync(p => p.PermissionId == permissionId, ct);

            if (entity == null) return false;

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            foreach (var rp in entity.RolePermissions.Where(rp => rp.IsActive))
            {
                rp.IsActive = false;
                rp.EditedBy = editedBy;
                rp.EditedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<List<RolePermission>> GetRolePermissionsAsync(int roleId, CancellationToken ct) =>
            await _db.RolePermissions.Include(rp => rp.Permission)
                .Include(rp => rp.Role)
                .Where(rp => rp.RoleId == roleId && rp.IsActive)
                .ToListAsync(ct);

        public async Task AssignPermissionsToRoleAsync(short roleId, List<int> permissionIds, int userId, CancellationToken ct)
        {
            var existing = await _db.RolePermissions.Where(rp => rp.RoleId == roleId).ToListAsync(ct);
            _db.RolePermissions.RemoveRange(existing);

            foreach (var pid in permissionIds)
            {
                _db.RolePermissions.Add(new RolePermission
                {
                    RoleId = roleId,
                    PermissionId = pid,
                    IsActive = true,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                });
            }
            await _db.SaveChangesAsync(ct);
        }
    }
}
