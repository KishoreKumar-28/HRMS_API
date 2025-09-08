using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class MedicalDataRepo : IMedicalData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public MedicalDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<MedicalDataDto>> GetMedicalDataListAsync(
            int? userId = null,
            int? medicalId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = from m in _hRMSDbContext.MedicalData
                        join createdByUser in _hRMSDbContext.Users on m.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on m.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        join reason in _hRMSDbContext.Reasons on m.ReasonId equals reason.ReasonId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()
                        where (!userId.HasValue || m.UserId == userId)
                           && (!medicalId.HasValue || m.MedicalId == medicalId)
                           && (!isActive.HasValue || m.IsActive == isActive)
                        select new MedicalDataDto
                        {
                            MedicalId = m.MedicalId,
                            UserId = m.UserId,
                            BloodGroup = m.BloodGroup,
                            EyePowerRight = m.EyePowerRight,
                            EyePowerLeft = m.EyePowerLeft,
                            Height = m.Height,
                            Weight = m.Weight,
                            Hospitalization = m.Hospitalization,
                            History = m.History,
                            IsActive = m.IsActive,
                            CreatedBy = m.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = m.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = m.CreatedAt,
                            EditedAt = m.EditedAt,
                            ReasonId = m.ReasonId,
                            ReasonName = reason.ReasonText
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateMedicalDataAsync(MedicalDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.");

            var entity = new MedicalDatum
            {
                UserId = dto.UserId,
                BloodGroup = dto.BloodGroup,
                EyePowerRight = dto.EyePowerRight,
                EyePowerLeft = dto.EyePowerLeft,
                Height = dto.Height,
                Weight = dto.Weight,
                Hospitalization = dto.Hospitalization,
                History = dto.History,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = dto.IsActive
            };

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            _hRMSDbContext.MedicalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "MedicalData",
                RecordId = entity.MedicalId,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = "Created new medical data",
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

        public async Task<bool> UpdateMedicalDataAsync(MedicalDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.MedicalId <= 0) throw new ArgumentException("MedicalId is required.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.");

            var entity = await _hRMSDbContext.MedicalData.FindAsync(dto.MedicalId);
            if (entity == null) throw new KeyNotFoundException($"Medical record {dto.MedicalId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.UserId = dto.UserId;
            entity.BloodGroup = dto.BloodGroup;
            entity.EyePowerRight = dto.EyePowerRight;
            entity.EyePowerLeft = dto.EyePowerLeft;
            entity.Height = dto.Height;
            entity.Weight = dto.Weight;
            entity.Hospitalization = dto.Hospitalization;
            entity.History = dto.History;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            var reason = new Reason
            {
                TableName = "MedicalData",
                RecordId = entity.MedicalId,
                OldValue = oldSnapshot,
                NewValue = newSnapshot,
                ReasonText = dto.ReasonToEdit ?? "Updated medical data",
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

        public async Task<bool> DeleteMedicalDataAsync(int medicalId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.MedicalData.FindAsync(medicalId);
            if (entity == null) throw new KeyNotFoundException($"Medical record {medicalId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "MedicalData",
                RecordId = entity.MedicalId,
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = reasonText ?? "Soft deleted medical data",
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
