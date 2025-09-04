using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.CompanyBranchAddressRepository
{
    public interface ICompanyBranchAddressRepository
    {
        Task AddBranchAddress(BranchAddressDto dto, int userId);
        Task UpdateBranchAddress(BranchAddressDto dto, int userId);
        Task<IEnumerable<BranchAddress>> GetBranchAddresses(short? branchId = null, short? branchAddressId = null);
        Task DeleteBranchAddress(short branchAddressId, int userId);
    }
}
