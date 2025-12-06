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
    public class PostofferEmployeeDocumentRepo : IPostofferEmployeeDocument
    {
        private readonly HRMSDbContext _dbContext;

        public PostofferEmployeeDocumentRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #region Get Methods

        public async Task<IEnumerable<PostofferEmployeeDocument>> GetPostofferEmployeeDocumentsListAsync(
            int? userId = null,
            long? postofferEmpDocId = null,
            long? preofferCompanyDocId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.PostofferEmployeeDocuments
                .AsNoTracking()
                .Include(p => p.User)
                .Include(p => p.CreatedByNavigation)
                //  .Include(p => p.EditedByNavigation)
                .Include(p => p.DocStatus)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p => p.DocumentType)
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(p => p.UserId == userId.Value);

            if (postofferEmpDocId.HasValue)
                query = query.Where(p => p.PostofferEmpDocId == postofferEmpDocId.Value);

            if (preofferCompanyDocId.HasValue)
                query = query.Where(p => p.PreofferCompanyDocId == preofferCompanyDocId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            return await query.ToListAsync(ct);
        }

        public IQueryable<PostofferEmployeeDocument> GetPostofferEmployeeDocumentsQueryable(
            string? searchText,
            int? userId,
            long? preofferCompanyDocId,
            bool? isActive)
        {
            var query = _dbContext.PostofferEmployeeDocuments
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

        public async Task<PostofferEmployeeDocument?> GetByIdAsync(long postofferEmpDocId, CancellationToken ct = default)
        {
            return await _dbContext.PostofferEmployeeDocuments
                .Include(p => p.CreatedByNavigation)
                // .Include(p => p.EditedByNavigation)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p => p.DocumentType)
                .Include(p => p.DocStatus)
                .Include(p => p.Reason)
                .FirstOrDefaultAsync(p => p.PostofferEmpDocId == postofferEmpDocId && p.IsActive==true, ct);
        }

        public async Task<IEnumerable<PostofferEmployeeDocument>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await _dbContext.PostofferEmployeeDocuments
                .AsNoTracking()
                .Where(p => p.UserId == userId && p.IsActive == true)
                .Include(p => p.CreatedByNavigation)
                //  .Include(p => p.EditedByNavigation)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p => p.DocumentType).ThenInclude(p => p.DocumentTypeMaster)
                .Include(p => p.DocStatus)
                .Include(p => p.Reason)
                .Include(p=>p.User)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<PostofferEmployeeDocument>> GetByUserWithDocumentsAsync(int userId, int docMasterId, CancellationToken ct = default)
        {
            return await _dbContext.PostofferEmployeeDocuments
                .AsNoTracking()
                .Where(p => p.UserId == userId && p.IsActive == true && p.PreofferCompanyDoc.DocumentType.DocumentTypeMasterId == docMasterId)
                .Include(p => p.User)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .Include(p => p.PreofferCompanyDoc).ThenInclude(p => p.DocumentType).ThenInclude(p => p.DocumentTypeMaster)
                .Include(p => p.DocStatus)
                .Include(p => p.Reason)
                .Include(p => p.PostofferApprovals).ThenInclude(x => x.Status)               
                .ToListAsync(ct);
        }


        #endregion

        #region Validation

        public async Task<bool> ExistsAsync(long preofferCompanyDocId, int userId, CancellationToken ct = default)
        {
            return await _dbContext.PostofferEmployeeDocuments
                .AnyAsync(p => p.PreofferCompanyDocId == preofferCompanyDocId &&
                               p.UserId == userId &&
                               p.IsActive == true, ct);
        }

        #endregion

        #region CRUD

        public async Task<long> AddAsync(PostofferEmployeeDocument entity, CancellationToken ct = default)
        {
            await _dbContext.PostofferEmployeeDocuments.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entity.PostofferEmpDocId;
        }

        public async Task UpdateAsync(PostofferEmployeeDocument entity, CancellationToken ct = default)
        {
            _dbContext.PostofferEmployeeDocuments.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }

        #endregion
    }
}
