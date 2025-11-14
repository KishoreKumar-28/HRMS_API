using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Permission;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Permissions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Permissions
{
    /// <summary>
    /// Repository for PermissionV2 operations with audit logging and transactional safety.
    /// </summary>
    public sealed class PermissionV2Repository : IPermissionV2Repository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public PermissionV2Repository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        #region ===== MODULES =====

        public async Task<List<PermissionModule>> GetPermissionModulesAsync(CancellationToken ct)
        {
            AppLogger.Info("[PermissionV2Repo] Fetching Permission Modules");
            return await _db.PermissionModules
                .AsNoTracking()
                .Where(m => m.IsActive)
                .OrderBy(m => m.ModuleName)
                .ToListAsync(ct);
        }

        #endregion

        #region ===== PERMISSIONS CRUD =====

        public async Task<(List<Permission> items, int totalCount)> GetPermissionsPagedAsync(
            string? search, short? moduleId, bool? isActive, int page, int pageSize, CancellationToken ct)
        {
            var query = _db.Permissions
                .AsNoTracking()
                .Include(p => p.Module)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.PermissionName.ToLower().Contains(search.ToLower()));

            if (moduleId.HasValue)
                query = query.Where(p => p.ModuleId == moduleId);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive);

            var total = await query.CountAsync(ct);
            var items = await query.OrderBy(p => p.PermissionName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        public async Task<Permission?> GetPermissionByIdAsync(int permissionId, CancellationToken ct)
        {
            return await _db.Permissions
                .Include(p => p.Module)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PermissionId == permissionId, ct);
        }

        public async Task<Permission> CreatePermissionV2Async(Permission entity, int userId, CancellationToken ct)
        {
            Guard.NotEmpty(entity.PermissionName, nameof(entity.PermissionName));
            Guard.Positive(entity.ModuleId ?? 0, nameof(entity.ModuleId));

            bool exists = await _db.Permissions
                .AnyAsync(p => p.ModuleId == entity.ModuleId &&
                               p.PermissionName.ToLower() == entity.PermissionName.ToLower() &&
                               p.IsActive, ct);

            Guard.EnsureUnique(exists, $"Permission '{entity.PermissionName}' already exists in this module.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                entity.IsActive = true;
                entity.CreatedBy = userId;
                entity.CreatedAt = DateTime.UtcNow;

                _db.Permissions.Add(entity);
                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync("Permissions", entity.PermissionId.ToString(),
                    null, entity, "[CREATE] Permission", userId, ct);

                await tx.CommitAsync(ct);
                AppLogger.Info($"[PermissionV2Repo] Created Permission {entity.PermissionName}");
                return entity;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<Permission> UpdatePermissionV2Async(Permission entity, int userId, CancellationToken ct)
        {
            var existing = await _db.Permissions.FindAsync(new object[] { entity.PermissionId }, ct);
            Guard.EnsureFound(existing, "Permission not found.");

            bool duplicate = await _db.Permissions
                .AnyAsync(p => p.ModuleId == entity.ModuleId &&
                               p.PermissionName.ToLower() == entity.PermissionName.ToLower() &&
                               p.PermissionId != entity.PermissionId &&
                               p.IsActive, ct);

            Guard.EnsureUnique(duplicate, $"Permission '{entity.PermissionName}' already exists in this module.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                existing.PermissionName = entity.PermissionName.Trim();
                existing.Description = Guard.Normalize(entity.Description);
                existing.ModuleId = entity.ModuleId;
                existing.IsActive = entity.IsActive;
                existing.EditedBy = userId;
                existing.EditedAt = DateTime.UtcNow;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync("Permissions", existing.PermissionId.ToString(),
                    null, existing, "[UPDATE] Permission", userId, ct);

                await tx.CommitAsync(ct);
                AppLogger.Info($"[PermissionV2Repo] Updated Permission {existing.PermissionName}");
                return existing;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<bool> DeletePermissionV2Async(int permissionId, int userId, CancellationToken ct)
        {
            var entity = await _db.Permissions
                .Include(p => p.RolePermissions)
                .FirstOrDefaultAsync(p => p.PermissionId == permissionId, ct);

            if (entity == null)
                return false;

            if (entity.RolePermissions.Any(rp => rp.IsActive))
                throw new InvalidOperationException($"Permission '{entity.PermissionName}' is assigned to roles and cannot be deleted.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                entity.IsActive = false;
                entity.EditedBy = userId;
                entity.EditedAt = DateTime.UtcNow;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync("Permissions", permissionId.ToString(),
                    new { Status = "Active" },
                    new { Status = "Deleted" },
                    "[DELETE] Permission", userId, ct);

                await tx.CommitAsync(ct);
                AppLogger.Info($"[PermissionV2Repo] Deleted Permission {entity.PermissionName}");
                return true;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        #endregion

        #region ===== ROLE PERMISSIONS =====

        /// <summary>
        /// Returns all active roles for the specified company.
        /// </summary>
        public async Task<List<Role>> GetRolesByCompanyAsync(Guid companyId, CancellationToken ct)
        {
            AppLogger.Info($"[PermissionV2Repo] Fetching roles for Company={companyId}");

            return await _db.Roles
                .AsNoTracking()
                .Where(r => r.IsActive && r.CompanyId == companyId)
                .OrderBy(r => r.RoleName)
                .ToListAsync(ct);
        }

        public async Task<List<RolePermission>> GetAllRolePermissionsAsync(CancellationToken ct)
        {
            return await _db.RolePermissions
                .AsNoTracking()
                .Include(rp => rp.Permission)
                .Where(rp => rp.IsActive)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Bulk saves role-permission mappings for a single module.
        /// All existing mappings under the module are replaced with the new set.
        /// </summary>
        public async Task<int> SaveModuleRolePermissionsAsync(ModuleRolePermissionSaveDto dto, int userId, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var permissionIds = await _db.Permissions
                    .Where(p => p.ModuleId == dto.ModuleId)
                    .Select(p => p.PermissionId)
                    .ToListAsync(ct);

                var existing = await _db.RolePermissions
                    .Where(rp => permissionIds.Contains(rp.PermissionId))
                    .ToListAsync(ct);

                if (existing.Any())
                {
                    _db.RolePermissions.RemoveRange(existing);
                    await _audit.AddAsync("ModuleRolePermissions", dto.ModuleId.ToString(),
                        new { OldCount = existing.Count }, null,
                        "[DELETE-OLD] RolePermissions", userId, ct);
                }

                var newMappings = dto.Roles
                    .SelectMany(role => role.PermissionIds.Select(pid => new RolePermission
                    {
                        RoleId = role.RoleId,
                        PermissionId = pid,
                        IsActive = true,
                        CreatedBy = userId,
                        CreatedAt = DateTime.UtcNow
                    }))
                    .ToList();

                if (newMappings.Count > 0)
                    await _db.RolePermissions.AddRangeAsync(newMappings, ct);

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync("ModuleRolePermissions", dto.ModuleId.ToString(),
                    null, new { NewCount = newMappings.Count },
                    "[ASSIGN] Role-Permissions", userId, ct);

                await tx.CommitAsync(ct);
                return newMappings.Count;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error($"[PermissionV2Repo] Transaction rollback | Module={dto.ModuleId} | Error={ex.Message}");
                throw;
            }
        }

        #endregion
    }
}
