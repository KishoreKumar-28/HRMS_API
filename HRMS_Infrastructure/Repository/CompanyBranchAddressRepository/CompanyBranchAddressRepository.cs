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

        public async Task AddBranchAddress(BranchAddress branchAddress, int userId)
        {            
            if(branchAddress.BranchAddressId == 0)
            {
                _context.BranchAddresses.Add(branchAddress);
            }
            else
            {
                _context.BranchAddresses.Update(branchAddress);
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateBranchAddress(BranchAddressDto dto, int userId)
        {
            var existingBranchAddress = await _context.BranchAddresses
                .FirstOrDefaultAsync(b => b.BranchAddressId == dto.BranchAddressId && b.IsActive == true);

            if (existingBranchAddress == null)
                throw new Exception("BranchAddress not found");

            var oldValueJson = JsonSerializer.Serialize(existingBranchAddress);

            existingBranchAddress.FlatNo = dto.FlatNo;
            existingBranchAddress.BlockName = dto.BlockName;
            existingBranchAddress.Address = dto.Address;
            existingBranchAddress.CityId = dto.CityId;
            existingBranchAddress.StateId = dto.StateId;
            existingBranchAddress.CountryId = dto.CountryId;
            existingBranchAddress.Pincode = dto.Pincode;
            existingBranchAddress.EditedBy = userId;
            existingBranchAddress.EditedAt = DateTime.UtcNow;

            _context.BranchAddresses.Update(existingBranchAddress);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.Serialize(existingBranchAddress);

            var reason = new AuditLog
            {
                TableName = TableConstants.BranchAddress,
                RecordId = existingBranchAddress.BranchAddressId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "BranchAddress Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            existingBranchAddress.ReasonId = reason.AuditId;
            _context.BranchAddresses.Update(existingBranchAddress);
            await _context.SaveChangesAsync();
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

        public async Task DeleteBranchAddress(short branchAddressId, int userId)
        {
            var existingBranchAddress = await _context.BranchAddresses
                .FirstOrDefaultAsync(b => b.BranchAddressId == branchAddressId && b.IsActive == true);

            if (existingBranchAddress == null)
                throw new Exception("BranchAddress not found or already deleted");

            var oldValueJson = JsonSerializer.Serialize(existingBranchAddress);

            existingBranchAddress.IsActive = false;
            existingBranchAddress.EditedBy = userId; 
            existingBranchAddress.EditedAt = DateTime.UtcNow;

            _context.BranchAddresses.Update(existingBranchAddress);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.Serialize(existingBranchAddress);

            var reason = new AuditLog
            {
                TableName = TableConstants.BranchAddress,
                RecordId = existingBranchAddress.BranchAddressId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "BranchAddress Soft Deleted",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            existingBranchAddress.ReasonId = reason.AuditId;
            _context.BranchAddresses.Update(existingBranchAddress);
            await _context.SaveChangesAsync();
        }
    }
}
