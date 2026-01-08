
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.TalentAcquisition
{
    public class HRAllocationRepo:IHRAllocationRepo
    {
        private readonly HRMSDbContext _dbContext;
        public HRAllocationRepo(HRMSDbContext dbContext) => _dbContext = dbContext;

        public async Task<(IEnumerable<Hrallocation> Allocations, int TotalCount)> GetAllocationListAsync(
     Guid companyId,
     short? branchId = null,
     int? allocationId = null,
     int? mrfId = null,
     int? allocatedTo = null,
     bool? isActive = null,
     int pageNo = 1,
     int pageSize = 10,
     string? searchText = null, 
     CancellationToken ct = default)
        {
            var query = _dbContext.Hrallocations
                .Include(h => h.Mrf)
                .Include(h => h.AllocatedToNavigation)
                .Include(h => h.CreatedByNavigation)
                .Include(h => h.EditedByNavigation)
                .Where(h => h.CompanyId == companyId)
                .AsQueryable();

            if (branchId.HasValue)
                query = query.Where(h => h.BranchId == branchId.Value);

            if (allocationId.HasValue)
                query = query.Where(h => h.AllocationId == allocationId.Value);

            if (mrfId.HasValue)
                query = query.Where(h => h.Mrfid == mrfId.Value);

            if (allocatedTo.HasValue)
                query = query.Where(h => h.AllocatedTo == allocatedTo.Value);

            if (isActive.HasValue)
                query = query.Where(h => h.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var text = searchText.Trim().ToLower();
                query = query.Where(h =>
                    (h.Mrf.MrfNumber.ToLower().Contains(text)) ||
                    (h.AllocatedToNavigation.UserName.ToLower().Contains(text)) ||
                    (h.Mrf.PositionName.ToLower().Contains(text))
                );
            }

            var totalCount = await query.CountAsync(ct);

            var allocations = await query
                .OrderBy(h => h.AllocationId)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (allocations, totalCount);
        }


        public async Task<bool> IsMrfAlreadyAssignedAsync(int mrfId, CancellationToken ct = default)
        {
            return await _dbContext.Hrallocations
                .AnyAsync(a => a.Mrfid == mrfId && a.IsAssigned == true && a.IsActive == true, ct);
        }



        public async Task<Hrallocation?> GetByIdAsync(int allocationId, CancellationToken ct = default)
        {
            return await _dbContext.Hrallocations.FindAsync(new object[] { allocationId }, ct);
        }

        public async Task SaveAsync(Hrallocation entity, CancellationToken ct = default)
        {
            await _dbContext.Hrallocations.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Hrallocation entity, CancellationToken ct = default)
        {
            _dbContext.Hrallocations.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Hrallocation entity, CancellationToken ct = default)
        {
            _dbContext.Hrallocations.Update(entity); 
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<(IEnumerable<Hrallocation>, int)> GetAllocationsForUserAsync(
     int loggedUserId,
     int? allocationId,
     int pageNo,
     int pageSize,
     string? searchText = null,
     CancellationToken ct = default)
        {
            var query = _dbContext.Hrallocations
                .Include(a => a.Mrf)
                    .ThenInclude(m => m.RequestedByNavigation)
                .Include(a => a.Mrf.CreatedByNavigation)
                .Include(a => a.Mrf.EditedByNavigation)
                .Include(a => a.Mrf.Branch)
                .Include(a => a.Mrf.Team)
                .Include(a => a.Mrf.Designation)
                .Include(a => a.Mrf.Role)
                .Include(a => a.Mrf.EmploymentType)
                .Include(a => a.Mrf.ReportingManager)
                .Include(a => a.Mrf.ExistingEmployee)
                .Include(a => a.Mrf.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .Include(a => a.Mrf.MrfstatusHistories)
                    .ThenInclude(h => h.ApprovedByNavigation)
                        .ThenInclude(u => u.Role)
                .Include(a => a.Mrf.CandidateScreenings).ThenInclude(c=>c.Status)
                .Where(a => a.AllocatedTo == loggedUserId && a.IsActive)
                .AsNoTracking(); 

           
            if (allocationId.HasValue && allocationId > 0)
                query = query.Where(a => a.AllocationId == allocationId.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim().ToLower();
                query = query.Where(a =>
                    a.Mrf.PositionName.ToLower().Contains(searchText) ||
                    a.Mrf.MrfNumber.ToLower().Contains(searchText) ||
                    a.Mrf.Justification.ToLower().Contains(searchText) ||
                    a.Mrf.RequestedByNavigation.UserName.ToLower().Contains(searchText) ||
                    a.Mrf.CreatedByNavigation.UserName.ToLower().Contains(searchText) ||
                    (a.Mrf.EditedByNavigation != null && a.Mrf.EditedByNavigation.UserName.ToLower().Contains(searchText))
                );
            }

            // 🔹 Pagination
            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }


        public async Task<bool> ExistsByMrfAndCreatedByAsync(
            int mrfId,
            int createdBy,
            CancellationToken ct = default)
        {
            return await _dbContext.CandidateScreenings
                .AnyAsync(c => c.Mrfid == mrfId &&
                               c.CreatedBy == createdBy &&
                               c.IsActive, ct);
        }


    }
}

