using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class LanguageDataRepo : ILanguageData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public LanguageDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<LanguageDataDto>> GetLanguageDataListAsync(
            int? userId = null, int? languageDataId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = from l in _hRMSDbContext.LanguageData
                        join createdByUser in _hRMSDbContext.Users on l.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on l.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        join reason in _hRMSDbContext.Reasons on l.ReasonId equals reason.ReasonId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()
                        where (!userId.HasValue || l.UserId == userId)
                           && (!languageDataId.HasValue || l.LanguageDataId == languageDataId)
                           && (!isActive.HasValue || l.IsActive == isActive)
                        select new LanguageDataDto
                        {
                            LanguageDataId = l.LanguageDataId,
                            UserId = l.UserId,
                            LanguageId = l.LanguageId,
                            Read = l.Read,
                            Write = l.Write,
                            Speak = l.Speak,
                            IsActive = l.IsActive,
                            CreatedBy = l.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = l.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = l.CreatedAt,
                            EditedAt = l.EditedAt,
                            ReasonId = l.ReasonId,
                            ReasonName = reason.ReasonText
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateLanguageDataAsync(LanguageDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.");

            var entity = new LanguageDatum
            {
                UserId = dto.UserId,
                LanguageId = dto.LanguageId,
                Read = dto.Read,
                Write = dto.Write,
                Speak = dto.Speak,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = dto.IsActive
            };

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            _hRMSDbContext.LanguageData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "LanguageData",
                RecordId = entity.LanguageDataId,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = "Created new language data",
                EditBy = dto.CreatedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }

        public async Task<bool> UpdateLanguageDataAsync(LanguageDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.LanguageDataId <= 0) throw new ArgumentException("LanguageDataId is required.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.");

            var entity = await _hRMSDbContext.LanguageData.FindAsync(dto.LanguageDataId);
            if (entity == null) throw new KeyNotFoundException($"Language record {dto.LanguageDataId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.LanguageId = dto.LanguageId;
            entity.Read = dto.Read;
            entity.Write = dto.Write;
            entity.Speak = dto.Speak;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "LanguageData",
                RecordId = entity.LanguageDataId,
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = dto.ReasonToEdit ?? "Updated language data",
                EditBy = dto.EditedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }

        public async Task<bool> DeleteLanguageDataAsync(int languageDataId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.LanguageData.FindAsync(languageDataId);
            if (entity == null) throw new KeyNotFoundException($"Language record {languageDataId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "LanguageData",
                RecordId = entity.LanguageDataId,
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = reasonText ?? "Soft deleted language data",
                EditBy = deletedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }
    }
}
