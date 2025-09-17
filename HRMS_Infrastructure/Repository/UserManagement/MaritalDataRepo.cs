using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class MaritalDataRepo : IMaritalData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public MaritalDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<MaritalDatum>> GetListAsync(int? userId = null, int? maritalInfoId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = _hRMSDbContext.MaritalData.AsQueryable();
            if (userId.HasValue) query = query.Where(m => m.UserId == userId.Value);
            if (maritalInfoId.HasValue) query = query.Where(m => m.MaritalInfoId == maritalInfoId.Value);
            if (isActive.HasValue) query = query.Where(m => m.IsActive == isActive.Value);

            return await query.ToListAsync(ct);
        }

        public async Task<MaritalDatum?> GetByIdAsync(int maritalInfoId, CancellationToken ct = default)
            => await _hRMSDbContext.MaritalData.FirstOrDefaultAsync(m => m.MaritalInfoId == maritalInfoId, ct);

        public async Task AddAsync(MaritalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.MaritalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(MaritalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.MaritalData.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

    }
}
