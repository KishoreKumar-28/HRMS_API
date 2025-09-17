using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HRMS_Infrastructure.Repository.CompanyRepo
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly HRMSDbContext _context;

        public CompanyRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddCompany(Company company, int userId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            if(company == null)
            {
                throw new ArgumentNullException(nameof(company));
            }

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }

        public async Task<bool> CompanyExists(string companyName, CancellationToken cancellationToken = default)
        {
            return await _context.Companies
                .AnyAsync(c => c.Name.ToLower() == companyName.ToLower() && c.IsActive == true, cancellationToken);
        }

        public async Task<Company?> GetCompanyById(Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.Companies.FindAsync(new object[] { companyId }, cancellationToken);
        }

        public async Task UpdateCompany(Company company, int userId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
          
            await transaction.CommitAsync();
        }

        public async Task<IEnumerable<Company>> GetCompanies(Guid? id = null)
        {
            //var query = from company in _context.Companies
            //            join createdBy in _context.Users on company.CreatedBy equals createdBy.UserId
            //            join editedBy in _context.Users on company.EditedBy equals editedBy.UserId into editedByGroup
            //            from editedBy in editedByGroup.DefaultIfEmpty()
            //            where company.IsActive == true
            //            select new CompanyGetDto
            //            {
            //                CompanyId = company.CompanyId,
            //                Name = company.Name,
            //                IsActive = company.IsActive,
            //                CreatedAt = company.CreatedAt,
            //                EditedAt = company.EditedAt,
            //                CreatedByName = createdBy.UserName,
            //                EditedByName = editedBy != null ? editedBy.UserName : null
            //            };

            var query = _context.Companies
                        .Include(c => c.CreatedByNavigation)
                        .Include(c => c.EditedByNavigation)
                        .Where(c => c.IsActive == true);

            if (id.HasValue && id != Guid.Empty)
            {
                query = query.Where(c => c.CompanyId == id.Value);
            }

            return await query.ToListAsync();
        }

        public async Task DeleteCompany(Company company, int userId)
        {
            if (company == null)
            {
                throw new ArgumentNullException(nameof(company));
            }

            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
        }

    }
}
