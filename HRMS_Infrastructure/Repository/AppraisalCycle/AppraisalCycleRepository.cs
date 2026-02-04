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


        public async Task<(List<AppraisalCycleMaster> Cycles, int TotalCount)>
            GetCyclesAsync(
            Guid companyId,
            int? cycleId,
            string? search,
            int? year,
            int pageNo,
            int pageSize,
            CancellationToken ct)
        {
            var query = _context.AppraisalCycleMasters
                .AsNoTracking()
                .Include(c => c.QuarterMasters)
                .Where(c =>
                    c.CompanyId == companyId &&
                    c.IsActive == true);

            // Get by ID (details view)
            if (cycleId.HasValue)
            {
                query = query.Where(c => c.CycleId == cycleId.Value);

                var cycle = await query.ToListAsync(ct);
                return (cycle, cycle.Count);
            }

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c =>
                    c.CycleName.ToLower().Contains(s));
            }

            // Year filter
            if (year.HasValue)
            {
                query = query.Where(c =>
                    c.CycleStartDate.Year == year.Value ||
                    c.CycleEndDate.Year == year.Value);
            }

            var totalCount = await query.CountAsync(ct);

            var cycles = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (cycles, totalCount);
        }



        public async Task UpdateCycleAsync(
            AppraisalCycleMaster cycle,
            CancellationToken ct)
        {
            _context.AppraisalCycleMasters.Update(cycle);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> CycleNameExistsAsync(
            Guid companyId,
            string cycleName,
            CancellationToken ct)
        {
            return await _context.AppraisalCycleMasters
                .AnyAsync(c =>
                    c.CompanyId == companyId &&
                    c.IsActive == true &&
                    c.CycleName.ToLower() == cycleName.ToLower(),
                    ct);
        }

        public async Task<bool> FinancialYearExistsAsync(
    Guid companyId,
    int startYear,
    int endYear,
    int? excludeCycleId,
    CancellationToken ct)
        {
            return await _context.AppraisalCycleMasters
                .AnyAsync(c =>
                    c.CompanyId == companyId &&
                    c.IsActive == true &&
                    c.CycleStartDate.Year == startYear &&
                    c.CycleEndDate.Year == endYear &&
                    (!excludeCycleId.HasValue || c.CycleId != excludeCycleId),
                    ct);
        }


    }
}
