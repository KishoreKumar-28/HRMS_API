using HRMS_Application.Interfaces.CompanyBranchAddressService;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CompanyBranchAddressRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CompanyBranchAddressService
{
    public class CompanyBranchAddressService : ICompanyBranchAddressService
    {
        private readonly ICompanyBranchAddressRepository _repository;

        public CompanyBranchAddressService(ICompanyBranchAddressRepository repository)
        {
            _repository = repository;
        }

        public async Task AddBranchAddress(BranchAddressDto dto, int userId)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "BranchAddressDto cannot be null");
            }
            await _repository.AddBranchAddress(dto, userId);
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
