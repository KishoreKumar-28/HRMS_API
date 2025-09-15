using HRMS_Application.Interfaces.CompanyBranchAddressService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.CompanyBranchAddressRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CompanyBranchAddressService
{
    public class CompanyBranchAddressService : ICompanyBranchAddressService
    {
        private readonly ICompanyBranchAddressRepository _repository;
        private readonly IAuditRepository _audit;

        public CompanyBranchAddressService(ICompanyBranchAddressRepository repository, IAuditRepository audit)
        {
            _repository = repository;
            _audit = audit;
        }

        public async Task AddBranchAddress(BranchAddressDto dto, int userId)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "BranchAddressDto cannot be null");
            }

            var existingBranch = await _repository.GetBranchAddressByBranchId(dto.BranchId);

            string? oldValueJson = null;
            BranchAddress branchAddress;

            if (existingBranch == null)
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
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };
            }
            else
            {
                oldValueJson = JsonSerializer.Serialize(existingBranch);

                branchAddress = existingBranch;
                branchAddress.FlatNo = dto.FlatNo;
                branchAddress.BlockName = dto.BlockName;
                branchAddress.Address = dto.Address;
                branchAddress.CityId = dto.CityId;
                branchAddress.StateId = dto.StateId;
                branchAddress.CountryId = dto.CountryId;
                branchAddress.Pincode = dto.Pincode;
                branchAddress.EditedBy = userId;
                branchAddress.EditedAt = DateTime.UtcNow;
            }

            var newValueJson = JsonSerializer.Serialize(branchAddress);

            var auditId = await  _audit.AddAsync(
                TableConstants.BranchAddress,
                branchAddress.BranchAddressId.ToString(),
                oldValueJson,
                newValueJson,
                existingBranch == null ? "New BranchAddress Added" : "BranchAddress Updated",
                userId
                );

            branchAddress.ReasonId = auditId;

            await _repository.AddBranchAddress(branchAddress, userId);
        }

        public async Task UpdateBranchAddress(BranchAddressDto dto, int userId)
        {
            if( dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "BranchAddressDto cannot be null");
            }
            await _repository.UpdateBranchAddress(dto, userId);
        }

        public async Task<IEnumerable<BranchAddress>> GetBranchAddresses(short? branchId = null, short? branchAddressId = null)
        {
            return await _repository.GetBranchAddresses(branchId, branchAddressId);
        }

        public async Task DeleteBranchAddress(short branchAddressId, int userId)
        {
            await _repository.DeleteBranchAddress(branchAddressId, userId);
        }

    }
}
