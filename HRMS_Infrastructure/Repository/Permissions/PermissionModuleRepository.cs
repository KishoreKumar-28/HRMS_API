using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Permissions;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Permissions
{
    public sealed class PermissionModuleRepository : IPermissionModuleRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public PermissionModuleRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }
        /// <inheritdoc/>
        public async Task<List<PermissionModule>> GetAllAsync(CancellationToken ct)
        {
            return await _db.PermissionModules
                .AsNoTracking()
                .Where(m => m.IsActive)
                .OrderBy(m => m.ModuleName)
                .ToListAsync(ct);
        }
        /// <inheritdoc/>
        public async Task<PermissionModule?> GetByIdAsync(short moduleId, CancellationToken ct)
        {
            return await _db.PermissionModules.AsNoTracking()
                .FirstOrDefaultAsync(m => m.ModuleId == moduleId, ct);
        }
        /// <inheritdoc/>
        public async Task<PermissionModule> CreateAsync(PermissionModule entity, int userId, CancellationToken ct)
        {
            Guard.NotEmpty(entity.ModuleName, nameof(entity.ModuleName));

            // Validate unique name
            bool exists = await _db.PermissionModules.AnyAsync(
                m => m.ModuleName.ToLower() == entity.ModuleName.ToLower() && m.IsActive, ct);
            Guard.EnsureUnique(exists, $"Module name '{entity.ModuleName}' already exists.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                entity.IsActive = true;
                entity.CreatedBy = userId;
                entity.CreatedAt = DateTime.UtcNow;

                _db.PermissionModules.Add(entity);
                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync(nameof(entity), entity.ModuleId.ToString(),
                    null, entity, "[CREATE] Module", userId, ct);

                await tx.CommitAsync(ct);
                return entity;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
        /// <inheritdoc/>
        public async Task<PermissionModule> UpdateAsync(PermissionModule entity, int userId, CancellationToken ct)
        {
            var existing = await _db.PermissionModules.FindAsync(new object[] { entity.ModuleId }, ct);
            Guard.EnsureFound(existing, "Permission module not found.");

            // Validate unique name (ignore self)
            bool duplicate = await _db.PermissionModules.AnyAsync(
                m => m.ModuleName.ToLower() == entity.ModuleName.ToLower() &&
                     m.ModuleId != entity.ModuleId && m.IsActive, ct);
            Guard.EnsureUnique(duplicate, $"Module name '{entity.ModuleName}' already exists.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                existing.ModuleName = entity.ModuleName.Trim();
                existing.Description = entity.Description;
                existing.IsActive = entity.IsActive;
                existing.EditedBy = userId;
                existing.EditedAt = DateTime.UtcNow;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync(nameof(existing), existing.ModuleId.ToString(),
                    null, existing, "[UPDATE] Module", userId, ct);

                await tx.CommitAsync(ct);
                return existing;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
        /// <inheritdoc/>
        public async Task<bool> DeleteAsync(short moduleId, int userId, CancellationToken ct)
        {
            var module = await _db.PermissionModules
                .Include(m => m.Permissions)
                .FirstOrDefaultAsync(m => m.ModuleId == moduleId, ct);

            if (module == null)
                return false;

            bool hasPermissions = module.Permissions.Any(p => p.IsActive);
            if (hasPermissions)
                throw new InvalidOperationException($"Cannot delete module '{module.ModuleName}' because it has active permissions assigned.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                module.IsActive = false;
                module.EditedBy = userId;
                module.EditedAt = DateTime.UtcNow;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync(nameof(module), moduleId.ToString(),
                    new { Status = "Active" },
                    new { Status = "Deleted" },
                    "[DELETE] Module", userId, ct);

                await tx.CommitAsync(ct);
                return true;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}
