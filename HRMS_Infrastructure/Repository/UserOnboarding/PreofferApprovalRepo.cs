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

        public async Task<IEnumerable<PreofferApproval>> GetPreofferApprovalsListAsync(
            long? preofferEmpDocId = null,
            long? preofferApprovalId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.PreofferApprovals
                .AsNoTracking()
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(d => d.User)
                .Include(p => p.ApprovalStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsQueryable();

            if (preofferApprovalId.HasValue)
                query = query.Where(p => p.PreofferApprovalId == preofferApprovalId.Value);

            if (preofferEmpDocId.HasValue)
                query = query.Where(p => p.PreofferEmpDocId == preofferEmpDocId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            return await query.ToListAsync(ct);
        }

        public IQueryable<PreofferApproval> GetPreofferApprovalsQueryable(
            long? preofferEmpDocId,
            bool? isActive)
        {
            var query = _dbContext.PreofferApprovals
                .AsNoTracking()
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(d => d.User)
                .Include(p => p.ApprovalStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsQueryable();

            if (preofferEmpDocId.HasValue)
                query = query.Where(p => p.PreofferEmpDocId == preofferEmpDocId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            return query;
        }

        public async Task<PreofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default)
        {
            return await _dbContext.PreofferApprovals
                .Include(p => p.PreofferEmpDoc)
                    .ThenInclude(d => d.User)
                .Include(p => p.ApprovalStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .FirstOrDefaultAsync(p => p.PreofferApprovalId == approvalId, ct);
        }

        public async Task<IEnumerable<PreofferApproval>> GetByEmpDocIdAsync(long preofferEmpDocId, CancellationToken ct = default)
        {
            return await _dbContext.PreofferApprovals
                .AsNoTracking()
                .Where(p => p.PreofferEmpDocId == preofferEmpDocId && p.IsActive)
                .Include(p => p.ApprovalStatus)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .ToListAsync(ct);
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

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }

        #endregion
    }
}
