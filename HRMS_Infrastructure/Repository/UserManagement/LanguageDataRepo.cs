using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using HRMS_Infrastructure.Interfaces.StatusRepo;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class LanguageDataRepo : ILanguageData
    {
        private readonly HRMSDbContext _dbContext;
       

        public LanguageDataRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
         
        }

        public async Task<(IEnumerable<LanguageDatum> LanguageData, int TotalCount)> GetLanguageDataListAsync(
     int? userId = null,
     int? languageDataId = null,
     bool? isActive = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            var query = _dbContext.LanguageData
                .Include(l => l.CreatedByNavigation)
                .Include(l => l.EditedByNavigation)
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(l => l.UserId == userId.Value);

            if (languageDataId.HasValue)
                query = query.Where(l => l.LanguageDataId == languageDataId.Value);

            if (isActive.HasValue)
                query = query.Where(l => l.IsActive == isActive.Value);

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderBy(l => l.LanguageDataId) // can adjust ordering if needed
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
        }


        public async Task<LanguageDatum?> GetByIdAsync(int languageDataId, CancellationToken ct = default)
        {
            return await _dbContext.LanguageData.FindAsync(new object[] { languageDataId }, ct);
        }

        public async Task SaveAsync(LanguageDatum entity, CancellationToken ct = default)
        {
            await _dbContext.LanguageData.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(LanguageDatum entity, CancellationToken ct = default)
        {
            _dbContext.LanguageData.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(LanguageDatum entity, CancellationToken ct = default)
        {
            entity.IsActive = false; // Soft delete
            _dbContext.LanguageData.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        public IQueryable<LanguageDatum> GetLanguageDataQueryable(
    string? searchText,
    int? userId,
    int? languageDataId,
    bool? isActive)
        {
            var query = _dbContext.LanguageData
                .AsNoTracking()
                .Include(l => l.User)                  // user navigation property
                .Include(l => l.CreatedByNavigation)   // created by
                .Include(l => l.EditedByNavigation) 
                .Include(l=>l.Status)
                .Include(l=>l.Language)
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(l => l.UserId == userId.Value);

            if (languageDataId.HasValue)
                query = query.Where(l => l.LanguageDataId == languageDataId.Value);

            if (isActive.HasValue)
                query = query.Where(l => l.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(l =>
                   
                    // User fields
                    (l.User != null && !string.IsNullOrEmpty(l.User.UserName) && l.User.UserName.ToLower().Contains(searchText)) ||
                    (l.User != null && !string.IsNullOrEmpty(l.User.EmployeeCode) && l.User.EmployeeCode.ToLower().Contains(searchText)) ||
                    (l.User != null && !string.IsNullOrEmpty(l.User.Email) && l.User.Email.ToLower().Contains(searchText)) ||
                    (l.Language != null && !string.IsNullOrEmpty(l.Language.LanguageName) && l.Language.LanguageName.ToLower().Contains(searchText)) 
                );
            }

            return query;
        }

        public async Task<bool> ExistsAsync(int UserId,int LanguageId, CancellationToken ct)
        {
            return await _dbContext.LanguageData.AnyAsync(u =>
                          u.UserId == UserId && u.LanguageId == LanguageId && u.IsActive == true, ct);
        }

        
    }
}
