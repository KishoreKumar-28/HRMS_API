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
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.", nameof(dto.CreatedBy));

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Step 1: Create entity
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

                _hRMSDbContext.LanguageData.Add(entity);
                await _hRMSDbContext.SaveChangesAsync(ct); // generates LanguageDataId

                // Step 2: Create reason
                var reason = new Reason
                {
                    TableName = nameof(LanguageDatum),
                    RecordId = entity.LanguageDataId,
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(new
                    {
                        entity.UserId,
                        entity.LanguageId,
                        entity.Read,
                        entity.Write,
                        entity.Speak,
                        entity.IsActive
                    }),
                    ReasonText = "Created new language data",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Step 3: Save reason + reason link
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Step 4: Link ReasonId
                entity.ReasonId = reason.ReasonId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<bool> UpdateLanguageDataAsync(LanguageDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.LanguageDataId <= 0) throw new ArgumentException("LanguageDataId is required.", nameof(dto.LanguageDataId));
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

            var entity = await _hRMSDbContext.LanguageData.FindAsync(new object[] { dto.LanguageDataId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Language record with ID {dto.LanguageDataId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.LanguageDataId,
                entity.UserId,
                entity.LanguageId,
                entity.Read,
                entity.Write,
                entity.Speak,
                entity.IsActive
            });

            // Apply updates
            entity.LanguageId = dto.LanguageId;
            entity.Read = dto.Read;
            entity.Write = dto.Write;
            entity.Speak = dto.Speak;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.LanguageDataId,
                entity.UserId,
                entity.LanguageId,
                entity.Read,
                entity.Write,
                entity.Speak,
                entity.IsActive
            });

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Reason log
                var reason = new Reason
                {
                    TableName = nameof(LanguageDatum),
                    RecordId = entity.LanguageDataId,
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    ReasonText = dto.ReasonToEdit ?? "Updated language data",
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Save entity update + reason together
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Link back ReasonId
                entity.ReasonId = reason.ReasonId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }


        public async Task<bool> DeleteLanguageDataAsync(int languageDataId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.LanguageData.FindAsync(new object[] { languageDataId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Language record with ID {languageDataId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.LanguageDataId,
                entity.UserId,
                entity.LanguageId,
                entity.Read,
                entity.Write,
                entity.Speak,
                entity.IsActive
            });

            // Soft delete
            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.LanguageDataId,
                entity.UserId,
                entity.LanguageId,
                entity.Read,
                entity.Write,
                entity.Speak,
                entity.IsActive
            });

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Reason log
                var reason = new Reason
                {
                    TableName = nameof(LanguageDatum),
                    RecordId = entity.LanguageDataId,
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    ReasonText = string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted language data" : reasonText,
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Save entity update + reason together
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Link ReasonId back
                entity.ReasonId = reason.ReasonId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }

    }
}
