using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class MaritalDataRepo : IMaritalData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public MaritalDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<MaritalDataDto>> GetMaritalDataListAsync(int? userId = null, int? maritalInfoId = null, bool? IsActive = null, CancellationToken ct = default)
        {
            var query = from m in _hRMSDbContext.MaritalData
                        join CreatedByUser in _hRMSDbContext.Users on m.CreatedBy equals CreatedByUser.UserId into CreatedByGroup
                        from CreatedByUser in CreatedByGroup.DefaultIfEmpty()

                        join editedByUser in _hRMSDbContext.Users on m.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()

                        join reason in _hRMSDbContext.Reasons on m.ReasonId equals reason.ReasonId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()

                        where (!userId.HasValue || m.UserId == userId)
                           && (!maritalInfoId.HasValue || m.MaritalInfoId == maritalInfoId)
                           &&(!IsActive.HasValue || m.IsActive==IsActive)
                        select new MaritalDataDto
                        {
                            MaritalInfoId = m.MaritalInfoId,
                            UserId = m.UserId,
                            MaritalStatus = m.MaritalStatus,
                            WeddingDate = m.WeddingDate,
                            CreatedBy = m.CreatedBy,
                            CreatedByName = CreatedByUser.UserName,
                            EditedBy = m.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = (DateTime)m.CreatedAt,
                            EditedAt = m.EditedAt,
                            ReasonId = m.ReasonId,
                            ReasonName = reason.ReasonText,
                            IsActive=m.IsActive
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required for creating marital data.", nameof(dto.CreatedBy));

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Step 1: Create entity
                var entity = new MaritalDatum
                {
                    UserId = dto.UserId,
                    MaritalStatus = dto.MaritalStatus,
                    WeddingDate = dto.WeddingDate,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = dto.IsActive
                };

                _hRMSDbContext.MaritalData.Add(entity);
                await _hRMSDbContext.SaveChangesAsync(ct); // generates MaritalInfoId

                // Step 2: Create reason
                var reason = new Reason
                {
                    TableName = nameof(MaritalDatum),
                    RecordId = entity.MaritalInfoId,
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(new
                    {
                        entity.UserId,
                        entity.MaritalStatus,
                        entity.WeddingDate,
                        entity.IsActive
                    }),
                    ReasonText = "Created new marital data",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Step 3: Save reason + link ReasonId
                await _hRMSDbContext.SaveChangesAsync(ct);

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


        public async Task<bool> UpdateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.MaritalInfoId <= 0)
                throw new ArgumentException("MaritalInfoId is required for updating marital data.", nameof(dto.MaritalInfoId));

            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required for updating marital data.", nameof(dto.EditedBy));

            var entity = await _hRMSDbContext.MaritalData.FindAsync(new object[] { dto.MaritalInfoId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Marital record with ID {dto.MaritalInfoId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.MaritalInfoId,
                entity.UserId,
                entity.MaritalStatus,
                entity.WeddingDate,
                entity.IsActive
            });

            // Apply updates
            entity.UserId = dto.UserId;
            entity.MaritalStatus = dto.MaritalStatus;
            entity.WeddingDate = dto.WeddingDate;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.MaritalInfoId,
                entity.UserId,
                entity.MaritalStatus,
                entity.WeddingDate,
                entity.IsActive
            });

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Add reason log in the same unit of work
                var reason = new Reason
                {
                    TableName = nameof(MaritalDatum),
                    RecordId = entity.MaritalInfoId,
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    ReasonText = dto.ReasonToEdit ?? "Updated marital data",
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Save entity update + reason in one go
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


        public async Task<bool> DeleteMaritalDataAsync(int maritalInfoId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.MaritalData.FindAsync(new object[] { maritalInfoId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Marital data with ID {maritalInfoId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.MaritalInfoId,
                entity.UserId,
                entity.MaritalStatus,
                entity.WeddingDate,
                entity.IsActive
            });

            // Soft delete
            entity.IsActive = false;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = deletedBy;

            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.MaritalInfoId,
                entity.UserId,
                entity.MaritalStatus,
                entity.WeddingDate,
                entity.IsActive
            });

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Reason log
                var reason = new Reason
                {
                    TableName = nameof(MaritalDatum),
                    RecordId = entity.MaritalInfoId,
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    ReasonText = string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted marital data." : reasonText,
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Save both entity update + reason together
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Link reason back to entity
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
