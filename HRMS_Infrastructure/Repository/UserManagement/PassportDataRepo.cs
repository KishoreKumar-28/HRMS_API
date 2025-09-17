using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class PassportDataRepo : IPassportData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public PassportDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<PassportDatum>> GetPassportDataListAsync(
            int? userId = null,
            int? passportId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = _hRMSDbContext.PassportData.AsQueryable();

            if (userId.HasValue)
                query = query.Where(p => p.UserId == userId);

            if (passportId.HasValue)
                query = query.Where(p => p.PassportId == passportId);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive);

            return await query
                .Include(p => p.User) 
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .ToListAsync(ct);
        }

        public async Task<PassportDatum?> GetByIdAsync(int passportId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PassportData.FindAsync(new object[] { passportId }, ct);
        }

        public async Task<bool> ExistsAsync(string passportNumber, int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PassportData.AnyAsync(p =>
                p.PassportNumber == passportNumber && p.UserId == userId, ct);
        }

        public async Task<int> AddAsync(PassportDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.PassportData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
            return entity.PassportId;
        }

        public async Task UpdateAsync(PassportDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.PassportData.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

    }
}
