using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.CompanyBranchRepository
{
    public interface ICompanyBranchRepository
    {
        Task<(IEnumerable<Branch> Branches, int TotalCount)> GetBranches(Guid? companyId = null, short? branchId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default);
        Task AddBranch(Branch branch, int userId, CancellationToken cancellationToken = default);
        Task UpdateBranch(Branch branch, int userId, CancellationToken cancellationToken = default);
        Task DeleteBranch(Branch branch, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task<bool> BranchExists(string branchName, CancellationToken cancellationToken = default);
        Task<Branch?> GetBranchById(short branchId, CancellationToken cancellationToken = default);
    }
}
