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

        public async Task<IEnumerable<MaritalDatum>> GetListAsync(int? userId = null, int? maritalInfoId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = _hRMSDbContext.MaritalData.AsQueryable();
            if (userId.HasValue) query = query.Where(m => m.UserId == userId.Value);
            if (maritalInfoId.HasValue) query = query.Where(m => m.MaritalInfoId == maritalInfoId.Value);
            if (isActive.HasValue) query = query.Where(m => m.IsActive == isActive.Value);

            return await query.ToListAsync(ct);
        }

        public async Task<MaritalDatum?> GetByIdAsync(int maritalInfoId, CancellationToken ct = default)
            => await _hRMSDbContext.MaritalData.FirstOrDefaultAsync(m => m.MaritalInfoId == maritalInfoId, ct);

        public async Task AddAsync(MaritalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.MaritalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(MaritalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.MaritalData.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }
        public IQueryable<MaritalDatum> GetMaritalDataQueryable(
    string? searchText,
    int? userId,
    int? maritalInfoId,
    bool? isActive)
        {
            var query = _hRMSDbContext.MaritalData
                .AsNoTracking()
                .Include(m=>m.MaritalStatus)      // marital status navigation property
                .Include(m => m.User)                 // user navigation property
                .Include(m => m.CreatedByNavigation)  // created by
                .Include(m => m.EditedByNavigation)   // edited by
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(m => m.UserId == userId.Value);

            if (maritalInfoId.HasValue)
                query = query.Where(m => m.MaritalInfoId == maritalInfoId.Value);

            if (isActive.HasValue)
                query = query.Where(m => m.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(m =>
                    (m.User != null && !string.IsNullOrEmpty(m.User.UserName) && m.User.UserName.ToLower().Contains(searchText)) ||
                    (m.User != null && !string.IsNullOrEmpty(m.User.EmployeeCode) && m.User.EmployeeCode.ToLower().Contains(searchText)) ||
                    (m.User != null && !string.IsNullOrEmpty(m.User.Email) && m.User.Email.ToLower().Contains(searchText))
                );
            }

            return query;
        }

        public async Task<bool> MaritalDuplicateExistsAsync(
    int userId,
   
    CancellationToken ct = default)
        {
            return await _hRMSDbContext.MaritalData
                .AsNoTracking()
                .AnyAsync(m => m.UserId == userId &&
                                 m.IsActive==true, ct);

        }


    }
}
