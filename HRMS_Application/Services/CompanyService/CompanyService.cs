using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CompanyService
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repository;

        public CompanyService(ICompanyRepository repository)
        {
            _repository = repository;
        }

        public async Task AddCompany(string companyName)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new ValidationException("Company name is required.");
            await _repository.AddCompany(companyName);
        }

        public async Task DeleteCompany(short companyId)
        {
            await _repository.DeleteCompany(companyId);
        }

        public async Task UpdateCompany(short companyId, string companyName)
        {
            if(string.IsNullOrWhiteSpace(companyName) && companyId <= 0)
                throw new ValidationException("Company name and CompanyId is required.");
            await _repository.UpdateCompany(companyId, companyName);
        }

        public async Task<IEnumerable<Company>> GetCompanies(short? id = null)
        {
            return await _repository.GetCompanies(id);
        }


    }
}
