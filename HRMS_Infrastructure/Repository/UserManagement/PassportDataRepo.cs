using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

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
        public IQueryable<PassportDatum> GetPassportDataQueryable(
    string? searchText,
    int? userId,
    int? passportId,
    bool? isActive)
        {
            var query = _hRMSDbContext.PassportData
                .AsNoTracking()
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsQueryable();
            
            query = _hRMSDbContext.PassportData
        .Where(m => m.HasPassport == true);

            if (userId.HasValue)
                query = query.Where(p => p.UserId == userId.Value);

            if (passportId.HasValue)
                query = query.Where(p => p.PassportId == passportId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);


            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var pattern = $"%{searchText}%";

                query = query.Where(p =>
                    (!string.IsNullOrWhiteSpace(p.PassportNumber) && EF.Functions.Like(p.PassportNumber.ToLower(), pattern)) ||
                    (!string.IsNullOrWhiteSpace(p.Name) && EF.Functions.Like(p.Name.ToLower(), pattern)) ||
                    (!string.IsNullOrWhiteSpace(p.PlaceOfIssue) && EF.Functions.Like(p.PlaceOfIssue.ToLower(), pattern))
                );
            }

            return query;
        }

        public async Task<PassportDatum?> GetByIdAsync(int passportId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PassportData.FindAsync(new object[] { passportId }, ct);
        }

        public async Task<bool> ExistsAsync(string passportNumber, int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PassportData.AnyAsync(p =>
                p.PassportNumber == passportNumber && p.UserId == userId && p.IsActive==true, ct);
        }
        public async Task<bool> ExcludeExistAsync(
    string passportNumber,
    int? excludeUserId = null,
    CancellationToken ct = default)
        {
            var query = _hRMSDbContext.PassportData.AsNoTracking()
                .Where(u => u.PassportNumber == passportNumber);

            if (excludeUserId is int id)
                query = query.Where(u => u.UserId != id);

            return await query.AnyAsync(ct);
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
        public async Task<IEnumerable<PassportDatum>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PassportData
                .Where(p => p.UserId == userId && p.IsActive == true) // only active, remove if you want all
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .ToListAsync(ct);
        }
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _hRMSDbContext.SaveChangesAsync(ct);
        }

       
    }
}
