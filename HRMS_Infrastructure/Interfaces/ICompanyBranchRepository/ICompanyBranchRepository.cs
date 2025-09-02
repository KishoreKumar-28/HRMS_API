using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.ICompanyBranchRepository
{
    public interface ICompanyBranchRepository
    {
        Task<IEnumerable<Branch>> GetBranches(short? companyId = null, short? branchId = null);
        Task AddBranch(short companyId, string branchName);
        Task UpdateBranch(short branchId, short companyId, string branchName);
        Task DeleteBranch(short branchId);
    }
}
