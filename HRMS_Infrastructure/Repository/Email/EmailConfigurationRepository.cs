using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Email;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Email
{
    public sealed class EmailConfigurationRepository : IEmailConfigurationRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;

        public EmailConfigurationRepository(HRMSDbContext db, IAuditRepository auditRepo)
        {
            _db = db;
            _auditRepo = auditRepo;
        }

        public async Task<EmailConfiguration> SaveAsync(EmailConfiguration entity, CancellationToken ct)
        {
            var existing = await _db.EmailConfigurations
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == entity.CompanyId &&
                    x.BranchId == entity.BranchId &&
                    x.ModuleName == entity.ModuleName &&
                    x.SubModuleName == entity.SubModuleName &&
                    x.IsActive, ct); 

            if (existing == null)
            {
                await _db.EmailConfigurations.AddAsync(entity, ct);
                await _db.SaveChangesAsync(ct);

                await _auditRepo.AddAsync(nameof(EmailConfiguration), entity.EmailConfigId.ToString(),
                    null, entity, "Created new email configuration", entity.CreatedBy, ct);

                AppLogger.Info($"[Repo] Created EmailConfiguration ID={entity.EmailConfigId}");
                return entity;
            }

            throw new InvalidOperationException($"Active email configuration already exists for Module={entity.ModuleName}, SubModule={entity.SubModuleName}");
        }

        public async Task<IEnumerable<EmailConfiguration>> GetAsync(long? id, Guid companyId, short? branchId, CancellationToken ct)
        {
            var query = _db.EmailConfigurations
                .Where(x => x.IsActive); 

            if (companyId != Guid.Empty)
                query = query.Where(x => x.CompanyId == companyId);

            if (branchId.HasValue)
                query = query.Where(x => x.BranchId == branchId);

            if (id.HasValue && id > 0)
                query = query.Where(x => x.EmailConfigId == id);

            var list = await query.AsNoTracking().ToListAsync(ct);
            AppLogger.Info($"[Repo] Retrieved {list.Count} active email configurations from DB");
            return list;
        }

        public async Task<EmailConfiguration> UpdateAsync(long id, EmailConfigurationDto dto, int userId, CancellationToken ct)
        {
            var existing = await _db.EmailConfigurations
                .FirstOrDefaultAsync(x => x.EmailConfigId == id && x.IsActive, ct);

            if (existing == null)
                throw new KeyNotFoundException($"Active EmailConfiguration with ID {id} not found.");

            AppLogger.Info($"[Repo] Updating EmailConfigurationId={id} (Module/SubModule locked)");

            var oldValue = new
            {
                existing.Subject,
                existing.FromAddress,
                existing.ToAddress,
                existing.CcAddress,
                existing.BccAddress,
                existing.Body,
                existing.IsActive
            };

            existing.Subject = dto.Subject;
            existing.FromAddress = dto.FromAddress;
            existing.ToAddress = dto.ToAddress;
            existing.CcAddress = dto.CcAddress;
            existing.BccAddress = dto.BccAddress;
            existing.Body = dto.Body;
            existing.IsActive = dto.IsActive;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync(
                nameof(EmailConfiguration),
                existing.EmailConfigId.ToString(),
                oldValue,
                existing,
                "Updated active email configuration (module locked)",
                userId,
                ct);

            AppLogger.Info($"[Repo] Updated EmailConfigurationId={id}");
            return existing;
        }

        public async Task<bool> SoftDeleteAsync(long id, int userId, CancellationToken ct)
        {
            var existing = await _db.EmailConfigurations
                .FirstOrDefaultAsync(x => x.EmailConfigId == id && x.IsActive, ct);

            if (existing == null)
            {
                AppLogger.Warn($"[Repo] No active EmailConfiguration found with ID={id}");
                return false;
            }

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync(
                nameof(EmailConfiguration),
                existing.EmailConfigId.ToString(),
                null,
                existing,
                "Soft deleted email configuration",
                userId,
                ct);

            AppLogger.Info($"[Repo] Soft deleted EmailConfigurationId={id}");
            return true;
        }
    }
}
