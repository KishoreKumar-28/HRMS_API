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
        Task<IEnumerable<BranchGetDto>> GetBranches(Guid? companyId = null, short? branchId = null, CancellationToken cancellationToken = default);
        Task AddBranch(Guid companyId, string branchName, int userId, CancellationToken cancellationToken = default);
        Task UpdateBranch(short branchId, Guid companyId, string branchName, int userId, CancellationToken cancellationToken = default);
        Task DeleteBranch(short branchId, int userId, CancellationToken cancellationToken = default);
    }
}
