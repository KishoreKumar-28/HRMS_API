using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.CompanyRepo
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly HRMSDbContext _context;

        public CompanyRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddCompany(string companyName, int userId)
        {
            bool companyExists = await _context.Companies
                .AnyAsync(c => c.Name.ToLower() == companyName.ToLower());

            if (companyExists)
            {
                throw new InvalidOperationException($"The company '{companyName}' already exists.");
            }

            var company = new Company
            {
                Name = companyName,                
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow                
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            var newValueJson =
                JsonSerializer.Serialize(company);

            var reason = new AuditLog
            {
                TableName = TableConstants.Company,
                RecordId = company.CompanyId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Added new Company",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };


            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            company.ReasonId = reason.AuditId;
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCompany(Guid companyId, string companyName, int userId)
        {
            var company = await _context.Companies.FindAsync(companyId);
            if (company == null || String.IsNullOrEmpty(companyName)) throw new KeyNotFoundException("Company not found");

            var oldValue = JsonSerializer.Serialize(company);

            company.Name = companyName;            
            company.EditedBy = userId;
            company.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var newValue = JsonSerializer.Serialize(company);

            var reason = new AuditLog
            {
                TableName = TableConstants.Company,
                RecordId = company.CompanyId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Updated company details",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CompanyGetDto>> GetCompanies(Guid? id = null)
        {
            var query = from company in _context.Companies
                        join createdBy in _context.Users on company.CreatedBy equals createdBy.UserId
                        join editedBy in _context.Users on company.EditedBy equals editedBy.UserId into editedByGroup
                        from editedBy in editedByGroup.DefaultIfEmpty()
                        where company.IsActive == true
                        select new CompanyGetDto
                        {
                            CompanyId = company.CompanyId,
                            Name = company.Name,
                            IsActive = company.IsActive,
                            CreatedAt = company.CreatedAt,
                            EditedAt = company.EditedAt,
                            CreatedByName = createdBy.UserName,
                            EditedByName = editedBy != null ? editedBy.UserName : null
                        };

            if (id.HasValue && id != Guid.Empty)
            {
                query = query.Where(c => c.CompanyId == id.Value);
            }

            return await query.ToListAsync();
        }

        public async Task DeleteCompany(Guid companyId, int userId)
        {
            var company = await _context.Companies.FindAsync(companyId);
            if (company == null) throw new KeyNotFoundException("Company not found");

            var oldValue = JsonSerializer.Serialize(company);

            company.IsActive = false;
            company.EditedBy = userId;
            company.EditedAt = DateTime.UtcNow;

            _context.Companies.Update(company);
            await _context.SaveChangesAsync();

            var newValue = JsonSerializer.Serialize(company);

            var reason = new AuditLog
            {
                TableName = TableConstants.Company,
                RecordId = company.CompanyId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Company marked as inactive (soft delete)",
                EditedAt = DateTime.UtcNow,
                EditBy = userId
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            company.ReasonId = reason.AuditId;
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
        }

    }
}
