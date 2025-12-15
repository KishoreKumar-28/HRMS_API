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

        public async Task<(IEnumerable<DrivingDatum> DrivingData, int TotalCount)> GetDrivingDataListAsync(
     int? userId = null,
     int? dlId = null,
     bool? isActive = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            var query = _dbContext.DrivingData
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .AsQueryable();
            
            query = query
       .Where(m => m.HasLicense == true);

            if (userId.HasValue)
                query = query.Where(d => d.UserId == userId.Value);

            if (dlId.HasValue)
                query = query.Where(d => d.Dlid == dlId.Value);

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderBy(d => d.Dlid) // you can change ordering as needed
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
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
        public IQueryable<DrivingDatum> GetDrivingDataQueryable(
     string? searchText = null,
     int? userId = null,
     int? dlId = null,
     bool? isActive = null)
        {
            var query = _dbContext.DrivingData
                .AsNoTracking()
                .Include(d => d.User)                 // user navigation property
                .Include(d => d.CreatedByNavigation)  // created by
                .Include(d => d.EditedByNavigation)   // edited by
                .Where(m => m.HasLicense == true)     // Filter for HasLicense
                .AsQueryable();

            query = query
      .Where(m => m.HasLicense == true);
            if (userId.HasValue)
                query = query.Where(d => d.UserId == userId.Value);

            if (dlId.HasValue)
                query = query.Where(d => d.Dlid == dlId.Value);

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(d =>
                    (d.User != null && !string.IsNullOrEmpty(d.User.UserName) && d.User.UserName.ToLower().Contains(searchText)) ||
                    (d.User != null && !string.IsNullOrEmpty(d.User.EmployeeCode) && d.User.EmployeeCode.ToLower().Contains(searchText)) ||
                    (d.User != null && !string.IsNullOrEmpty(d.User.Email) && d.User.Email.ToLower().Contains(searchText))
                );
            }

            return query;
        }

        public async Task<IEnumerable<DrivingDatum>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await _dbContext.DrivingData              
                .Where(p => p.UserId == userId && p.IsActive == true) 
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .ToListAsync(ct);
        }
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<bool> IsDuplicateLicenseAsync(DrivingDatumInDto dto, CancellationToken ct = default)
        {
            var licenseNo = dto.LicenseNo?.Trim().ToLower();

            return await _dbContext.DrivingData
                .AsNoTracking()
                .AnyAsync(m =>
                    m.IsActive == true &&
                    m.UserId == dto.UserId &&
                    (
                        (m.LicenseNo == null && licenseNo == null) || 
                        (m.LicenseNo != null && m.LicenseNo.ToLower() == licenseNo) 
                    ),
                    ct);
        }

    }
}
