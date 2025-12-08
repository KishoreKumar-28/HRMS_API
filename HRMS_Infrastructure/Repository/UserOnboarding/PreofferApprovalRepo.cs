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
                .Include(p => p.Status)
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

        public Task<List<PreofferApproval>> GetPreofferApprovalsAllAsync(
    Guid companyId,
    string? searchText = null,
    CancellationToken ct = default)
        {
            // Base query with required includes and guard on company
            var query = _dbContext.PreofferApprovals
                .AsNoTracking()
                .Include(x => x.PreofferEmpDoc).ThenInclude(d => d.User).ThenInclude(u => u.Candidate).ThenInclude(eq=>eq.Mrf)
                .Include(p => p.PreofferEmpDoc).ThenInclude(d => d.PreofferCompanyDoc).ThenInclude(c => c.DocumentType)
                .Include(p => p.Status)
                .Include(p => p.PreofferEmpDoc).ThenInclude(f => f.DocStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsSplitQuery()
                .Where(x => x.PreofferEmpDoc != null
                            && x.PreofferEmpDoc.User != null
                            && x.PreofferEmpDoc.User.CompanyId == companyId)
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
                    (isNumeric && p.PreofferEmpDoc != null
                                 && p.PreofferEmpDoc.User != null
                                 && p.PreofferEmpDoc.User.Candidate != null
                                 && p.PreofferEmpDoc.User.Candidate.Mrfid == mrfSearch)
                    ||
                    // Candidate name contains
                    (p.PreofferEmpDoc != null
                     && p.PreofferEmpDoc.User != null
                     && p.PreofferEmpDoc.User.Candidate != null
                     && p.PreofferEmpDoc.User.Candidate.CandidateName != null
                     && p.PreofferEmpDoc.User.Candidate.CandidateName.ToLower().Contains(stLower))
                    ||
                    // DocStatus name contains (guarded)
                    (p.PreofferEmpDoc != null
                     && p.PreofferEmpDoc.DocStatus != null
                     && p.PreofferEmpDoc.DocStatus.StatusAction != null
                     && p.PreofferEmpDoc.DocStatus.StatusAction.ToLower().Contains(stLower))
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

        public Task<PreofferApproval?> GetByEmpDocIdAsync(
    long empDocId,
    CancellationToken ct = default)
        {
            return _dbContext.PreofferApprovals
                .Where(p => p.PreofferEmpDocId == empDocId && p.IsActive==true)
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

        public async Task<int> GetPreofferCompanyDocumentCount(Guid companyId,string type, CancellationToken ct = default)
        {
            return await _dbContext.PreofferCompanyDocuments
                .AsNoTracking()
                .Include(p => p.DocumentType).ThenInclude(d=>d.DocumentTypeMaster)
                .Where(p => p.CompanyId == companyId && p.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower() && p.IsActive==true && p.IsRequired==true)
                .CountAsync(ct);
        }
        public async Task<int> GetPreofferEmployeeDocumentCount(Guid companyId, string type,int userId, CancellationToken ct = default)
        {
            return await _dbContext.PreofferEmployeeDocuments
                .AsNoTracking()
                .Include(x=>x.PreofferCompanyDoc)
                .ThenInclude(p => p.DocumentType).ThenInclude(d => d.DocumentTypeMaster)
                .Where(x=>x.UserId ==userId && x.PreofferCompanyDoc.CompanyId == companyId && x.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower() && x.IsActive == true && x.PreofferCompanyDoc.IsRequired==true)
                .CountAsync(ct);
        }

        public async Task<bool> CheckAllEmployeeDocumentStatusProvided(
            int userId,
            Guid companyId,
            string type,
            CancellationToken ct = default)
        {
            // Fetch employee documents relevant to the type, company & user
            var employeeDocs = await _dbContext.PreofferEmployeeDocuments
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
            var employeeDocs = await _dbContext.PreofferEmployeeDocuments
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
            var employeeDocs = await _dbContext.PreofferEmployeeDocuments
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
            var approvalDocs = await _dbContext.PreofferApprovals
                .AsNoTracking()
                .Include(x=>x.Status) // Status table (StatusAction)
                .Include(x=>x.PreofferEmpDoc).ThenInclude(p => p.DocStatus)
                .Include(x => x.PreofferEmpDoc).ThenInclude(q => q.PreofferCompanyDoc)
                    .ThenInclude(r => r.DocumentType)
                        .ThenInclude(d => d.DocumentTypeMaster)
                .Where(x => x.PreofferEmpDoc.UserId == userId
                            && x.IsActive
                            && x.PreofferEmpDoc.PreofferCompanyDoc.CompanyId == companyId
                            && x.PreofferEmpDoc.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower()
                             && x.PreofferEmpDoc.PreofferCompanyDoc.IsRequired == true)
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
            var approvalDocs = await _dbContext.PreofferApprovals
                .AsNoTracking()
                .Include(x => x.Status) // Status table (StatusAction)
                .Include(x => x.PreofferEmpDoc).ThenInclude(p => p.DocStatus)
                .Include(x => x.PreofferEmpDoc).ThenInclude(q => q.PreofferCompanyDoc)
                    .ThenInclude(r => r.DocumentType)
                        .ThenInclude(d => d.DocumentTypeMaster)
                .Where(x => x.PreofferEmpDoc.UserId == userId
                            && x.IsActive
                            && x.PreofferEmpDoc.PreofferCompanyDoc.CompanyId == companyId
                            && x.PreofferEmpDoc.PreofferCompanyDoc.DocumentType.DocumentTypeMaster.Type.ToLower() == type.ToLower()
                            && x.PreofferEmpDoc.PreofferCompanyDoc.IsRequired == true)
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

            return await _dbContext.PreofferApprovals
                .AsNoTracking()
                .AnyAsync(x => x.PreofferEmpDocId == empDocId && x.IsActive, ct);
        }

        #endregion
    }
}
