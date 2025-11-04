using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class PersonalDataRepo : IPersonalData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public PersonalDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<PersonalDatum>> GetPersonalDataListAsync(
            int? userId = null,
            int? personalId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = _hRMSDbContext.PersonalData.AsQueryable();

            if (userId.HasValue)
                query = query.Where(p => p.UserId == userId);

            if (personalId.HasValue)
                query = query.Where(p => p.PersonalId == personalId);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive);

            return await query
                .Include(p => p.User)                 // navigation property
                .Include(p => p.CreatedByNavigation) // created by user
                .Include(p => p.EditedByNavigation)  // edited by user
                .ToListAsync(ct);
        }

        public async Task<PersonalDatum?> GetByIdAsync(int personalId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PersonalData.FindAsync(new object[] { personalId }, ct);
        }

        public async Task<bool> ExistsAsync(string officialEmail, int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PersonalData.AnyAsync(p =>
                p.OfficialEmail == officialEmail && p.UserId == userId, ct);
        }

        public async Task<int> AddAsync(PersonalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.PersonalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
            return entity.PersonalId;
        }

        public async Task UpdateAsync(PersonalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.PersonalData.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public IQueryable<PersonalDatum> GetPersonalDataQueryable(
    string? searchText,
    int? userId,
    int? personalId,
    bool? isActive)
        {
            var query = _hRMSDbContext.PersonalData
                .AsNoTracking()
                .Include(p => p.User)                 // user navigation property
                .Include(p => p.CreatedByNavigation)  // created by
                .Include(p => p.EditedByNavigation)   // edited by
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(p => p.UserId == userId.Value);

            if (personalId.HasValue)
                query = query.Where(p => p.PersonalId == personalId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(p =>
                    (!string.IsNullOrEmpty(p.Name) && p.Name.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrEmpty(p.ShortName) && p.ShortName.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrEmpty(p.OfficialEmail) && p.OfficialEmail.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrEmpty(p.PersonalEmail) && p.PersonalEmail.ToLower().Contains(searchText)) 
                   
                );
            }

            return query;
        }
        public async Task<IEnumerable<PersonalDatum>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PersonalData
                .AsNoTracking()
                .Where(p => p.UserId == userId && p.IsActive == true)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .ToListAsync(ct);
        }

        public async Task<bool> ExistsContactNumberAsync(string contactNumber, Guid companyId, CancellationToken ct = default)
        {
            return await (from p in _hRMSDbContext.PersonalData
                          join u in _hRMSDbContext.Users on p.UserId equals u.UserId
                          where p.ContactNumber == contactNumber
                                && u.CompanyId == companyId
                          select p).AnyAsync(ct);
        }

        public async Task<bool> ExcludeContactNumberAsync(
    string contactNumber, Guid companyId, int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PersonalData
                .Join(_hRMSDbContext.Users,
                      p => p.UserId,
                      u => u.UserId,
                      (p, u) => new { p, u })
                .AnyAsync(x =>
                    (x.p.ContactNumber == contactNumber || x.p.AlternateContactNumber == contactNumber)
                    && x.u.CompanyId == companyId
                    && x.p.UserId != userId, 
                    ct);
        }

    }
}
