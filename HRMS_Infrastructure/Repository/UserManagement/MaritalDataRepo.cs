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

        public async Task<IEnumerable<MaritalDataDto>> GetMaritalDataListAsync(int? userId = null, int? maritalInfoId = null)
        {
            var query = from m in _hRMSDbContext.MaritalData
                        join addedByUser in _hRMSDbContext.Users on m.CreatedBy equals addedByUser.UserId into addedByGroup
                        from addedByUser in addedByGroup.DefaultIfEmpty()

                        join editedByUser in _hRMSDbContext.Users on m.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()

                        join reason in _hRMSDbContext.Reasons on m.ReasonId equals reason.ReasonId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()

                        where (!userId.HasValue || m.UserId == userId)
                           && (!maritalInfoId.HasValue || m.MaritalInfoId == maritalInfoId)

                        select new MaritalDataDto
                        {
                            MaritalInfoId = m.MaritalInfoId,
                            UserId = m.UserId,
                            MaritalStatus = m.MaritalStatus,
                            WeddingDate = m.WeddingDate,
                            AddedBy = m.CreatedBy,
                            AddedByName = addedByUser.UserName,
                            EditedBy = m.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = m.CreatedAt,
                            EditedAt = m.EditedAt,
                            ReasonId = m.ReasonId,
                            ReasonName = reason.ReasonText
                        };

            return await query.ToListAsync();
        }

        public async Task<bool> CreateMaritalDataAsync(MaritalDatumInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (!dto.AddedBy.HasValue || dto.AddedBy <= 0)
                throw new ArgumentException("AddedBy is required for creating marital data.");

            var entity = new MaritalDatum
            {
                UserId = dto.UserId,
                MaritalStatus = dto.MaritalStatus,
                WeddingDate = dto.WeddingDate,
                CreatedBy = dto.AddedBy,
                CreatedAt = DateTime.UtcNow
            };

            _hRMSDbContext.MaritalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync();

            var reason = new Reason
            {
                TableName = "MaritalData",
                RecordId = entity.MaritalInfoId,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                ReasonText = "Created new marital data",
                EditBy = dto.AddedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync();

            entity.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateMaritalDataAsync(MaritalDatumInDto dto)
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

            await _hRMSDbContext.SaveChangesAsync();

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
            await _hRMSDbContext.SaveChangesAsync();

            entity.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync();

            return true;
        }
    }
}
