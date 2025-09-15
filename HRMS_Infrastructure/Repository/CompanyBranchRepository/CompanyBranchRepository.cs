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
