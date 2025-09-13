using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CompanyBranchRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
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

        public async Task AddBranch(Guid companyId, string branchName, int userId, CancellationToken cancellationToken = default)
        {
            bool branchExists = await _context.Branches
                .AnyAsync(c => c.BranchName.ToLower() == branchName.ToLower());

            if (branchExists)
            {
                throw new InvalidOperationException($"The branch '{branchName}' already exists.");
            }

            var branch = new Branch
            {
                CompanyId = companyId,
                BranchName = branchName,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();

            var newValueJson = 
                JsonSerializer.Serialize(branch);

            var reason = new AuditLog
            {
                TableName = TableConstants.Branch,
                RecordId = branch.BranchId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "New Branch Added",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            branch.ReasonId = reason.AuditId;
            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBranch(short branchId, Guid companyId, string branchName, int userId, CancellationToken cancellationToken = default)
        {
            var branch = await _context.Branches.FindAsync(branchId);
            if (branch == null || String.IsNullOrEmpty(branchName)) throw new KeyNotFoundException("Branch not found");

            var oldValue = JsonSerializer.Serialize(branch);

            branch.BranchName = branchName;
            branch.CompanyId = companyId;
            branch.EditedBy = userId;
            branch.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var newValue = JsonSerializer.Serialize(branch);

            var reason = new AuditLog
            {
                TableName = TableConstants.Branch,
                RecordId = branch.BranchId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Branch Name Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BranchGetDto>> GetBranches(Guid? companyId = null, short ? branchId = null, CancellationToken cancellationToken = default)
        {
            var query = from branch in _context.Branches
                        join company in _context.Companies on branch.CompanyId equals company.CompanyId
                        join createdBy in _context.Users on branch.CreatedBy equals createdBy.UserId
                        join editedByUser in _context.Users on branch.EditedBy equals editedByUser.UserId into editedGroup
                        from editedBy in editedGroup.DefaultIfEmpty()
                        where branch.IsActive == true
                        select new BranchGetDto
                        {
                            BranchId = branch.BranchId,
                            BranchName = branch.BranchName,
                            CompanyId = branch.CompanyId,
                            CompanyName = company.Name,
                            CreatedAt = branch.CreatedAt ?? DateTime.MinValue,
                            EditedAt = branch.EditedAt,
                            IsActive = branch.IsActive,
                            CreatedByName = createdBy.UserName,
                            EditedByName = editedBy != null ? editedBy.UserName : null
                        };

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

        public async Task DeleteBranch(short branchId, int userId, CancellationToken cancellationToken = default)
        {
            var branch = await _context.Branches.FindAsync(branchId);
            if (branch == null) throw new KeyNotFoundException("Branch not found");

            var oldValue = JsonSerializer.Serialize(branch);

            branch.IsActive = false;
            branch.EditedAt = DateTime.UtcNow;
            branch.EditedBy = userId;

            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();

            var newValue = JsonSerializer.Serialize(branch);

            var reason = new AuditLog
            {
                TableName = TableConstants.Branch,
                RecordId = branch.BranchId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Branch marked as inactive (soft delete)",
                EditedAt = DateTime.UtcNow,
                EditBy = userId
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            branch.ReasonId = reason.AuditId;
            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();
        }
    }
}
