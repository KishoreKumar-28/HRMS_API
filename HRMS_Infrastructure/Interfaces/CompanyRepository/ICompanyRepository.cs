using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.ICompanyrepository
{
    public interface ICompanyRepository
    {
        Task<(IEnumerable<Company> Companies, int TotalCount)> GetCompanies(Guid? id = null, int pageNo = 1, int pageSize = 10);
        Task AddCompany(Company company, int userId);
        Task<Company?> GetCompanyById(Guid companyId, CancellationToken cancellationToken = default);
        Task<bool> CompanyExists(string companyName, CancellationToken cancellationToken = default);
        Task UpdateCompany(Company company, int userId);
        Task DeleteCompany(Company company, int userId);
        Task<IEnumerable<Company>> GetCompaniesByIdsAsync(IEnumerable<Guid> companyIds, CancellationToken cancellationToken = default);
    }
}
