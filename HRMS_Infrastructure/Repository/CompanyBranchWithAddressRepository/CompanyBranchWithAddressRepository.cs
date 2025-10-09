using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CompanyBranchWithAddressRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HRMS_Infrastructure.Repository.CompanyBranchWithAddressRepository
{
    public class CompanyBranchWithAddressRepository : ICompanyBranchWithAddressRepository
    {
        private readonly HRMSDbContext _context;

        public CompanyBranchWithAddressRepository(HRMSDbContext context)
        {
            _context = context;
        }
      

        public async Task<Branch?> GetBranchById(short branchId, CancellationToken cancellationToken = default)
        {
            return await _context.Branches.FirstOrDefaultAsync(b => b.BranchId == branchId && b.IsActive == true, cancellationToken);
        }      
        public async Task<BranchAddress?> GetAddressByBranchIdAsync(short branchId, CancellationToken cancellationToken = default)
        {
            return await _context.BranchAddresses
                .AsNoTracking()
                .Include(a => a.City)
                .Include(a => a.State)
                .Include(a => a.Country)
                .FirstOrDefaultAsync(a => a.BranchId == branchId && a.IsActive == true, cancellationToken);
        }
        public async Task<bool> BranchExists(string branchName, CancellationToken cancellationToken = default)
        {
            return await _context.Branches
                .AnyAsync(b => b.BranchName.ToLower() == branchName.ToLower() && b.IsActive == true, cancellationToken);
        }       

        #region ➕ ADD / UPDATE BRANCH WITH ADDRESS
        public async Task AddOrUpdateBranchWithAddressAsync(Branch branch, BranchAddress branchAddress, CancellationToken ct = default)
        {

            if (branchAddress == null)
                throw new ArgumentNullException(nameof(branchAddress), "BranchAddress is mandatory for Branch creation.");

            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                //  Add or update branch
                if (branch.BranchId == 0)
                    _context.Branches.Add(branch);
                else
                    _context.Branches.Update(branch);

                await _context.SaveChangesAsync(ct);

                // Ensure branchAddress has BranchId
                branchAddress.BranchId = branch.BranchId;

                if (branchAddress.BranchAddressId == 0)
                    _context.BranchAddresses.Add(branchAddress);
                else
                    _context.BranchAddresses.Update(branchAddress);

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch (Exception)
            {
                // Rollback on any failure (branch or address)
                await transaction.RollbackAsync(ct);

                // Optional: If branch was added but address failed, explicitly detach the branch entity to avoid partial save
                _context.Entry(branch).State = EntityState.Detached;
                _context.Entry(branchAddress).State = EntityState.Detached;

                throw; // rethrow to bubble up error
            }           
        }
        #endregion


        #region 📦 GET BRANCHES
        public async Task<(IEnumerable<Branch> Branches, int TotalCount)> GetBranchesAsync(
            Guid? companyId = null,
            short? branchId = null,
            string? searchTerm = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default)
        {
            var query = _context.Branches
                .Include(b => b.Company)
                .Include(b => b.CreatedByNavigation)
                .Include(b => b.EditedByNavigation)
                .Include(b => b.BranchAddresses)
                    .ThenInclude(a => a.City)
                .Include(b => b.BranchAddresses)
                    .ThenInclude(a => a.State)
                .Include(b => b.BranchAddresses)
                    .ThenInclude(a => a.Country)
                .Where(b => b.IsActive == true);

            if (companyId.HasValue)
                query = query.Where(b => b.CompanyId == companyId.Value);

            if (branchId.HasValue)
                query = query.Where(b => b.BranchId == branchId.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(b => b.BranchName.ToLower().Contains(searchTerm.ToLower()));

            var totalCount = await query.CountAsync(ct);

            var branches = await query
                .OrderByDescending(b => b.CreatedAt)
                .ThenByDescending(b => b.EditedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (branches, totalCount);
        }
        #endregion


        #region ❌ SOFT DELETE
        public async Task SoftDeleteBranchAsync(Branch branch, BranchAddress address, CancellationToken ct = default)
        {
            if (branch == null)
                throw new ArgumentNullException(nameof(branch));

            if (address == null)
                throw new ArgumentNullException(nameof(address), "BranchAddress is mandatory for deletion.");

            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

            branch.IsActive = false;
            address.IsActive = false;

            _context.Branches.Update(branch);
            _context.BranchAddresses.Update(address);

            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        #endregion
    }
}
