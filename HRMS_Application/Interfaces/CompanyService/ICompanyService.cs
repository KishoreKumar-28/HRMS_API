using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.ICompanyService
{
    public interface ICompanyService
    {
        Task<PagedResult<CompanyGetDto>> GetCompanies(Guid? id = null, int pageNo = 1, int pageSize = 10);

        Task AddCompany(string companyName, int userId);
        Task UpdateCompany(Guid companyId, string companyName, int userId);
        Task DeleteCompany(Guid companyId, int userId);

        Task<IEnumerable<CompanyBranchGetDto>> GetCompaniesByIdsAsync(IEnumerable<Guid> companyIds, CancellationToken cancellationToken = default);
    }
}
