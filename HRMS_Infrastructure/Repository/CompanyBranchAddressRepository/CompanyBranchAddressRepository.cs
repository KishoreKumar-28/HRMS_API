using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CompanyBranchAddressRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.CompanyBranchAddressRepository
{
    public class CompanyBranchAddressRepository : ICompanyBranchAddressRepository
    {
        private readonly HRMSDbContext _context;

        public CompanyBranchAddressRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddBranchAddress(BranchAddress branchAddress, int userId, Guid companyId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            if (branchAddress.BranchAddressId == 0)
            {
                _context.BranchAddresses.Add(branchAddress);
            }
            else
            {
                _context.BranchAddresses.Update(branchAddress);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

        }

        public async Task UpdateBranchAddress(BranchAddress branchAddress, int userId, Guid companyId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
                      
            _context.BranchAddresses.Update(branchAddress);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task<(IEnumerable<BranchAddress> BranchAddresses, int TotalCount)> GetBranchAddress(short? branchId = null, short? branchAddressId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var query = _context.BranchAddresses.Include(b => b.City)
                .Include(b => b.Company)
                .Include(b => b.CreatedByNavigation).Include(b => b.EditedByNavigation)
                .Include(b => b.Country).Include(b => b.State).Include(b => b.Branch).Where(b => b.IsActive == true);

            if (branchId.HasValue)
            {
                query = query.Where(b => b.BranchId == branchId.Value);
            }

            if (branchAddressId.HasValue)
            {
                query = query.Where(ba => ba.BranchAddressId == branchAddressId.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            
            var branchAddresses = await query
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.EditedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (branchAddresses, totalCount);
        }

        public async Task<BranchAddress?> GetBranchAddressByBranchId(int branchId)
        {
            return await _context.BranchAddresses
                .FirstOrDefaultAsync(b => b.BranchId == branchId && b.IsActive == true);
        }

        public async Task DeleteBranchAddress(BranchAddress branchAddress, int userId, Guid companyId)
        {
            if (branchAddress == null)
                throw new ArgumentNullException(nameof(branchAddress), "branchAddress cannot be null");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            _context.BranchAddresses.Update(branchAddress);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

        }

        public async Task<BranchAddress?> GetBranchAddressById(short branchAddressId)
        {
            return await _context.BranchAddresses
                .FirstOrDefaultAsync(b => b.BranchAddressId == branchAddressId && b.IsActive == true);
        }
    }
}
