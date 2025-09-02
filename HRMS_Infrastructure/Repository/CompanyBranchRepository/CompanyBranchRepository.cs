using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.ICompanyBranchRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HRMS_Infrastructure.Repository.CompanyBranchRepository
{
    public class CompanyBranchRepository : ICompanyBranchRepository
    {
        private readonly HRMSDbContext _context;

        public CompanyBranchRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddBranch(short companyId, string branchName)
        {
            var branch = new Branch
            {
                CompanyId = companyId,
                BranchName = branchName,
                AddedBy = 12,
                CreatedAt = DateTime.UtcNow
            };

            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();

            var newValueJson = JsonDocument.Parse(
                JsonSerializer.Serialize(branch));

            var reason = new Reason
            {
                TableName = TableConstants.Branch,
                RecordId = branch.BranchId,
                OldValue = null,
                NewValue = newValueJson,
                ReasonText = "New Branch Added",
                EditBy = 12,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            branch.ReasonId = reason.ReasonId;
            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBranch(short branchId, short companyId, string branchName)
        {
            var branch = await _context.Branches.FindAsync(branchId);
            if (branch == null || String.IsNullOrEmpty(branchName)) throw new KeyNotFoundException("Branch not found");

            var oldValue = JsonSerializer.SerializeToDocument(branch);

            branch.BranchName = branchName;
            branch.CompanyId = companyId;
            branch.EditedBy = 12;
            branch.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var newValue = JsonSerializer.SerializeToDocument(branch);

            var reason = new Reason
            {
                TableName = TableConstants.Branch,
                RecordId = branch.BranchId,
                OldValue = oldValue,
                NewValue = newValue,
                ReasonText = "Branch Name Updated",
                EditBy = 12,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Branch>> GetBranches(short? companyId = null, short ? branchId = null)
        {
            IQueryable<Branch> query = _context.Branches.Where(b => b.IsActive == true);

            if (companyId.HasValue)
            {
                query = query.Where(b => b.CompanyId == companyId.Value);
            }

            if (branchId.HasValue)
            {
                query = query.Where(b => b.BranchId == branchId.Value);
            }

            return await query.ToListAsync();

        }

        public async Task DeleteBranch(short branchId)
        {
            var branch = await _context.Branches.FindAsync(branchId);
            if (branch == null) throw new KeyNotFoundException("Branch not found");

            var oldValue = JsonSerializer.SerializeToDocument(branch);

            branch.IsActive = false;
            branch.EditedAt = DateTime.UtcNow;

            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();

            var newValue = JsonSerializer.SerializeToDocument(branch);

            var reason = new Reason
            {
                TableName = TableConstants.Branch,
                RecordId = branch.BranchId,
                OldValue = oldValue,
                NewValue = newValue,
                ReasonText = "Branch marked as inactive (soft delete)",
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            branch.ReasonId = reason.ReasonId;
            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();
        }
    }
}
