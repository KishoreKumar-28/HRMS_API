using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AppraisalCycle;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.AppraisalCycle
{
    public class AppraisalCycleRepository : IAppraisalCycleRepository
    {
        private readonly HRMSDbContext _context;

        public AppraisalCycleRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddCycleAsync(AppraisalCycleMaster entity, CancellationToken ct = default)
        {
            _context.AppraisalCycleMasters.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<AppraisalCycleMaster>> GetCyclesWithQuartersAsync(
        Guid companyId,
        CancellationToken ct)
        {
            return await _context.AppraisalCycleMasters
                .AsNoTracking()
                .Include(c => c.QuarterMasters)
                .Where(c =>
                    c.CompanyId == companyId &&
                    c.IsActive == true)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<AppraisalCycleMaster?> GetCycleByIdAsync(
            int cycleId,
            CancellationToken ct)
        {
            return await _context.AppraisalCycleMasters
                .FirstOrDefaultAsync(c =>
                    c.CycleId == cycleId &&
                    c.IsActive == true,
                    ct);
        }

        public async Task<AppraisalCycleMaster?> GetCycleByIdWithQuartersAsync(
            int cycleId,
            Guid companyId,
            CancellationToken ct)
        {
            return await _context.AppraisalCycleMasters
                .AsNoTracking()
                .Include(c => c.QuarterMasters)
                .FirstOrDefaultAsync(c =>
                    c.CycleId == cycleId &&
                    c.CompanyId == companyId &&
                    c.IsActive == true,
                    ct);
        }

        public async Task UpdateCycleAsync(
            AppraisalCycleMaster cycle,
            CancellationToken ct)
        {
            _context.AppraisalCycleMasters.Update(cycle);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> CycleExistsAsync(
            Guid companyId,
            string cycleName,
            DateOnly startDate,
            DateOnly endDate,
            CancellationToken ct)
        {
            return await _context.AppraisalCycleMasters
                .AnyAsync(c =>
                    c.CompanyId == companyId &&
                    c.IsActive == true &&
                    c.CycleName == cycleName &&
                    c.CycleStartDate == startDate &&
                    c.CycleEndDate == endDate,
                    ct);
        }

    }
}
