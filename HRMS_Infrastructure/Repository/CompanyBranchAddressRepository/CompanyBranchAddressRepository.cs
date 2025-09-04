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

        public async Task AddBranchAddress(BranchAddressDto dto, int userId)
        {            
            var existingBranchAddress = await _context.BranchAddresses
                .FirstOrDefaultAsync(b => b.BranchId == dto.BranchId && b.IsActive == true);

            BranchAddress branchAddress;
            JsonDocument? oldValueJson = null;

            if (existingBranchAddress == null)
            {
                branchAddress = new BranchAddress
                {
                    BranchId = dto.BranchId,
                    FlatNo = dto.FlatNo,
                    BlockName = dto.BlockName,
                    Address = dto.Address,
                    CityId = dto.CityId,
                    StateId = dto.StateId,
                    CountryId = dto.CountryId,
                    Pincode = dto.Pincode,
                    IsActive = true,
                    AddedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.BranchAddresses.Add(branchAddress);
            }
            else
            {
                branchAddress = existingBranchAddress;

                oldValueJson = JsonDocument.Parse(JsonSerializer.Serialize(existingBranchAddress));

                branchAddress.FlatNo = dto.FlatNo;
                branchAddress.BlockName = dto.BlockName;
                branchAddress.Address = dto.Address;
                branchAddress.CityId = dto.CityId;
                branchAddress.StateId = dto.StateId;
                branchAddress.CountryId = dto.CountryId;
                branchAddress.Pincode = dto.Pincode;
                branchAddress.EditedBy = userId;
                branchAddress.EditedAt = DateTime.UtcNow;

                _context.BranchAddresses.Update(branchAddress);
            }

            await _context.SaveChangesAsync();
            
            var newValueJson = JsonDocument.Parse(JsonSerializer.Serialize(branchAddress));

            var reason = new Reason
            {
                TableName = TableConstants.BranchAddress,
                RecordId = branchAddress.BranchAddressId,
                OldValue = oldValueJson,         
                NewValue = newValueJson,
                ReasonText = existingBranchAddress == null
                             ? "New BranchAddress Added"
                             : "BranchAddress Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            branchAddress.ReasonId = reason.ReasonId;
            _context.BranchAddresses.Update(branchAddress);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBranchAddress(BranchAddressDto dto, int userId)
        {
            var existingBranchAddress = await _context.BranchAddresses
                .FirstOrDefaultAsync(b => b.BranchAddressId == dto.BranchAddressId && b.IsActive == true);

            if (existingBranchAddress == null)
                throw new Exception("BranchAddress not found");

            var oldValueJson = JsonDocument.Parse(JsonSerializer.Serialize(existingBranchAddress));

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

            var newValueJson = JsonDocument.Parse(JsonSerializer.Serialize(existingBranchAddress));

            var reason = new Reason
            {
                TableName = TableConstants.BranchAddress,
                RecordId = existingBranchAddress.BranchAddressId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "BranchAddress Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            existingBranchAddress.ReasonId = reason.ReasonId;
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

        public async Task DeleteBranchAddress(short branchAddressId, int userId)
        {
            var existingBranchAddress = await _context.BranchAddresses
                .FirstOrDefaultAsync(b => b.BranchAddressId == branchAddressId && b.IsActive == true);

            if (existingBranchAddress == null)
                throw new Exception("BranchAddress not found or already deleted");

            var oldValueJson = JsonDocument.Parse(JsonSerializer.Serialize(existingBranchAddress));

            existingBranchAddress.IsActive = false;
            existingBranchAddress.EditedBy = userId; 
            existingBranchAddress.EditedAt = DateTime.UtcNow;

            _context.BranchAddresses.Update(existingBranchAddress);
            await _context.SaveChangesAsync();

            var newValueJson = JsonDocument.Parse(JsonSerializer.Serialize(existingBranchAddress));

            var reason = new Reason
            {
                TableName = TableConstants.BranchAddress,
                RecordId = existingBranchAddress.BranchAddressId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "BranchAddress Soft Deleted",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            existingBranchAddress.ReasonId = reason.ReasonId;
            _context.BranchAddresses.Update(existingBranchAddress);
            await _context.SaveChangesAsync();
        }
    }
}
