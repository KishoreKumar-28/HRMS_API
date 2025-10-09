using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.CompanyBranchWithAddressRepository
{
    public interface ICompanyBranchWithAddressRepository
    {         
        Task<bool> BranchExists(string branchName, CancellationToken cancellationToken = default);
        Task<Branch?> GetBranchById(short branchId, CancellationToken cancellationToken = default);

        Task<BranchAddress?> GetAddressByBranchIdAsync(short branchId, CancellationToken cancellationToken = default);
        Task AddOrUpdateBranchWithAddressAsync(Branch branch, BranchAddress branchAddress, CancellationToken ct = default);
        Task<(IEnumerable<Branch> Branches, int TotalCount)> GetBranchesAsync(
            Guid? companyId = null,
            short? branchId = null,
            string? searchTerm = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default);
        Task SoftDeleteBranchAsync(Branch branch, BranchAddress address, CancellationToken ct = default);
    }
}
