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

        public async Task AddBranch(Branch branch, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            _context.Branches.Add(branch);
            await _context.SaveChangesAsync(cancellationToken);


            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<Branch?> GetBranchById(short branchId, CancellationToken cancellationToken = default)
        {
            return await _context.Branches.FirstOrDefaultAsync(b => b.BranchId == branchId && b.IsActive == true, cancellationToken);
        }

        public async Task UpdateBranch(Branch branch, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            _context.Branches.Update(branch);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<(IEnumerable<Branch> Branches, int TotalCount)> GetBranches(Guid? companyId = null, short? branchId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var query = _context.Branches.Include(b => b.Company)
                .Include(b => b.CreatedByNavigation)
                .Include(b => b.EditedByNavigation)
                .Where(b => b.IsActive == true);

            if (companyId.HasValue)
            {
                query = query.Where(b => b.CompanyId == companyId.Value);
            }

            if (branchId.HasValue)
            {
                query = query.Where(b => b.BranchId == branchId.Value);
            }

            var totalCount = await query.CountAsync();

            var branches = await query
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.EditedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (branches, totalCount);
        }

        public async Task<bool> BranchExists(string branchName, CancellationToken cancellationToken = default)
        {
            return await _context.Branches
                .AnyAsync(b => b.BranchName.ToLower() == branchName.ToLower(), cancellationToken);
        }
        public async Task DeleteBranch(Branch branch, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            if (branch == null)
                throw new ArgumentNullException(nameof(branch), "branch cannot be null");

            if (userId <= 0)
            {
                throw new ArgumentNullException(nameof(userId));
            }
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            _context.Branches.Update(branch);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

        }
    }
}
