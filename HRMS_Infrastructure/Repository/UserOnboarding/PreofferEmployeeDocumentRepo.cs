using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Preoffer
{
    public class PreofferEmployeeDocumentsRepo : IPreofferEmployeeDocument
    {
        private readonly HRMSDbContext _dbContext;

        public PreofferEmployeeDocumentsRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #region Get Methods

        public async Task<IEnumerable<PreofferEmployeeDocument>> GetPreofferEmployeeDocumentsListAsync(
            int? userId = null,
            long? preofferEmpDocId = null,
            long? preofferCompanyDocId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.PreofferEmployeeDocuments
                .AsNoTracking()
                .Include(p => p.User)
                .Include(p => p.CreatedByNavigation)
              //  .Include(p => p.EditedByNavigation)
                .Include(p => p.DocStatus)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p => p.DocumentType)
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(p => p.UserId == userId.Value);

            if (preofferEmpDocId.HasValue)
                query = query.Where(p => p.PreofferEmpDocId == preofferEmpDocId.Value);

            if (preofferCompanyDocId.HasValue)
                query = query.Where(p => p.PreofferCompanyDocId == preofferCompanyDocId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            return await query.ToListAsync(ct);
        }

        public IQueryable<PreofferEmployeeDocument> GetPreofferEmployeeDocumentsQueryable(
            string? searchText,
            int? userId,
            long? preofferCompanyDocId,
            bool? isActive)
        {
            var query = _dbContext.PreofferEmployeeDocuments
                .AsNoTracking()
                .Include(p => p.CreatedByNavigation)
               // .Include(p => p.EditedByNavigation)
                .Include(p => p.DocStatus)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p => p.DocumentType)
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(p => p.UserId == userId.Value);

            if (preofferCompanyDocId.HasValue)
                query = query.Where(p => p.PreofferCompanyDocId == preofferCompanyDocId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var pattern = $"%{searchText.ToLower()}%";
                query = query.Where(p =>
                    EF.Functions.Like(p.FilePath.ToLower(), pattern));
            }

            return query;
        }

        public async Task<PreofferEmployeeDocument?> GetByIdAsync(long preofferEmpDocId, CancellationToken ct = default)
        {
            return await _dbContext.PreofferEmployeeDocuments
                .Include(p => p.CreatedByNavigation)
               // .Include(p => p.EditedByNavigation)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p => p.DocumentType)
                .Include(p => p.DocStatus)
                .Include(p=>p.Reason)
                .FirstOrDefaultAsync(p => p.PreofferEmpDocId == preofferEmpDocId, ct);
        }

        public async Task<IEnumerable<PreofferEmployeeDocument>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await _dbContext.PreofferEmployeeDocuments
                .AsNoTracking()
                .Where(p => p.UserId == userId && p.IsActive == true)
                .Include(p => p.CreatedByNavigation)
              //  .Include(p => p.EditedByNavigation)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p=>p.DocumentType).ThenInclude(p=>p.DocumentTypeMaster)
                .Include(p => p.DocStatus)
                .Include(p => p.Reason)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<PreofferEmployeeDocument>> GetByUserWithDocumentsAsync(int userId,int docMasterId, CancellationToken ct = default)
        {
            return await _dbContext.PreofferEmployeeDocuments
                .AsNoTracking()
                .Where(p => p.UserId == userId && p.IsActive == true && p.PreofferCompanyDoc.DocumentType.DocumentTypeMasterId == docMasterId)
                .Include(p => p.CreatedByNavigation)
             //   .Include(p => p.EditedByNavigation)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p => p.DocumentType).ThenInclude(p => p.DocumentTypeMaster)
                .Include(p => p.DocStatus)
                .Include(p => p.Reason)
                .ToListAsync(ct);
        }


        #endregion

        #region Validation

        public async Task<bool> ExistsAsync(long preofferCompanyDocId, int userId, CancellationToken ct = default)
        {
            return await _dbContext.PreofferEmployeeDocuments
                .AnyAsync(p => p.PreofferCompanyDocId == preofferCompanyDocId &&
                               p.UserId == userId &&
                               p.IsActive == true, ct);
        }

        #endregion

        #region CRUD

        public async Task<long> AddAsync(PreofferEmployeeDocument entity, CancellationToken ct = default)
        {
            await _dbContext.PreofferEmployeeDocuments.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entity.PreofferEmpDocId;
        }

        public async Task UpdateAsync(PreofferEmployeeDocument entity, CancellationToken ct = default)
        {
            _dbContext.PreofferEmployeeDocuments.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _dbContext.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }
        #endregion
    }
}
