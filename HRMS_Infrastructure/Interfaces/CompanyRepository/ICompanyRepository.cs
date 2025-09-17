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
        Task<IEnumerable<CompanyGetDto>> GetCompanies(Guid? id = null);
        Task AddCompany(Company company, int userId);
        Task<Company?> GetCompanyById(Guid companyId, CancellationToken cancellationToken = default);
        Task<bool> CompanyExists(string companyName, CancellationToken cancellationToken = default);
        Task UpdateCompany(Company company, int userId);
        Task DeleteCompany(Company company, int userId);
    }
}
