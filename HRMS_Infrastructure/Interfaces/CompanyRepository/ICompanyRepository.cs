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
        Task AddCompany(string companyName, int userId);
        Task UpdateCompany(short companyId, string companyName, int userId);
        Task DeleteCompany(short companyId, int userId);
    }
}
