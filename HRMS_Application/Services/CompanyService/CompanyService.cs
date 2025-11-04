using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CompanyService
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repository;
        private readonly IAuditRepository _auditRepository;

        public CompanyService(ICompanyRepository repository, IAuditRepository auditRepository)
        {
            _repository = repository;
            _auditRepository = auditRepository;
        }

        public async Task AddCompany(string companyName, int userId)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new ValidationException("Company name is required.");

            companyName = companyName.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(companyName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Company name can only contain letters and spaces. Numbers or special characters are not allowed.");

            bool exists = await _repository.CompanyExists(companyName);

            if (exists)
                throw new InvalidOperationException($"The company '{companyName}' already exists.");

            var company = new Company
            {
                Name = companyName,
                CreatedBy = userId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var newValueJson = JsonSerializer.Serialize(company);

            var auditLog = await _auditRepository.AddAsync(TableConstants.Company, company.CompanyId.ToString(), null, newValueJson, "Added new Company", userId);

            company.ReasonId = auditLog;

            await _repository.AddCompany(company, userId);
        }

        public async Task DeleteCompany(Guid companyId, int userId)
        {
            if(companyId == Guid.Empty)
            {
                throw new ValidationException("Company ID is required.");
            }

            var company = await _repository.GetCompanyById(companyId);
            if (company == null)
                throw new KeyNotFoundException("Company not found.");

            var oldValue = JsonSerializer.Serialize(company);

            company.IsActive = false;
            company.EditedBy = userId;
            company.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(company);

            var auditLog = await _auditRepository.AddAsync(TableConstants.Company, company.CompanyId.ToString(), oldValue, newValue, "Company marked as inactive (soft delete)", userId);

            company.ReasonId = auditLog;

            await _repository.DeleteCompany(company, userId);
        }

        public async Task UpdateCompany(Guid companyId, string companyName, int userId)
        {
            if(string.IsNullOrWhiteSpace(companyName) && companyId==Guid.Empty)
                throw new ValidationException("Company name and CompanyId is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(companyName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Company name can only contain letters and spaces. Numbers or special characters are not allowed.");

            var company = await _repository.GetCompanyById(companyId);
            if (company == null)
                throw new KeyNotFoundException("Company not found.");

            var oldValue = JsonSerializer.Serialize(company);

            company.Name = companyName.Trim();
            company.EditedBy = userId;
            company.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(company);

            var auditLog = await _auditRepository.AddAsync(TableConstants.Company, company.CompanyId.ToString(), oldValue, newValue, "Updated new Company", userId);

            await _repository.UpdateCompany(company, userId);
        }

        public async Task<PagedResult<CompanyGetDto>> GetCompanies(Guid? id = null, int pageNo = 1, int pageSize = 10)
        {
            var (companies, totalCount) = await _repository.GetCompanies(id, pageNo, pageSize);

            var result = companies.Select(c => new CompanyGetDto
            {
                CompanyId = c.CompanyId,
                Name = c.Name,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                CreatedByName = c.CreatedByNavigation.UserName,
                EditedByName = c.EditedByNavigation?.UserName
            });

            return new PagedResult<CompanyGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<CompanyBranchGetDto>> GetCompaniesByIdsAsync(IEnumerable<Guid> companyIds, CancellationToken cancellationToken = default)
        {
            var companies = await _repository.GetCompaniesByIdsAsync(companyIds, cancellationToken);

            var result = companies.Select(c => new CompanyBranchGetDto
            {
                CompanyId = c.CompanyId,
                Name = c.Name,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                CreatedByName = c.CreatedByNavigation?.UserName ?? null,
                EditedByName = c.EditedByNavigation?.UserName ?? null,

                // Add branch details
                Branches = c.Branches?.Select(b => new BranchsGetDto
                {
                    BranchId = b.BranchId,
                    BranchName = b.BranchName,
                }).ToList()
            });

            return result;
        }

    }
}
