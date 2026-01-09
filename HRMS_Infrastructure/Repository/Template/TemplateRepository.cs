using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Template;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Template
{
    /// <inheritdoc cref="ITemplateRepository"/>
    public sealed class TemplateRepository : ITemplateRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        /// <inheritdoc />
        public TemplateRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        /// <inheritdoc />
        public async Task<PagedResult<TemplateMaster>> PagedListAsync(
            int? templateTypeId,
            bool? isActive,
            string? q,
            Guid? companyId,
            short? branchId,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateRepository.PagedListAsync called | templateTypeId={templateTypeId}, isActive={isActive}, q={q}, companyId={companyId}, branchId={branchId}, page={page}, pageSize={pageSize}");
            try
            {
                var qry = _db.Set<TemplateMaster>().AsNoTracking().AsQueryable();

                // super admin bypasses restrictions
                if (companyId.HasValue)
                {
                    qry = qry.Where(x => x.CompanyId == companyId.Value);

                    if (branchId.HasValue)
                        qry = qry.Where(x => x.BranchId == branchId.Value);
                }

                if (templateTypeId.HasValue)
                    qry = qry.Where(x => x.TemplateTypeId == templateTypeId.Value);

                if (isActive is not null)
                    qry = qry.Where(x => x.IsActive == isActive);

                if (!string.IsNullOrWhiteSpace(q))
                {
                    var term = q.Trim();
                    qry = qry.Where(x =>
                        EF.Functions.ILike(x.Name, $"%{term}%") ||
                        EF.Functions.ILike(x.TemplateUrl, $"%{term}%")
                    );
                }

                var total = await qry.CountAsync(ct);

                var items = await qry
                    .Include(x => x.TemplateType)
                    .Include(x => x.CreatedByNavigation)
                    .Include(x => x.UpdatedByNavigation)
                    .OrderBy(x => x.Name)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(ct);

                return new PagedResult<TemplateMaster>(page, pageSize, total, items);
            }
            catch (Exception ex)
            {
                AppLogger.Error("Error in TemplateRepository.PagedListAsync", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateMaster?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateRepository.GetAsync called | id={id}");
            try
            {
                return await _db.Set<TemplateMaster>().Include(x => x.TemplateType).Include(x => x.CreatedByNavigation).Include(x => x.UpdatedByNavigation).AsNoTracking().FirstOrDefaultAsync(x => x.TemplateId == id, ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateRepository.GetAsync for id={id}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> ExistsByNameAsync(string name, int? excludeId, Guid companyId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateRepository.ExistsByNameAsync called | name={name}, excludeId={excludeId}, companyId={companyId}");
            try
            {
                name = name.Trim().ToUpperInvariant();
                return await _db.Set<TemplateMaster>()
                    .AsNoTracking()
                    .AnyAsync(x => x.IsActive && x.CompanyId == companyId && x.Name.ToUpper() == name && (!excludeId.HasValue || x.TemplateId != excludeId.Value), ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateRepository.ExistsByNameAsync for name={name}", ex);
                throw;
            }
        }
        /// <inheritdoc />
        public async Task<bool> ExistsActiveTemplateForTypeAsync(int templateTypeId, Guid companyId, short branchId, int? excludeId, CancellationToken ct = default)
        {
            return await _db.TemplateMasters
                .AsNoTracking()
                .AnyAsync(x =>
                    x.TemplateTypeId == templateTypeId &&
                    x.CompanyId == companyId &&
                    x.BranchId == branchId &&
                    x.IsActive &&
                    (!excludeId.HasValue || x.TemplateId != excludeId.Value),
                    ct);
        }


        /// <inheritdoc />
        public async Task<TemplateMaster> CreateAsync(TemplateMaster entity, string reason, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateRepository.CreateAsync called | Name={entity?.Name}, reason={reason}, userId={userId}");
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                _db.Set<TemplateMaster>().Add(entity);
                await _db.SaveChangesAsync(ct);
                await _audit.AddAsync("TemplateMaster", entity.TemplateId.ToString(), null, entity, $"[CREATE] {reason}", userId, ct);
                await tx.CommitAsync(ct);
                return entity;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error($"Error in TemplateRepository.CreateAsync for Name={entity?.Name}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateMaster> UpdateAsync(TemplateMaster oldEntity, TemplateMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateRepository.UpdateAsync called | TemplateId={newEntity?.TemplateId}, reason={reason}, userId={userId}");
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var local = _db.Set<TemplateMaster>().Local.FirstOrDefault(x => x.TemplateId == newEntity.TemplateId);
                if (local != null) _db.Entry(local).State = EntityState.Detached;
                newEntity.CreatedByNavigation = null;
                newEntity.UpdatedByNavigation= null;
             
                _db.Attach(newEntity);
                _db.Entry(newEntity).State = EntityState.Modified;
                await _db.SaveChangesAsync(ct);

                var oldClean = new
                {
                    oldEntity.TemplateId,
                    oldEntity.TemplateTypeId,
                    oldEntity.Name,
                    oldEntity.TemplateUrl,
                    oldEntity.CompanyId,
                    oldEntity.BranchId,
                    oldEntity.IsActive
                };

                var newClean = new
                {
                    newEntity.TemplateId,
                    newEntity.TemplateTypeId,
                    newEntity.Name,
                    newEntity.TemplateUrl,
                    newEntity.CompanyId,
                    newEntity.BranchId,
                    newEntity.IsActive
                };

                await _audit.AddAsync(
                    "TemplateMaster",
                    newEntity.TemplateId.ToString(),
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
                AppLogger.Error($"Error in TemplateRepository.UpdateAsync for TemplateId={newEntity?.TemplateId}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task ActivateAsync(TemplateMaster oldEntity, TemplateMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateRepository.ActivateAsync called | TemplateId={newEntity?.TemplateId}, active={newEntity?.IsActive}, reason={reason}, userId={userId}");
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var local = _db.Set<TemplateMaster>().Local.FirstOrDefault(x => x.TemplateId == newEntity.TemplateId);
                if (local != null) _db.Entry(local).State = EntityState.Detached;

                _db.Attach(newEntity);
                _db.Entry(newEntity).Property(x => x.IsActive).IsModified = true;
                _db.Entry(newEntity).Property(x => x.UpdatedBy).IsModified = true;
                _db.Entry(newEntity).Property(x => x.UpdatedAt).IsModified = true;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync("TemplateMaster", newEntity.TemplateId.ToString(), oldEntity, new { newEntity.TemplateId, newEntity.IsActive }, $"[ACTIVATE] {reason}", userId, ct);
                await tx.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error($"Error in TemplateRepository.ActivateAsync for TemplateId={newEntity?.TemplateId}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task DeleteAsync(TemplateMaster oldEntity, TemplateMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateRepository.DeleteAsync called | TemplateId={newEntity?.TemplateId}, reason={reason}, userId={userId}");
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var local = _db.Set<TemplateMaster>().Local.FirstOrDefault(x => x.TemplateId == newEntity.TemplateId);
                if (local != null) _db.Entry(local).State = EntityState.Detached;

                _db.Attach(newEntity);
                _db.Entry(newEntity).Property(x => x.IsActive).IsModified = true;
                _db.Entry(newEntity).Property(x => x.UpdatedBy).IsModified = true;
                _db.Entry(newEntity).Property(x => x.UpdatedAt).IsModified = true;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync("TemplateMaster", newEntity.TemplateId.ToString(), oldEntity, new { newEntity.TemplateId, newEntity.IsActive }, $"[DELETE] {reason}", userId, ct);
                await tx.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error($"Error in TemplateRepository.DeleteAsync for TemplateId={newEntity?.TemplateId}", ex);
                throw;
            }
        }
    }
}
