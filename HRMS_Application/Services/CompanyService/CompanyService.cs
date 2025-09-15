using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Domain.Models.DTOs.Company;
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

        public async Task AddCompany(string companyName, int userId)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new ValidationException("Company name is required.");
            await _repository.AddCompany(companyName, userId);
        }

        public async Task DeleteCompany(Guid companyId, int userId)
        {
            await _repository.DeleteCompany(companyId, userId);
        }

        public async Task UpdateCompany(Guid companyId, string companyName, int userId)
        {
            if(string.IsNullOrWhiteSpace(companyName) && companyId==Guid.Empty)
                throw new ValidationException("Company name and CompanyId is required.");
            await _repository.UpdateCompany(companyId, companyName, userId);
        }

        public async Task<IEnumerable<CompanyGetDto>> GetCompanies(Guid? id = null)
        {
            return await _repository.GetCompanies(id);
        }


    }
}
