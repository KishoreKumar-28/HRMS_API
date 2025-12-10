using HRMS_Domain.Constants;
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
    public class PostofferApprovalRepo : IPostofferApproval
    {
        private readonly HRMSDbContext _dbContext;

        public PostofferApprovalRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #region Get Methods

        public Task<List<PostofferApproval>> GetPostofferApprovalsListAsync(
    long? postofferEmpDocId = null,
    long? postofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default)
        {
            var query = _dbContext.PostofferApprovals
                .AsNoTracking()
                .AsQueryable();

            // Apply filters early
            if (postofferApprovalId.HasValue)
                query = query.Where(p => p.PostofferApprovalId == postofferApprovalId.Value);

            if (postofferEmpDocId.HasValue)
                query = query.Where(p => p.PostofferEmpDocId == postofferEmpDocId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            if (companyId.HasValue)
                query = query.Where(p =>
                    p.PostofferEmpDoc != null &&
                    p.PostofferEmpDoc.PreofferCompanyDoc != null &&
                    p.PostofferEmpDoc.PreofferCompanyDoc.CompanyId == companyId.Value);

            // Include related entities AFTER filtering
            query = query
                .Include(p => p.Status)
                .Include(p => p.PostofferEmpDoc)
                    .ThenInclude(d => d.User)
                .Include(p => p.PostofferEmpDoc)
                    .ThenInclude(e => e.PreofferCompanyDoc)
                        .ThenInclude(c => c.DocumentType)
                //.Include(p => p.ApprovalStatus)
                .Include(p => p.PostofferEmpDoc).ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery();

            return query.ToListAsync(ct);
        }

        //    public Task<List<PreofferApproval>> GetPreofferApprovalsAllAsync(
        //Guid companyId, string? searchText = null,
        //CancellationToken ct = default)
        //    {
        //        // Start with base set and apply filter safely (guard against null navigation props)
        //        var query = _dbContext.PreofferApprovals
        //            .AsNoTracking()
        //            .Include(x=>x.PreofferEmpDoc).ThenInclude(d=>d.User).ThenInclude(u=>u.Candidate)
        //            .Where(x => x.PreofferEmpDoc != null
        //                        && x.PreofferEmpDoc.User != null
        //                        && x.PreofferEmpDoc.User.CompanyId == companyId);

        //        // Include the related entities (no duplicates)
        //        query = query
        //            .Include(p => p.PreofferEmpDoc)
        //                .ThenInclude(d => d.PreofferCompanyDoc)
        //                    .ThenInclude(c => c.DocumentType)
        //            .Include(p => p.Status)
        //            .Include(p => p.PreofferEmpDoc)
        //                .ThenInclude(f => f.DocStatus)
        //            .Include(p => p.CreatedByNavigation)
        //            .Include(p => p.EditedByNavigation)
        //            .AsSplitQuery();

        //        // Return the task directly (caller can await)
        //        return query.ToListAsync(ct);
        //    }

        public Task<List<PostofferApproval>> GetPostofferApprovalsAllAsync(
    Guid companyId,
    string? searchText = null,
    CancellationToken ct = default)
        {
            // Base query with required includes and guard on company
            var query = _dbContext.PostofferApprovals
                .AsNoTracking()
                .Include(x => x.PostofferEmpDoc).ThenInclude(d => d.User).ThenInclude(v=>v.TempUser).ThenInclude(w=>w.Candidate).ThenInclude(x=>x.Mrf)
                .Include(p => p.PostofferEmpDoc).ThenInclude(d => d.PreofferCompanyDoc).ThenInclude(c => c.DocumentType)
                .Include(p => p.Status)
                .Include(p => p.PostofferEmpDoc).ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery()
                .Where(x => x.PostofferEmpDoc != null
                            && x.PostofferEmpDoc.User != null
                            && x.PostofferEmpDoc.User.CompanyId == companyId)
                .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var st = searchText.Trim();
                var stLower = st.ToLower();

                // Try parse numeric MRF id search (avoid ToString in expression which is not always translatable)
                bool isNumeric = long.TryParse(st, out var mrfSearch);

                query = query.Where(p =>
                    // If numeric search and candidate.Mrfid matches
                    (p.PostofferEmpDoc != null
                                 && p.PostofferEmpDoc.User != null                               
                                 && p.PostofferEmpDoc.User.EmployeeCode.ToLower().Contains(stLower))
                    ||
                    // Candidate name contains
                    (p.PostofferEmpDoc != null
                     && p.PostofferEmpDoc.User != null                 
                     && p.PostofferEmpDoc.User.Email.ToLower().Contains(stLower))
                    ||
                    // DocStatus name contains (guarded)
                    (p.PostofferEmpDoc != null
                     && p.PostofferEmpDoc.DocStatus != null
                     && p.PostofferEmpDoc.DocStatus.StatusAction != null
                     && p.PostofferEmpDoc.DocStatus.StatusAction.ToLower().Contains(stLower))
                    ||
                    // Approval/overall status name contains (guarded)
                    (p.Status != null
                     && p.Status.StatusAction != null
                     && p.Status.StatusAction.ToLower().Contains(stLower))
                );
            }

            // Materialize at the end
            return query.ToListAsync(ct);
        }

        public Task<List<PostofferApproval>> GetPostofferApprovalsUsersAsync(
   int userId, int masterId,
   CancellationToken ct = default)
        {
            // Start with base set and apply filter safely (guard against null navigation props)
            var query = _dbContext.PostofferApprovals
                .AsNoTracking()
                .Include(x => x.PostofferEmpDoc).ThenInclude(d => d.User)
                .Where(x => x.PostofferEmpDoc != null
                            && x.PostofferEmpDoc.User != null
                            && x.PostofferEmpDoc.User.UserId == userId);
            query = query.Where(x =>
    x.PostofferEmpDoc != null &&
    x.PostofferEmpDoc.PreofferCompanyDoc != null &&
    x.PostofferEmpDoc.PreofferCompanyDoc.DocumentType != null &&
    x.PostofferEmpDoc.PreofferCompanyDoc.DocumentType.DocumentTypeMasterId == masterId);
            // Include the related entities (no duplicates)
            query = query
                .Include(p => p.PostofferEmpDoc)
                    .ThenInclude(d => d.PreofferCompanyDoc)
                        .ThenInclude(c => c.DocumentType)

                .Include(p => p.Status)
                .Include(p => p.PostofferEmpDoc)
                    .ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery();

            // Return the task directly (caller can await)
            return query.ToListAsync(ct);
        }


        public Task<PostofferApproval?> GetByIdAsync(
    long approvalId,
    CancellationToken ct = default)
        {
            return _dbContext.PostofferApprovals
                .Where(p => p.PostofferApprovalId == approvalId)
                .Include(p => p.PostofferEmpDoc)
                    .ThenInclude(d => d.User)
                .Include(p => p.PostofferEmpDoc)
                    .ThenInclude(e => e.PreofferCompanyDoc)
                        .ThenInclude(c => c.DocumentType)
                //.Include(p => p.ApprovalStatus)
                .Include(p => p.PostofferEmpDoc).ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery()      // safer than a massive join
                .FirstOrDefaultAsync(ct);
        }

        public Task<PostofferApproval?> GetByEmpDocIdAsync(
    long empDocId,
    CancellationToken ct = default)
        {
            return _dbContext.PostofferApprovals
                .Where(p => p.PostofferEmpDocId == empDocId && p.IsActive == true)
                .Include(p => p.PostofferEmpDoc)
                    .ThenInclude(d => d.User)
                .Include(p => p.PostofferEmpDoc)
                    .ThenInclude(e => e.PreofferCompanyDoc)
                        .ThenInclude(c => c.DocumentType)
                //.Include(p => p.ApprovalStatus)
                .Include(p => p.PostofferEmpDoc).ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery()      // safer than a massive join
                .FirstOrDefaultAsync(ct);
        }


        #endregion

        #region Validation

        public async Task<bool> ExistsAsync(long postofferEmpDocId, CancellationToken ct = default)
        {
            return await _dbContext.PostofferApprovals
                .AnyAsync(p => p.PostofferEmpDocId == postofferEmpDocId && p.IsActive, ct);
        }

        #endregion

        #region CRUD

        public async Task<long> AddAsync(PostofferApproval entity, CancellationToken ct = default)
        {
            await _dbContext.PostofferApprovals.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entity.PostofferApprovalId;
        }

        public async Task UpdateAsync(PostofferApproval entity, CancellationToken ct = default)
        {
            _dbContext.PostofferApprovals.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> GetPreofferCompanyDocumentCount(Guid companyId, string type, CancellationToken ct = default)
        {
            return await _dbContext.PreofferCompanyDocuments
                .AsNoTracking()
                .Include(p => p.DocumentType).ThenInclude(d => d.DocumentTypeMaster)
                .Where(p => p.CompanyId == companyId && p.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower() && p.IsActive == true && p.IsRequired == true)
                .CountAsync(ct);
        }
        public async Task<int> GetPostofferEmployeeDocumentCount(Guid companyId, string type, int userId, CancellationToken ct = default)
        {
            return await _dbContext.PostofferEmployeeDocuments
                .AsNoTracking()
                .Include(x => x.PreofferCompanyDoc)
                .ThenInclude(p => p.DocumentType).ThenInclude(d => d.DocumentTypeMaster)
                .Where(x => x.UserId == userId && x.PreofferCompanyDoc.CompanyId == companyId && x.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower() && x.IsActive == true && x.PreofferCompanyDoc.IsRequired == true)
                .CountAsync(ct);
        }

        public async Task<bool> CheckAllEmployeeDocumentStatusProvided(
            int userId,
            Guid companyId,
            string type,
            CancellationToken ct = default)
        {
            // Fetch employee documents relevant to the type, company & user
            var employeeDocs = await _dbContext.PostofferEmployeeDocuments
                .AsNoTracking()
                .Include(x => x.DocStatus) // Status table (StatusAction)
                .Include(x => x.PreofferCompanyDoc)
                    .ThenInclude(p => p.DocumentType)
                        .ThenInclude(d => d.DocumentTypeMaster)
                .Where(x => x.UserId == userId
                            && x.IsActive
                            && x.PreofferCompanyDoc.CompanyId == companyId
                            && x.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower()
                            && x.PreofferCompanyDoc.IsRequired == true)
                .ToListAsync(ct);

            if (!employeeDocs.Any())
                return false;  // No docs = not provided

            // Check all are "Provided"
            return employeeDocs.All(d =>
                d.DocStatus != null &&
                d.DocStatus.StatusAction.ToLower() == StatusConstants.Provided.ToLower());
        }

        public async Task<bool> CheckAnyEmployeeDocumentStatusProvided(
            int userId,
            Guid companyId,
            string type,
            CancellationToken ct = default)
        {
            // Fetch employee documents relevant to the type, company & user
            var employeeDocs = await _dbContext.PostofferEmployeeDocuments
                .AsNoTracking()
                .Include(x => x.DocStatus) // Status table (StatusAction)
                .Include(x => x.PreofferCompanyDoc)
                    .ThenInclude(p => p.DocumentType)
                        .ThenInclude(d => d.DocumentTypeMaster)
                .Where(x => x.UserId == userId
                            && x.IsActive
                            && x.PreofferCompanyDoc.CompanyId == companyId
                            && x.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower()
                            && x.PreofferCompanyDoc.IsRequired == true)
                .ToListAsync(ct);

            if (!employeeDocs.Any())
                return false;  // No docs = not provided

            // Check any one are "Provided"
            return employeeDocs.Any(d =>
                d.DocStatus != null &&
                d.DocStatus.StatusAction.ToLower() == StatusConstants.Provided.ToLower());
        }

        public async Task<bool> CheckAllEmployeeDocumentStatusApproved(
           int userId,
           Guid companyId,
           string type,
           CancellationToken ct = default)
        {
            // Fetch employee documents relevant to the type, company & user
            var employeeDocs = await _dbContext.PostofferEmployeeDocuments
                .AsNoTracking()
                .Include(x => x.DocStatus) // Status table (StatusAction)
                .Include(x => x.PreofferCompanyDoc)
                    .ThenInclude(p => p.DocumentType)
                        .ThenInclude(d => d.DocumentTypeMaster)
                .Where(x => x.UserId == userId
                            && x.IsActive
                            && x.PreofferCompanyDoc.CompanyId == companyId
                            && x.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower()
                            && x.PreofferCompanyDoc.IsRequired == true)
                .ToListAsync(ct);

            if (!employeeDocs.Any())
                return false;  // No docs = not provided

            // Check all are "Provided"
            return employeeDocs.All(d =>
                d.DocStatus != null &&
                d.DocStatus.StatusAction.ToLower() == StatusConstants.Approved.ToLower());
        }

        public async Task<bool> CheckAllEmployeeDocumentPreapprovalStatusApproved(
         int userId,
         Guid companyId,
         string type,
         CancellationToken ct = default)
        {
            // Fetch employee preapproval documents relevant to the type, company & user
            var approvalDocs = await _dbContext.PostofferApprovals
                .AsNoTracking()
                .Include(x => x.Status) // Status table (StatusAction)
                .Include(x => x.PostofferEmpDoc).ThenInclude(p => p.DocStatus)
                .Include(x => x.PostofferEmpDoc).ThenInclude(q => q.PreofferCompanyDoc)
                    .ThenInclude(r => r.DocumentType)
                        .ThenInclude(d => d.DocumentTypeMaster)
                .Where(x => x.PostofferEmpDoc.UserId == userId
                            && x.IsActive
                            && x.PostofferEmpDoc.PreofferCompanyDoc.CompanyId == companyId
                            && x.PostofferEmpDoc.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower()
                             && x.PostofferEmpDoc.PreofferCompanyDoc.IsRequired == true)
                .ToListAsync(ct);

            if (!approvalDocs.Any())
                return false;  // No docs = not provided

            // Check all are "Provided"
            return approvalDocs.All(d =>
                d.Status != null &&
                d.Status.StatusAction.ToLower() == StatusConstants.Approved.ToLower());
        }

        public async Task<bool> CheckAnyEmployeeDocumentPreapprovalStatusRejected(
        int userId,
        Guid companyId,
        string type,
        CancellationToken ct = default)
        {
            // Fetch employee preapproval documents relevant to the type, company & user
            var approvalDocs = await _dbContext.PostofferApprovals
                .AsNoTracking()
                .Include(x => x.Status) // Status table (StatusAction)
                .Include(x => x.PostofferEmpDoc).ThenInclude(p => p.DocStatus)
                .Include(x => x.PostofferEmpDoc).ThenInclude(q => q.PreofferCompanyDoc)
                    .ThenInclude(r => r.DocumentType)
                        .ThenInclude(d => d.DocumentTypeMaster)
                .Where(x => x.PostofferEmpDoc.UserId == userId
                            && x.IsActive
                            && x.PostofferEmpDoc.PreofferCompanyDoc.CompanyId == companyId
                            && x.PostofferEmpDoc.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower()
                            && x.PostofferEmpDoc.PreofferCompanyDoc.IsRequired == true)
                .ToListAsync(ct);

            if (!approvalDocs.Any())
                return false;  // No docs = not provided

            // Check all are "Provided"
            return approvalDocs.Any(d =>
                d.Status != null &&
                d.Status.StatusAction.ToLower() == StatusConstants.Rejected.ToLower());
        }
        public async Task<bool> CheckIfExistsAsync(long empDocId, CancellationToken ct = default)
        {
            if (empDocId <= 0)
                return false;

            return await _dbContext.PostofferApprovals
                .AsNoTracking()
                .AnyAsync(x => x.PostofferEmpDocId == empDocId && x.IsActive, ct);
        }

        #endregion
    }
}
