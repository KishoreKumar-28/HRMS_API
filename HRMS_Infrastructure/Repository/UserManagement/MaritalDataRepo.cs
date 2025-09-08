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
                throw new ArgumentException("CreatedBy is required for creating marital data.");

            var entity = new MaritalDatum
            {
                UserId = dto.UserId,
                MaritalStatus = dto.MaritalStatus,
                WeddingDate = dto.WeddingDate,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive=dto.IsActive
            };
            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            _hRMSDbContext.MaritalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "MaritalData",
                RecordId = entity.MaritalInfoId,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = "Created new marital data",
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

        public async Task<bool> UpdateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.MaritalInfoId <= 0)
                throw new ArgumentException("MaritalInfoId is required for updating marital data.");

            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required for updating marital data.");

            var entity = await _hRMSDbContext.MaritalData.FindAsync(dto.MaritalInfoId);
            if (entity == null)
                throw new KeyNotFoundException($"Marital record with ID {dto.MaritalInfoId} not found.");

            var oldDataSnapshot = JsonSerializer.Serialize(entity);

            // Update fields
            entity.UserId = dto.UserId;
            entity.MaritalStatus = dto.MaritalStatus;
            entity.WeddingDate = dto.WeddingDate;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;
            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var newDataSnapshot = JsonSerializer.Serialize(entity);

            var reason = new Reason
            {
                TableName = "MaritalData",
                RecordId = entity.MaritalInfoId,
                OldValue = oldDataSnapshot,
                NewValue = newDataSnapshot,
                ReasonText = dto.ReasonToEdit ?? "Updated marital data",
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

        public async Task<bool> DeleteMaritalDataAsync(int maritalInfoId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var maritalDatum = await _hRMSDbContext.MaritalData.FindAsync(maritalInfoId);
            if (maritalDatum == null)
                throw new KeyNotFoundException($"Marital data with ID {maritalInfoId} not found.");

            var oldUserSnapshot = JsonSerializer.Serialize(maritalDatum);

            maritalDatum.IsActive = false;
            maritalDatum.EditedAt = DateTime.UtcNow;
            maritalDatum.EditedBy = deletedBy;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "MaritalData",
                RecordId = maritalDatum.MaritalInfoId,
                OldValue = oldUserSnapshot,
                NewValue = JsonSerializer.Serialize(maritalDatum),
                ReasonText = reasonText ?? "Soft deleted marital data.",
                EditBy = deletedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            maritalDatum.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }

    }
}
