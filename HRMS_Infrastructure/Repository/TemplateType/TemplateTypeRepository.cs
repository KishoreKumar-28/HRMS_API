using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TemplateType;
using HRMS_Domain.Utilities.Logging;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.TemplateType
{
    /// <inheritdoc cref="ITemplateTypeRepository"/>
    public sealed class TemplateTypeRepository : ITemplateTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        /// <inheritdoc />
        public TemplateTypeRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<TemplateTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeRepository.ListAsync called | isActive={isActive}, q={q}");
            try
            {
                var qry = _db.Set<TemplateTypeMaster>().AsNoTracking().AsQueryable();
                if (isActive is not null) qry = qry.Where(x => x.IsActive == isActive);
                if (!string.IsNullOrWhiteSpace(q))
                {
                    var term = q.Trim();
                    qry = qry.Where(x => EF.Functions.ILike(x.Name, $"%{term}%"));
                }
                return await qry.OrderBy(x => x.Name).ToListAsync(ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error("Error in TemplateTypeRepository.ListAsync", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateTypeMaster?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeRepository.GetAsync called | id={id}");
            try
            {
                return await _db.Set<TemplateTypeMaster>().AsNoTracking().FirstOrDefaultAsync(x => x.TemplateTypeId == id, ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateTypeRepository.GetAsync for id={id}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeRepository.ExistsByNameAsync called | name={name}, excludeId={excludeId}");
            try
            {
                name = name.Trim().ToUpperInvariant();
                return await _db.Set<TemplateTypeMaster>()
                    .AsNoTracking()
                    .AnyAsync(x => x.IsActive && x.Name.ToUpper() == name && (!excludeId.HasValue || x.TemplateTypeId != excludeId.Value), ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateTypeRepository.ExistsByNameAsync for name={name}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateTypeMaster> CreateAsync(TemplateTypeMaster entity, string reason, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeRepository.CreateAsync called | Name={entity?.Name}, reason={reason}, userId={userId}");
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                _db.Set<TemplateTypeMaster>().Add(entity);
                await _db.SaveChangesAsync(ct);
                await _audit.AddAsync("TemplateTypeMaster", entity.TemplateTypeId.ToString(), null, entity, $"[CREATE] {reason}", userId, ct);
                await tx.CommitAsync(ct);
                return entity;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error($"Error in TemplateTypeRepository.CreateAsync for Name={entity?.Name}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateTypeMaster> UpdateAsync(TemplateTypeMaster oldEntity, TemplateTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeRepository.UpdateAsync called | TemplateTypeId={newEntity?.TemplateTypeId}, reason={reason}, userId={userId}");
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var local = _db.Set<TemplateTypeMaster>().Local.FirstOrDefault(x => x.TemplateTypeId == newEntity.TemplateTypeId);
                if (local != null) _db.Entry(local).State = EntityState.Detached;

                _db.Attach(newEntity);
                _db.Entry(newEntity).State = EntityState.Modified;
                await _db.SaveChangesAsync(ct);

                var oldClean = new
                {
                    oldEntity.TemplateTypeId,
                    oldEntity.Name,
                    oldEntity.IsActive
                };

                var newClean = new
                {
                    newEntity.TemplateTypeId,
                    newEntity.Name,
                    newEntity.IsActive
                };

                await _audit.AddAsync(
                    "TemplateTypeMaster",
                    newEntity.TemplateTypeId.ToString(),
                    oldClean,
                    newClean,
                    $"[UPDATE] {reason}",
                    userId,
                    ct
                );
                await tx.CommitAsync(ct);
                return newEntity;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error($"Error in TemplateTypeRepository.UpdateAsync for TemplateTypeId={newEntity?.TemplateTypeId}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task ActivateAsync(TemplateTypeMaster oldEntity, TemplateTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeRepository.ActivateAsync called | TemplateTypeId={newEntity?.TemplateTypeId}, active={newEntity?.IsActive}, reason={reason}, userId={userId}");
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var local = _db.Set<TemplateTypeMaster>().Local.FirstOrDefault(x => x.TemplateTypeId == newEntity.TemplateTypeId);
                if (local != null) _db.Entry(local).State = EntityState.Detached;

                _db.Attach(newEntity);
                _db.Entry(newEntity).Property(x => x.IsActive).IsModified = true;
                _db.Entry(newEntity).Property(x => x.UpdatedBy).IsModified = true;
                _db.Entry(newEntity).Property(x => x.UpdatedAt).IsModified = true;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync("TemplateTypeMaster", newEntity.TemplateTypeId.ToString(), oldEntity, new { newEntity.TemplateTypeId, newEntity.IsActive }, $"[ACTIVATE] {reason}", userId, ct);
                await tx.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error($"Error in TemplateTypeRepository.ActivateAsync for TemplateTypeId={newEntity?.TemplateTypeId}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task DeleteAsync(TemplateTypeMaster oldEntity, TemplateTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeRepository.DeleteAsync called | TemplateTypeId={newEntity?.TemplateTypeId}, reason={reason}, userId={userId}");
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var local = _db.Set<TemplateTypeMaster>().Local.FirstOrDefault(x => x.TemplateTypeId == newEntity.TemplateTypeId);
                if (local != null) _db.Entry(local).State = EntityState.Detached;

                _db.Attach(newEntity);
                _db.Entry(newEntity).Property(x => x.IsActive).IsModified = true;
                _db.Entry(newEntity).Property(x => x.UpdatedBy).IsModified = true;
                _db.Entry(newEntity).Property(x => x.UpdatedAt).IsModified = true;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync("TemplateTypeMaster", newEntity.TemplateTypeId.ToString(), oldEntity, new { newEntity.TemplateTypeId, newEntity.IsActive }, $"[DELETE] {reason}", userId, ct);
                await tx.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error($"Error in TemplateTypeRepository.DeleteAsync for TemplateTypeId={newEntity?.TemplateTypeId}", ex);
                throw;
            }
        }

        public async Task<TemplateTypeMaster?> GetNameAsync(string name, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeRepository.GetNameAsync called | name={name}");
            try
            {
                return await _db.Set<TemplateTypeMaster>().AsNoTracking().FirstOrDefaultAsync(x => x.Name.ToLower().Contains(name.ToLower()), ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateTypeRepository.GetNameAsync for name={name}", ex);
                throw;
            }
        }
    }
}
