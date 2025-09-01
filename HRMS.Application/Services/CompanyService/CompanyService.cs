using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Domain.Models.DTOs.Companies;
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

        public async Task AddCompany(CompanyDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ValidationException("Company name is required.");
            await _repository.AddCompany(dto);
        }

        public async Task DeleteCompany(short id)
        {
            await _repository.DeleteCompany(id);
        }

        public async Task UpdateCompany(short id, CompanyDto dto)
        {
            await _repository.UpdateCompany(id, dto);
        }

        public async Task<IEnumerable<Company>> GetCompanies(short? id = null)
        {
            return await _repository.GetCompanies(id);
        }


    }
}
