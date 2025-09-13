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
        Task AddCompany(string companyName, int userId);
        Task UpdateCompany(Guid companyId, string companyName, int userId);
        Task DeleteCompany(Guid companyId, int userId);
    }
}
