using HRMS_Domain.Models.DTOs.Companies;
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
        Task<IEnumerable<Company>> GetCompanies(short? id = null);
        Task AddCompany(CompanyDto dto);
        Task UpdateCompany(short id, CompanyDto dto);
        Task DeleteCompany(short id);
    }
}
