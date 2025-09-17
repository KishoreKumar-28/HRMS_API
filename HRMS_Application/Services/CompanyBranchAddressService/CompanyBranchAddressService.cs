using HRMS_Application.Interfaces.CompanyBranchAddressService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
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

        public async Task AddBranchAddress(BranchAddressDto dto, int userId, Guid companyId)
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
                    CompanyId = companyId,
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
                branchAddress.CompanyId = companyId;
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

            await _repository.AddBranchAddress(branchAddress, userId, companyId);
        }

        public async Task UpdateBranchAddress(BranchAddressDto dto, int userId, Guid companyId)
        {
            if( dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "BranchAddressDto cannot be null");
            }

            var existingBranchAddress = await _repository.GetBranchAddressByBranchId(dto.BranchId);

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
            existingBranchAddress.CompanyId = companyId;
            existingBranchAddress.EditedAt = DateTime.UtcNow;


            var newValueJson = JsonSerializer.Serialize(existingBranchAddress);

            var auditlog = await _audit.AddAsync(TableConstants.BranchAddress, existingBranchAddress.BranchAddressId.ToString(), oldValueJson, newValueJson, "BranchAddress Updated", userId);


            await _repository.UpdateBranchAddress(existingBranchAddress, userId, companyId);
        }

        public async Task<PagedResult<CompanyBranchAddressGetDto>> GetBranchAddresses(short? branchId = null, short? branchAddressId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var (branchAddresses, totalCount) = await _repository.GetBranchAddress(
            branchId, branchAddressId, pageNo, pageSize, cancellationToken);

            var result = branchAddresses.Select(ba => new CompanyBranchAddressGetDto
            {
                BranchAddressId = ba.BranchAddressId,
                FlatNo = ba.FlatNo,
                BlockName = ba.BlockName,
                Address = ba.Address,
                City = ba.City?.CityName,
                State = ba.State?.StateName,
                Country = ba.Country?.CountryName,
                Pincode = ba.Pincode.ToString(),
                CreatedByName = ba.CreatedByNavigation?.UserName,
                EditedByName = ba.EditedByNavigation?.UserName,
            });

            return new PagedResult<CompanyBranchAddressGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };

        }

        public async Task DeleteBranchAddress(short branchAddressId, int userId, Guid companyId)
        {
            if(branchAddressId <= 0)
            {
                throw new ArgumentNullException("BranchAddressId need to greater than 1");
            }


            var existingBranchAddress = await _repository.GetBranchAddressById(branchAddressId);

            if (existingBranchAddress == null)
                throw new Exception("BranchAddress not found or already deleted.");

            var oldValueJson = JsonSerializer.Serialize(existingBranchAddress);

            existingBranchAddress.IsActive = false;
            existingBranchAddress.EditedBy = userId;
            existingBranchAddress.EditedAt = DateTime.UtcNow;
            existingBranchAddress.CompanyId = companyId;

            var newValueJson = JsonSerializer.Serialize(existingBranchAddress);

            var auditId = await _audit.AddAsync(
                TableConstants.BranchAddress,
                existingBranchAddress.BranchAddressId.ToString(),
                oldValueJson,
                newValueJson,
                "BranchAddress Soft Deleted",
                userId
                );

            existingBranchAddress.ReasonId = auditId;

            await _repository.DeleteBranchAddress(existingBranchAddress, userId, companyId);
        }

    }
}
