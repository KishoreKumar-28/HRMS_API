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
        private readonly HRMSDbContext _dbContext;

        public DrivingDataRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<DrivingDataDto>> GetDrivingDataListAsync(
     int? userId = null,
     int? dlId = null,
     bool? isActive = null,
     CancellationToken ct = default)
        {
            var query = from d in _dbContext.DrivingData
                        join createdByUser in _dbContext.Users on d.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _dbContext.Users on d.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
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
                            ReasonId = d.ReasonId
                        };

            return await query.ToListAsync(ct);
        }


        public async Task<DrivingDatum?> GetByIdAsync(int dlId, CancellationToken ct = default)
        {
            return await _dbContext.DrivingData.FindAsync(new object[] { dlId }, ct);
        }

        public async Task SaveAsync(DrivingDatum entity, CancellationToken ct = default)
        {
            await _dbContext.DrivingData.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(DrivingDatum entity, CancellationToken ct = default)
        {
            _dbContext.DrivingData.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

      
        public async Task DeleteAsync(DrivingDatum entity, CancellationToken ct = default)
        {
            entity.IsActive = false; // Soft delete
            _dbContext.DrivingData.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
