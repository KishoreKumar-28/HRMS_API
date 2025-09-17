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
    }
}
