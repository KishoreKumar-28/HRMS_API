using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.CompanyBranchAddressService
{
    public interface ICompanyBranchAddressService
    {
        Task AddBranchAddress(BranchAddressDto dto, int userId, Guid companyId);
        Task UpdateBranchAddress(BranchAddressDto dto, int userId, Guid companyId);
        Task<IEnumerable<BranchAddress>> GetBranchAddresses(short? branchId = null, short? branchAddressId = null);
        Task DeleteBranchAddress(short branchAddressId, int userId, Guid companyId);
    }
}
