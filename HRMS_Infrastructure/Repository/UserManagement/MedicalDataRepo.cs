using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class MedicalDataRepo : IMedicalData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public MedicalDataRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<MedicalDatum>> GetListAsync(int? userId = null, int? medicalId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = _hRMSDbContext.MedicalData.AsQueryable();

            if (userId.HasValue) query = query.Where(m => m.UserId == userId.Value);
            if (medicalId.HasValue) query = query.Where(m => m.MedicalId == medicalId.Value);
            if (isActive.HasValue) query = query.Where(m => m.IsActive == isActive.Value);

            return await query.ToListAsync(ct);
        }

        public async Task<MedicalDatum?> GetByIdAsync(int medicalId, CancellationToken ct = default)
            => await _hRMSDbContext.MedicalData.FirstOrDefaultAsync(m => m.MedicalId == medicalId, ct);

        public async Task AddAsync(MedicalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.MedicalData.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(MedicalDatum entity, CancellationToken ct = default)
        {
            _hRMSDbContext.MedicalData.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

    }
}
