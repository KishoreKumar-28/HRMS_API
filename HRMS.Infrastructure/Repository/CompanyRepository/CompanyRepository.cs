using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        public async Task AddCompany(CompanyDto dto)
        {
            var company = new Company
            {
                Name = dto.Name,
                IsActive = dto.IsActive,
                AddedBy = dto.AddedBy,
                CreatedAt = DateTime.UtcNow
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            var reason = new Reason
            {
                TableName = TableConstants.Company,
                RecordId = company.CompanyId,
                ColumnName = ColumnConstants.CompanyName,
                OldValue = null,
                NewValue = dto.Name,
                ReasonText = "Added new Company",
                EditBy = dto.AddedBy,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCompany(short id, CompanyDto dto)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) throw new KeyNotFoundException("Company not found");

            var oldName = company.Name;
            var oldActive = company.IsActive?.ToString();

            company.Name = dto.Name;
            company.IsActive = dto.IsActive;
            company.EditedBy = dto.AddedBy;
            company.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            company.Name = dto.Name;
            company.IsActive = dto.IsActive;
            company.EditedBy = dto.AddedBy;
            company.EditedAt = DateTime.UtcNow;

            var reason = new Reason
            {
                TableName = TableConstants.Company,
                RecordId = company.CompanyId,
                ColumnName = "Name,IsActive",
                OldValue = $"Name={oldName},IsActive={oldActive}",
                NewValue = $"Name={dto.Name},IsActive={dto.IsActive}",
                ReasonText = "Updated company details",
                EditBy = dto.AddedBy,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Company>> GetCompanies(short? id = null)
        {
            if (id.HasValue)
            {
                var company = await _context.Companies
                    .Where(c => c.CompanyId == id.Value)
                    .ToListAsync();
                return company;
            }

            return await _context.Companies.ToListAsync();
        }

        public async Task DeleteCompany(short id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) throw new KeyNotFoundException("Company not found");

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
        }

    }
}
