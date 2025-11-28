using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.CostCenter;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.CostCenter
{
    public class CostCenterRepository : ICostCenterRepository
    {
        private readonly HRMSDbContext _context;

        public CostCenterRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(HRMS_Domain.Models.Entity.CostCenter entity, CancellationToken ct = default)
        {
            _context.CostCenters.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> ExistsByCodeAsync(Guid companyId, string code, long? excludeId = null, CancellationToken ct = default)
        {
            return await _context.CostCenters.AnyAsync(c =>
            c.CompanyId == companyId &&
            c.CostCenterCode.ToLower() == code.ToLower() &&
            c.IsActive == true &&
            (!excludeId.HasValue || c.CostCenterId != excludeId.Value),
            ct);
        }

        public async Task<bool> ExistsByNameAsync(Guid companyId, string name, long? excludeId = null, CancellationToken ct = default)
        {
            return await _context.CostCenters.AnyAsync(c =>
            c.CompanyId == companyId &&
            c.CostCenterName.ToLower() == name.ToLower() &&
            c.IsActive == true &&
            (!excludeId.HasValue || c.CostCenterId != excludeId.Value),
            ct);
        }

        public async Task<List<HRMS_Domain.Models.Entity.CostCenter>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _context.CostCenters
            .Where(x => x.CompanyId == companyId && x.IsActive == true)
            .OrderBy(x => x.CostCenterName)
            .ToListAsync(ct);
        }

        public async Task<HRMS_Domain.Models.Entity.CostCenter?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _context.CostCenters.FirstOrDefaultAsync(x => x.CostCenterId == id && x.IsActive == true);
        }

        public async Task UpdateAsync(HRMS_Domain.Models.Entity.CostCenter entity, CancellationToken ct = default)
        {
            _context.CostCenters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task SoftDeleteAsync(long costCenterId, CancellationToken ct = default)
        {
            var entity = await _context.CostCenters
                .FirstOrDefaultAsync(c => c.CostCenterId == costCenterId, ct);

            if (entity == null)
                throw new KeyNotFoundException("Cost Center not found.");

            entity.IsActive = false;
            entity.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);
        }
    }
}
