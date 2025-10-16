using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System.Threading;

namespace HRMS_Infrastructure.Repository.TalentAcquistion
{
    public class CandidateScreeningRepo : ICandidateScreeningRepo
    {
        private readonly HRMSDbContext _dbContext;

        public CandidateScreeningRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(IEnumerable<CandidateScreening> Candidates, int TotalCount)> GetCandidateListAsync(
         int? candidateId = null,
         int? mrfId = null,
         bool? isActive = null,
         int pageNo = 1,
         int pageSize = 10,
         CancellationToken ct = default)
        {
            var query = _dbContext.CandidateScreenings
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.Mrf)
                .Include(c => c.Status)
                .Include(c => c.ApprovedByNavigation)
                .Include(c => c.Interviews) 
                    .ThenInclude(i => i.Status) 
                .AsQueryable();

            if (candidateId.HasValue)
                query = query.Where(c => c.CandidateId == candidateId.Value);

            if (mrfId.HasValue)
                query = query.Where(c => c.Mrfid == mrfId.Value);

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
        }


        public async Task<CandidateScreening?> GetByIdAsync(int candidateId, CancellationToken ct = default)
        {
            return await _dbContext.CandidateScreenings
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.Mrf)
                .FirstOrDefaultAsync(c => c.CandidateId == candidateId, ct);
        }

        public async Task SaveAsync(CandidateScreening entity, CancellationToken ct = default)
        {
           
            var status = await _dbContext.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct);

            if (status == null)
                throw new Exception("Pending status not found in the database.");

            entity.StatusId = status.StatusId;

            await _dbContext.CandidateScreenings.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }


        public async Task UpdateAsync(CandidateScreening entity, CancellationToken ct = default)
        {
            _dbContext.CandidateScreenings.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(CandidateScreening entity, CancellationToken ct = default)
        {
            entity.IsActive = false; 
            _dbContext.CandidateScreenings.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<(IEnumerable<CandidateScreening> Candidates, int TotalCount)> GetCandidateListAsyncs(
      Guid companyId,
      short branchId,
      int? candidateId = null,
      int? mrfId = null,
      bool? isActive = null,
      int? statusId = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default)
        {
            var query = _dbContext.CandidateScreenings
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.Mrf)
                .Include(c => c.Status)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.Status)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.CreatedByNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.EditedByNavigation)
                .AsQueryable();

            query = query.Where(c => c.CompanyId == companyId && c.BranchId == branchId); // filter by branch

            if (candidateId.HasValue)
                query = query.Where(c => c.CandidateId == candidateId.Value);

            if (mrfId.HasValue)
                query = query.Where(c => c.Mrfid == mrfId.Value);

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

            if (statusId.HasValue)
                query = query.Where(c => c.StatusId == statusId.Value); // filter by status

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
        }




        public async Task SaveAsync(CancellationToken ct = default)
        {
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<bool> ApproveWholeCandidateAsync(
        CandidateScreening candidate,
        User? userToCreate = null,
        CancellationToken ct = default)
            {
            if (candidate == null)
                return false;

           
            _dbContext.CandidateScreenings.Update(candidate);

            
            if (userToCreate != null)
                await _dbContext.Users.AddAsync(userToCreate, ct);

        
            await _dbContext.SaveChangesAsync(ct);

            return true;
        }


    }
}
