using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class DrivingDataRepo : IDrivingData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public DrivingDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<DrivingDataDto>> GetDrivingDataListAsync(
            int? userId = null,
            int? dlId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = from d in _hRMSDbContext.DrivingData
                        join createdByUser in _hRMSDbContext.Users on d.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on d.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        join reason in _hRMSDbContext.Reasons on d.ReasonId equals reason.ReasonId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()
                        where (!userId.HasValue || d.UserId == userId)
                           && (!dlId.HasValue || d.Dlid == dlId)
                           && (!isActive.HasValue || d.IsActive == isActive)
                        select new DrivingDataDto
                        {
                            Dlid = d.Dlid,
                            UserId = d.UserId,
                            HasLicense = d.HasLicense,
                            TwoWheeler = d.TwoWheeler,
                            FourWheeler = d.FourWheeler,
                            National = d.National,
                            International = d.International,
                            LicenseNo = d.LicenseNo,
                            PlaceOfIssue = d.PlaceOfIssue,
                            ValidMonth = d.ValidMonth,
                            ValidYear = d.ValidYear,
                            IsActive = d.IsActive,
                            CreatedBy = d.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = d.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = d.CreatedAt,
                            EditedAt = d.EditedAt,
                            ReasonId = d.ReasonId,
                            ReasonName = reason.ReasonText
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateDrivingDataAsync(DrivingDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.", nameof(dto.CreatedBy));

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Step 1: Create driving data entity
                var entity = new DrivingDatum
                {
                    UserId = dto.UserId,
                    HasLicense = dto.HasLicense,
                    TwoWheeler = dto.TwoWheeler,
                    FourWheeler = dto.FourWheeler,
                    National = dto.National,
                    International = dto.International,
                    LicenseNo = dto.LicenseNo,
                    PlaceOfIssue = dto.PlaceOfIssue,
                    ValidMonth = dto.ValidMonth,
                    ValidYear = dto.ValidYear,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = dto.IsActive
                };

                _hRMSDbContext.DrivingData.Add(entity);
                await _hRMSDbContext.SaveChangesAsync(ct); // generates Dlid

                // Step 2: Create reason log
                var reason = new Reason
                {
                    TableName = nameof(DrivingDatum),
                    RecordId = entity.Dlid,
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(new
                    {
                        entity.UserId,
                        entity.HasLicense,
                        entity.TwoWheeler,
                        entity.FourWheeler,
                        entity.National,
                        entity.International,
                        entity.LicenseNo,
                        entity.PlaceOfIssue,
                        entity.ValidMonth,
                        entity.ValidYear,
                        entity.IsActive
                    }),
                    ReasonText = "Created new driving data",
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

        public async Task<bool> UpdateDrivingDataAsync(DrivingDatumInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.Dlid <= 0) throw new ArgumentException("Dlid is required.", nameof(dto.Dlid));
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

            var entity = await _hRMSDbContext.DrivingData.FindAsync(new object[] { dto.Dlid }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Driving record with ID {dto.Dlid} not found.");

            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.Dlid,
                entity.UserId,
                entity.HasLicense,
                entity.TwoWheeler,
                entity.FourWheeler,
                entity.National,
                entity.International,
                entity.LicenseNo,
                entity.PlaceOfIssue,
                entity.ValidMonth,
                entity.ValidYear,
                entity.IsActive
            });

            // Apply updates
            entity.UserId = dto.UserId;
            entity.HasLicense = dto.HasLicense;
            entity.TwoWheeler = dto.TwoWheeler;
            entity.FourWheeler = dto.FourWheeler;
            entity.National = dto.National;
            entity.International = dto.International;
            entity.LicenseNo = dto.LicenseNo;
            entity.PlaceOfIssue = dto.PlaceOfIssue;
            entity.ValidMonth = dto.ValidMonth;
            entity.ValidYear = dto.ValidYear;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.Dlid,
                entity.UserId,
                entity.HasLicense,
                entity.TwoWheeler,
                entity.FourWheeler,
                entity.National,
                entity.International,
                entity.LicenseNo,
                entity.PlaceOfIssue,
                entity.ValidMonth,
                entity.ValidYear,
                entity.IsActive
            });

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Reason log
                var reason = new Reason
                {
                    TableName = nameof(DrivingDatum),
                    RecordId = entity.Dlid,
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    ReasonText = dto.ReasonToEdit ?? "Updated driving data",
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.Reasons.Add(reason);

                // Save entity + reason in one go
                await _hRMSDbContext.SaveChangesAsync(ct);

                // Link ReasonId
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


        public async Task<bool> DeleteDrivingDataAsync(int dlId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.DrivingData.FindAsync(dlId);
            if (entity == null) throw new KeyNotFoundException($"Driving record {dlId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "DrivingData",
                RecordId = entity.Dlid,
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = reasonText ?? "Soft deleted driving data",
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
