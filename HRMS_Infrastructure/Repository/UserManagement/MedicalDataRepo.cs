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
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.", nameof(dto.CreatedBy));

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Step 1: Create medical data entity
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

                _hRMSDbContext.MedicalData.Add(entity);
                await _hRMSDbContext.SaveChangesAsync(ct); // generates MedicalId

                // Step 2: Create reason log
                var reason = new Reason
                {
                    TableName = nameof(MedicalDatum),
                    RecordId = entity.MedicalId,
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(new
                    {
                        entity.UserId,
                        entity.BloodGroup,
                        entity.EyePowerRight,
                        entity.EyePowerLeft,
                        entity.Height,
                        entity.Weight,
                        entity.Hospitalization,
                        entity.History,
                        entity.IsActive
                    }),
                    ReasonText = "Created new medical data",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Step 3: Save reason + reason link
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

        public async Task<bool> UpdateMedicalDataAsync(MedicalDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.MedicalId <= 0) throw new ArgumentException("MedicalId is required.", nameof(dto.MedicalId));
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

            var entity = await _hRMSDbContext.MedicalData.FindAsync(new object[] { dto.MedicalId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Medical record with ID {dto.MedicalId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.MedicalId,
                entity.UserId,
                entity.BloodGroup,
                entity.EyePowerRight,
                entity.EyePowerLeft,
                entity.Height,
                entity.Weight,
                entity.Hospitalization,
                entity.History,
                entity.IsActive
            });

            // Apply updates
            entity.UserId = dto.UserId;
            entity.BloodGroup = dto.BloodGroup;
            entity.EyePowerRight = dto.EyePowerRight;
            entity.EyePowerLeft = dto.EyePowerLeft;
            entity.Height = dto.Height;
            entity.Weight = dto.Weight;
            entity.Hospitalization = dto.Hospitalization;
            entity.History = dto.History;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.MedicalId,
                entity.UserId,
                entity.BloodGroup,
                entity.EyePowerRight,
                entity.EyePowerLeft,
                entity.Height,
                entity.Weight,
                entity.Hospitalization,
                entity.History,
                entity.IsActive
            });

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Add reason in the same unit of work
                var reason = new Reason
                {
                    TableName = nameof(MedicalDatum),
                    RecordId = entity.MedicalId,
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    ReasonText = dto.ReasonToEdit ?? "Updated medical data",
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


        public async Task<bool> DeleteMedicalDataAsync(int medicalId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.MedicalData.FindAsync(new object[] { medicalId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Medical record with ID {medicalId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.MedicalId,
                entity.UserId,
                entity.BloodGroup,
                entity.EyePowerRight,
                entity.EyePowerLeft,
                entity.Height,
                entity.Weight,
                entity.Hospitalization,
                entity.History,
                entity.IsActive
            });

            // Soft delete
            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.MedicalId,
                entity.UserId,
                entity.BloodGroup,
                entity.EyePowerRight,
                entity.EyePowerLeft,
                entity.Height,
                entity.Weight,
                entity.Hospitalization,
                entity.History,
                entity.IsActive
            });

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Create reason log
                var reason = new Reason
                {
                    TableName = nameof(MedicalDatum),
                    RecordId = entity.MedicalId,
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    ReasonText = string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted medical data" : reasonText,
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Save entity update + reason together
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Link reason back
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
