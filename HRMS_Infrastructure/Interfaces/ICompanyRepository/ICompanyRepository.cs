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
        Task AddCompany(string companyName);
        Task UpdateCompany(short companyId, string companyName);
        Task DeleteCompany(short companyId);
    }
}
