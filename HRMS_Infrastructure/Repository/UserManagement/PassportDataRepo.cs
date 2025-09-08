using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class PassportDataRepo : IPassportData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public PassportDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<PassportDataDto>> GetPassportDataListAsync(
            int? userId = null, int? passportId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = from p in _hRMSDbContext.PassportData
                        join createdByUser in _hRMSDbContext.Users on p.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on p.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        join reason in _hRMSDbContext.Reasons on p.ReasonId equals reason.ReasonId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()
                        where (!userId.HasValue || p.UserId == userId)
                           && (!passportId.HasValue || p.PassportId == passportId)
                           && (!isActive.HasValue || p.IsActive == isActive)
                        select new PassportDataDto
                        {
                            PassportId = p.PassportId,
                            UserId = p.UserId,
                            HasPassport = p.HasPassport,
                            PassportNumber = p.PassportNumber,
                            Name = p.Name,
                            PlaceOfIssue = p.PlaceOfIssue,
                            IssuedOn = p.IssuedOn,
                            ValidityExpired = p.ValidityExpired,
                             Ecnrstatus = p.Ecnrstatus,
                            IsActive = p.IsActive,
                            CreatedBy = p.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = p.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = p.CreatedAt,
                            EditedAt = p.EditedAt,
                            ReasonId = p.ReasonId,
                            ReasonName = reason.ReasonText
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.");

            var entity = new PassportDatum
            {
                UserId = dto.UserId,
                HasPassport = dto.HasPassport,
                PassportNumber = dto.PassportNumber,
                Name = dto.Name,
                PlaceOfIssue = dto.PlaceOfIssue,
                IssuedOn = dto.IssuedOn,
                ValidityExpired = dto.ValidityExpired,
                Ecnrstatus = dto.Ecnrstatus,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = dto.IsActive
            };

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            _hRMSDbContext.PassportData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "PassportData",
                RecordId = entity.PassportId,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = "Created new passport data",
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

        public async Task<bool> UpdatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.PassportId <= 0) throw new ArgumentException("PassportId is required.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.");

            var entity = await _hRMSDbContext.PassportData.FindAsync(dto.PassportId);
            if (entity == null) throw new KeyNotFoundException($"Passport record {dto.PassportId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.HasPassport = dto.HasPassport;
            entity.PassportNumber = dto.PassportNumber;
            entity.Name = dto.Name;
            entity.PlaceOfIssue = dto.PlaceOfIssue;
            entity.IssuedOn = dto.IssuedOn;
            entity.ValidityExpired = dto.ValidityExpired;
            entity.Ecnrstatus = dto.Ecnrstatus;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "PassportData",
                RecordId = entity.PassportId,
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = dto.ReasonToEdit ?? "Updated passport data",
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

        public async Task<bool> DeletePassportDataAsync(int passportId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.PassportData.FindAsync(passportId);
            if (entity == null) throw new KeyNotFoundException($"Passport record {passportId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "PassportData",
                RecordId = entity.PassportId,
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = reasonText ?? "Soft deleted passport data",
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
