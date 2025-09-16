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

        public async Task<IEnumerable<BranchAddress>> GetBranchAddresses(short? branchId = null, short? branchAddressId = null)
        {
            IQueryable<BranchAddress> query = _context.BranchAddresses.Where(ba => ba.IsActive == true);

            if (branchId.HasValue)
            {
                query = query.Where(b => b.BranchId == branchId.Value);
            }

            if (branchAddressId.HasValue)
            {
                query = query.Where(ba => ba.BranchAddressId == branchAddressId.Value);
            }

            return await query.ToListAsync();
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
