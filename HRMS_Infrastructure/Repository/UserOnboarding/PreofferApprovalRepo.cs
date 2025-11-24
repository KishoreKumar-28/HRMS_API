using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserOnboarding
{
    public class PreofferApprovalRepo : IPreofferApproval
    {
        private readonly HRMSDbContext _dbContext;

        public PreofferApprovalRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #region Get Methods

        public Task<List<PreofferApproval>> GetPreofferApprovalsListAsync(
    long? preofferEmpDocId = null,
    long? preofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default)
        {
            var query = _dbContext.PreofferApprovals
                .AsNoTracking()
                .AsQueryable();

            // Apply filters early
            if (preofferApprovalId.HasValue)
                query = query.Where(p => p.PreofferApprovalId == preofferApprovalId.Value);

            if (preofferEmpDocId.HasValue)
                query = query.Where(p => p.PreofferEmpDocId == preofferEmpDocId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            if (companyId.HasValue)
                query = query.Where(p =>
                    p.PreofferEmpDoc != null &&
                    p.PreofferEmpDoc.PreofferCompanyDoc != null &&
                    p.PreofferEmpDoc.PreofferCompanyDoc.CompanyId == companyId.Value);

            // Include related entities AFTER filtering
            query = query
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(d => d.User)
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(e => e.PreofferCompanyDoc)
                        .ThenInclude(c => c.DocumentType)
                //.Include(p => p.ApprovalStatus)
                .Include(p => p.PreofferEmpDoc).ThenInclude(f=>f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery();

            return query.ToListAsync(ct);
        }

        public Task<List<PreofferApproval>> GetPreofferApprovalsAllAsync(
    Guid companyId,
    CancellationToken ct = default)
        {
            // Start with base set and apply filter safely (guard against null navigation props)
            var query = _dbContext.PreofferApprovals
                .AsNoTracking()
                .Include(x=>x.PreofferEmpDoc).ThenInclude(d=>d.User)
                .Where(x => x.PreofferEmpDoc != null
                            && x.PreofferEmpDoc.User != null
                            && x.PreofferEmpDoc.User.CompanyId == companyId);

            // Include the related entities (no duplicates)
            query = query
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(d => d.PreofferCompanyDoc)
                        .ThenInclude(c => c.DocumentType)
                .Include(p => p.Status)
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery();

            // Return the task directly (caller can await)
            return query.ToListAsync(ct);
        }
        public Task<List<PreofferApproval>> GetPreofferApprovalsUsersAsync(
   int userId,int masterId,
   CancellationToken ct = default)
        {
            // Start with base set and apply filter safely (guard against null navigation props)
            var query = _dbContext.PreofferApprovals
                .AsNoTracking()
                .Include(x => x.PreofferEmpDoc).ThenInclude(d => d.User)
                .Where(x => x.PreofferEmpDoc != null
                            && x.PreofferEmpDoc.User != null
                            && x.PreofferEmpDoc.User.TempUserId == userId);
            query = query.Where(x =>
    x.PreofferEmpDoc != null &&
    x.PreofferEmpDoc.PreofferCompanyDoc != null &&
    x.PreofferEmpDoc.PreofferCompanyDoc.DocumentType != null &&
    x.PreofferEmpDoc.PreofferCompanyDoc.DocumentType.DocumentTypeMasterId == masterId);
            // Include the related entities (no duplicates)
            query = query
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(d => d.PreofferCompanyDoc)
                        .ThenInclude(c => c.DocumentType)
                            
                .Include(p => p.Status)
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery();

            // Return the task directly (caller can await)
            return query.ToListAsync(ct);
        }


        public Task<PreofferApproval?> GetByIdAsync(
    long approvalId,
    CancellationToken ct = default)
        {
            return _dbContext.PreofferApprovals
                .Where(p => p.PreofferApprovalId == approvalId)
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(d => d.User)
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(e => e.PreofferCompanyDoc)
                        .ThenInclude(c => c.DocumentType)
                //.Include(p => p.ApprovalStatus)
                .Include(p => p.PreofferEmpDoc).ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery()      // safer than a massive join
                .FirstOrDefaultAsync(ct);
        }



        #endregion

        #region Validation

        public async Task<bool> ExistsAsync(long preofferEmpDocId, CancellationToken ct = default)
        {
            return await _dbContext.PreofferApprovals
                .AnyAsync(p => p.PreofferEmpDocId == preofferEmpDocId && p.IsActive, ct);
        }

        #endregion

        #region CRUD

        public async Task<long> AddAsync(PreofferApproval entity, CancellationToken ct = default)
        {
            await _dbContext.PreofferApprovals.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entity.PreofferApprovalId;
        }

        public async Task UpdateAsync(PreofferApproval entity, CancellationToken ct = default)
        {
            _dbContext.PreofferApprovals.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }


        

        #endregion
    }
}
