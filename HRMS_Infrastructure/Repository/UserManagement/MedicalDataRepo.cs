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

        public async Task<IEnumerable<MedicalDatum>> GetListAsync(int? userId = null, int? medicalId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = _hRMSDbContext.MedicalData.AsQueryable();

            if (userId.HasValue) query = query.Where(m => m.UserId == userId.Value);
            if (medicalId.HasValue) query = query.Where(m => m.MedicalId == medicalId.Value);
            if (isActive.HasValue) query = query.Where(m => m.IsActive == isActive.Value);

            return await query.ToListAsync(ct);
        }

        public async Task<MedicalDatum?> GetByIdAsync(int medicalId, CancellationToken ct = default)
            => await _hRMSDbContext.MedicalData.FirstOrDefaultAsync(m => m.MedicalId == medicalId, ct);

        public async Task AddAsync(MedicalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.MedicalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(MedicalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.MedicalData.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }
        public IQueryable<MedicalDatum> GetMedicalDataQueryable(
    string? searchText,
    int? userId,
    int? medicalId,
    bool? isActive)
        {
            var query = _hRMSDbContext.MedicalData
                .AsNoTracking()
                .Include(m => m.User)                 // include user info
                .Include(m => m.CreatedByNavigation)  // include created by
                .Include(m => m.EditedByNavigation)   // include edited by
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(m => m.UserId == userId.Value);

            if (medicalId.HasValue)
                query = query.Where(m => m.MedicalId == medicalId.Value);

            if (isActive.HasValue)
                query = query.Where(m => m.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(m =>
                    (!string.IsNullOrEmpty(m.User.UserName) && m.User.UserName.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrEmpty(m.User.EmployeeCode) && m.User.EmployeeCode.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrEmpty(m.User.Email) && m.User.Email.ToLower().Contains(searchText))
                );
            }

            return query;
        }
        public async Task<IEnumerable<MedicalDatum>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.MedicalData
                .AsNoTracking()
                .Where(p => p.UserId == userId && p.IsActive == true)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .ToListAsync(ct);
        }
        public async Task<bool> MedicalDuplicateExistsAsync(
    int userId,
    CancellationToken ct = default)
        {
            var count = await _hRMSDbContext.MedicalData
                .AsNoTracking()
                .CountAsync(m => m.UserId == userId && m.IsActive==true, ct);

            return count > 1; // true = duplicate active record found
        }

    }
}
