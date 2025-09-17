using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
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
        Task<PagedResult<CompanyBranchAddressGetDto>> GetBranchAddresses(short? branchId = null, short? branchAddressId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default);
        Task DeleteBranchAddress(short branchAddressId, int userId, Guid companyId);
    }
}
