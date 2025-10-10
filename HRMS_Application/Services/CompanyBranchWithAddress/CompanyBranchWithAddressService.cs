using HRMS_Application.Interfaces.CompanyBranchWithAddress;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.CompanyBranchWithAddressRepository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CompanyBranchWithAddress
{
    public class CompanyBranchWithAddressService : ICompanyBranchWithAddressService
    {
        private readonly ICompanyBranchWithAddressRepository _repository;
        private readonly IAuditRepository _audit;

        public CompanyBranchWithAddressService(ICompanyBranchWithAddressRepository repository, IAuditRepository audit)
        {
            _repository = repository;
            _audit = audit;
        }
    
        #region ➕ ADD BRANCH WITH MANDATORY ADDRESS
        public async Task AddBranchWithAddressAsync(BranchAddressDto addressDto, int userId, CancellationToken ct = default)
        {
            if (addressDto.CompanyId == Guid.Empty)
                throw new ArgumentException("Invalid companyId.");

            if (string.IsNullOrWhiteSpace(addressDto.BranchName))
                throw new ArgumentException("Branch name is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(addressDto.BranchName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Branch name can only contain letters and spaces. Numbers or special characters are not allowed.");
            if (addressDto == null)
                throw new ArgumentNullException(nameof(addressDto), "BranchAddress is mandatory.");

            if (await _repository.BranchExists(addressDto.BranchName, ct))
                throw new InvalidOperationException($"The branch '{addressDto.BranchName}' already exists.");

            var branch = new Branch
            {
                CompanyId = addressDto.CompanyId,
                BranchName = addressDto.BranchName.Trim(),
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var branchAddress = new BranchAddress
            {
                FlatNo = addressDto.FlatNo,
                BlockName = addressDto.BlockName,
                Address = addressDto.Address,
                CityId = addressDto.CityId,
                StateId = addressDto.StateId,
                CountryId = addressDto.CountryId,
                Pincode = addressDto.Pincode,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                CompanyId = addressDto.CompanyId,
                IsActive = true
            };

            await _repository.AddOrUpdateBranchWithAddressAsync(branch, branchAddress, ct);
            var newValue = new
            {
                Branch = new
                {
                    branch.BranchId,
                    branch.BranchName,
                    branch.CreatedBy,
                    branch.CreatedAt,
                    branch.IsActive
                },
                Address = new
                {
                    branchAddress.BranchAddressId,
                    branchAddress.FlatNo,
                    branchAddress.BlockName,
                    branchAddress.Address,
                    branchAddress.CityId,
                    branchAddress.StateId,
                    branchAddress.CountryId,
                    branchAddress.Pincode,
                    branchAddress.CreatedBy,
                    branchAddress.CreatedAt,
                    branchAddress.IsActive
                }
            };
            await _audit.AddAsync(
                TableConstants.Branch,
                branch.BranchId.ToString(),
                null,
                newValue,
                "New Branch Created with Address",
                userId
            );
        }
        #endregion

        #region ✏️ UPDATE BRANCH AND ADDRESS (Conditional Null Mapping)
        public async Task UpdateBranchWithAddressAsync(
    BranchAddressDto addressDto,
    int userId,
    CancellationToken ct = default)
        {
            if (addressDto == null)
                throw new ArgumentNullException(nameof(addressDto), "BranchAddressDto cannot be null.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(addressDto.BranchName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Branch name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Validate existing data
            var existingBranch = await _repository.GetBranchById(addressDto.BranchId, ct)
                ?? throw new KeyNotFoundException("Branch not found.");

            var existingAddress = await _repository.GetAddressByBranchIdAsync(addressDto.BranchId, ct)
                ?? throw new KeyNotFoundException("Branch address not found.");

            // Keep snapshot before update for audit (only serializable data)
            var oldValue = new
            {
                Branch = new
                {
                    existingBranch.BranchId,
                    existingBranch.BranchName,
                    existingBranch.EditedBy,
                    existingBranch.EditedAt
                },
                Address = new
                {
                    existingAddress.BranchAddressId,
                    existingAddress.FlatNo,
                    existingAddress.BlockName,
                    existingAddress.Address,
                    existingAddress.CityId,
                    existingAddress.StateId,
                    existingAddress.CountryId,
                    existingAddress.Pincode,
                    existingAddress.EditedBy,
                    existingAddress.EditedAt
                }
            };

            // Update Branch (if FE passed new values)
            if (!string.IsNullOrWhiteSpace(addressDto.BranchName))
                existingBranch.BranchName = addressDto.BranchName.Trim();

            existingBranch.EditedBy = userId;
            existingBranch.EditedAt = DateTime.UtcNow;

            // Update BranchAddress (conditionally if FE sent non-null)
            existingAddress.FlatNo = addressDto.FlatNo ?? existingAddress.FlatNo;
            existingAddress.BlockName = !string.IsNullOrWhiteSpace(addressDto.BlockName)
                ? addressDto.BlockName
                : existingAddress.BlockName;
            existingAddress.Address = !string.IsNullOrWhiteSpace(addressDto.Address)
                ? addressDto.Address
                : existingAddress.Address;

            if (addressDto.CityId.HasValue)
            {
                existingAddress.CityId = addressDto.CityId.Value;
                existingAddress.City = null;
            }

            if (addressDto.StateId.HasValue)
            {
                existingAddress.StateId = addressDto.StateId.Value;
                existingAddress.State = null;
            }
                
            if (addressDto.CountryId.HasValue)
            {
                existingAddress.CountryId = addressDto.CountryId.Value;
                existingAddress.Country = null;

            }

            existingAddress.Pincode = addressDto.Pincode ?? existingAddress.Pincode;

            existingAddress.EditedBy = userId;
            existingAddress.EditedAt = DateTime.UtcNow;

            // Transaction-safe save (rollback if failure)
            await _repository.AddOrUpdateBranchWithAddressAsync(existingBranch, existingAddress, ct);

            // Prepare new values for audit (only serializable data)
            var newValue = new
            {
                Branch = new
                {
                    existingBranch.BranchId,
                    existingBranch.BranchName,
                    existingBranch.EditedBy,
                    existingBranch.EditedAt
                },
                Address = new
                {
                    existingAddress.BranchAddressId,
                    existingAddress.FlatNo,
                    existingAddress.BlockName,
                    existingAddress.Address,
                    existingAddress.CityId,
                    existingAddress.StateId,
                    existingAddress.CountryId,
                    existingAddress.Pincode,
                    existingAddress.EditedBy,
                    existingAddress.EditedAt
                }
            };

            // Add audit entry with old/new comparison
            await _audit.AddAsync(
                TableConstants.Branch,
                addressDto.BranchId.ToString(),
                oldValue,
                newValue,
                "Branch & Address Updated (Conditional Merge)",
                userId
            );
        }

        #endregion

        #region 📦 GET BRANCHES
        public async Task<PagedResult<BranchGetDto>> GetBranchesAsync(
            Guid? companyId = null,
            short? branchId = null,
            string? searchTerm = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default)
        {
            var (branches, totalCount) = await _repository.GetBranchesAsync(companyId, branchId, searchTerm, pageNo, pageSize, ct);

            var result = branches.Select(b => new BranchGetDto
            {
                BranchId = b.BranchId,
                BranchName = b.BranchName,
                CompanyId = b.CompanyId,
                CompanyName = b.Company?.Name,
                CreatedAt = (DateTime)b.CreatedAt,
                EditedAt = b.EditedAt,
                CreatedByName = b.CreatedByNavigation?.UserName,
                EditedByName = b.EditedByNavigation?.UserName,
                Address = b.BranchAddresses?.Select(a => new CompanyBranchAddressGetDto
                {
                    BranchAddressId = a.BranchAddressId,
                    FlatNo = a.FlatNo,
                    BlockName = a.BlockName,
                    Address = a.Address,                   
                    City = a.City == null ? null : new CityDto
                    {
                        CityId = a.City.CityId,
                        CityName = a.City.CityName,
                        IsActive = a.City.IsActive,
                        CreatedBy = a.City.CreatedBy,
                        EditedBy = a.City.EditedBy,
                        CreatedAt = a.City.CreatedAt,
                        EditedAt = a.City.EditedAt,
                    },
                    State = a.State == null ? null : new StateDto
                    {
                        StateId = a.State.StateId,
                        StateName = a.State.StateName,
                        IsActive = a.State.IsActive,
                        CreatedBy = a.State.CreatedBy,
                        EditedBy = a.State.EditedBy,
                        CreatedAt = a.State.CreatedAt,
                        EditedAt = a.State.EditedAt,
                    },
                    Country = a.Country == null ? null : new CountryDto
                    {
                        CountryId = a.Country.CountryId,
                        CountryName = a.Country.CountryName,
                        IsActive = a.Country.IsActive,
                        CreatedBy = a.Country.CreatedBy,
                        EditedBy = a.Country.EditedBy,
                        CreatedAt = a.Country.CreatedAt,
                        EditedAt = a.Country.EditedAt,
                    },
                    Pincode = a.Pincode?.ToString(),
                    CreatedByName = a.CreatedByNavigation.UserName,
                    EditedByName = a.EditedByNavigation?.UserName
                }).FirstOrDefault()
            });

            return new PagedResult<BranchGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
        #endregion

        #region ❌ DELETE (SOFT DELETE)
        public async Task DeleteBranchAsync(short branchId, int userId, CancellationToken ct = default)
        {
            var branch = await _repository.GetBranchById(branchId, ct)
                ?? throw new KeyNotFoundException("Branch not found.");

            var address = await _repository.GetAddressByBranchIdAsync(branchId, ct)
                ?? throw new KeyNotFoundException("BranchAddress not found (mandatory).");

            await _repository.SoftDeleteBranchAsync(branch, address, ct);

            var oldValue = new
            {
                Branch = new
                {
                    branch.BranchId,
                    branch.BranchName,
                    branch.CreatedBy,
                    branch.CreatedAt,
                    branch.EditedBy,
                    branch.EditedAt,
                    branch.IsActive
                },
                Address = new
                {
                    address.BranchAddressId,
                    address.FlatNo,
                    address.BlockName,
                    address.Address,
                    address.CityId,
                    address.StateId,
                    address.CountryId,
                    address.Pincode,
                    address.CreatedBy,
                    address.CreatedAt,
                    address.EditedBy,
                    address.EditedAt,
                    address.IsActive
                }
            };

            await _audit.AddAsync(
                TableConstants.Branch,
                branchId.ToString(),
                oldValue,
                null,
                "Branch & Address Soft Deleted",
                userId
            );
        }
        #endregion
    }
}
