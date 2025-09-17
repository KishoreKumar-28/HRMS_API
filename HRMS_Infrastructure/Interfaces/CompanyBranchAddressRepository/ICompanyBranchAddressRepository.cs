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
        Task AddBranchAddress(BranchAddress branchAddress, int userId, Guid companyId);
        Task UpdateBranchAddress(BranchAddress branchAddress, int userId, Guid companyId);
        Task<(IEnumerable<BranchAddress> BranchAddresses, int TotalCount)> GetBranchAddress(short? branchId = null, short? branchAddressId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default);
        Task<BranchAddress?> GetBranchAddressByBranchId(int branchId);
        Task<BranchAddress?> GetBranchAddressById(short branchAddressId);
        Task DeleteBranchAddress(BranchAddress branchAddress, int userId, Guid companyId);
    }
}
