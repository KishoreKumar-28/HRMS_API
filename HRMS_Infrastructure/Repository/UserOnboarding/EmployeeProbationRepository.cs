using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Probation;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.EntityFrameworkCore;

public class EmployeeProbationRepository : IEmployeeProbationRepository
{
    private readonly HRMSDbContext _context;

    public EmployeeProbationRepository(HRMSDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(EmployeeProbation entity, CancellationToken ct)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.EmployeeProbations.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<EmployeeProbation?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.EmployeeProbations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive == true, ct);
    }

    public async Task<EmployeeProbation?> GetByUserIdAsync(int userId, CancellationToken ct)
    {
        return await _context.EmployeeProbations
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.IsActive == true, ct);
    }

    public async Task UpdateAsync(EmployeeProbation entity, CancellationToken ct)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.EmployeeProbations.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<EmployeeProbation>> GetHrPendingAsync(
        int pendingStatusId,
        CancellationToken ct)
    {
        return await _context.EmployeeProbations
            .AsNoTracking()
            .Where(x =>
                x.IsActive == true &&
                x.HrStatusId == pendingStatusId &&
                x.ConfirmationStatusId == pendingStatusId)
            .OrderBy(x => x.ProbationEndDate)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<EmployeeProbation>> GetManagerPendingAsync(
        int managerId,
        int pendingStatusId,
        int approvedStatusId,
        CancellationToken ct)
    {
        return await _context.EmployeeProbations
            .AsNoTracking()
            .Join(_context.Users,
                  p => p.UserId,
                  u => u.UserId,
                  (p, u) => new { p, u })
            .Where(x =>
                x.p.IsActive == true&&
                x.p.HrStatusId == approvedStatusId &&
                x.p.ManagerStatusId == pendingStatusId &&
                x.u.ReportingTo == managerId)
            .Select(x => x.p)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<EmployeeProbation>> GetDueForAutoTriggerAsync(
     DateOnly today,
     int pendingStatusId,
     CancellationToken ct)
    {
        return await _context.EmployeeProbations
            .AsNoTracking()
            .Where(x =>
                x.IsActive == true &&
                x.IsAutoTriggered == false &&
                x.ProbationEndDate <= today &&
                x.HrStatusId == pendingStatusId)
            .ToListAsync(ct);
    }
    public async Task<ProbationDashboardCountDto> GetDashboardCountsAsync(
        int? managerId,
        int pendingId,
        int approvedId,
        int rejectedId,
        int onHoldId,
        int confirmedId,
        CancellationToken ct)
    {
        var query = _context.EmployeeProbations
            .AsNoTracking()
            .Where(x => x.IsActive == true);

        if (managerId.HasValue)
        {
            query = query.Join(_context.Users,
                    p => p.UserId,
                    u => u.UserId,
                    (p, u) => new { p, u })
                .Where(x => x.u.ReportingTo == managerId.Value)
                .Select(x => x.p);
        }

        return new ProbationDashboardCountDto
        {
            TotalCount = await query.CountAsync(ct),

            HrPendingCount = await query.CountAsync(
                x => x.HrStatusId == pendingId, ct),

            ManagerPendingCount = await query.CountAsync(
                x => x.HrStatusId == approvedId && x.ManagerStatusId == pendingId, ct),

            ConfirmedCount = await query.CountAsync(
                x => x.ConfirmationStatusId == confirmedId, ct),

            OnHoldCount = await query.CountAsync(
                x => x.ConfirmationStatusId == onHoldId, ct),

            RejectedCount = await query.CountAsync(
                x => x.ConfirmationStatusId == rejectedId, ct)
        };
    }


}
