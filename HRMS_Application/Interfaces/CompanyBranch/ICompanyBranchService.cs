using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.CompanyBranch
{
    public interface ICompanyBranchService
    {
        Task<PagedResult<BranchGetDto>> GetBranches(Guid? companyId = null, short? branchId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default);
        Task AddBranch(Guid companyId, string branchName, int userId, CancellationToken cancellationToken = default);
        Task UpdateBranch(short branchId, Guid companyId, string branchName, int userId, CancellationToken cancellationToken = default);
        Task DeleteBranch(short branchId, int userId, Guid companyId, CancellationToken cancellationToken = default);
    }
}
