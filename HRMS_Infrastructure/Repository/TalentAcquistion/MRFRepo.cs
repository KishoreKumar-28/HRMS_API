using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.MRF
{
    public class MrfMasterRepository : IMRFRepo
    {
        private readonly HRMSDbContext _context;

        public MrfMasterRepository(HRMSDbContext context)
        {
            _context = context;
        }
        public async Task<User?> GetCeoUserAsync(CancellationToken ct = default)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Where(u => u.IsActive == true && u.Role.RoleName == "CEO")
                .FirstOrDefaultAsync(ct);
        }

        public async Task<(IEnumerable<Mrfmaster>, int)> GetMrfMastersAsync(
    int? mrfId, bool? isActive, int pageNo, int pageSize, CancellationToken ct)
        {
            var query = _context.Mrfmasters
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .Include(m => m.RequestedByNavigation)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .AsQueryable();

          
            if (isActive.HasValue)
                query = query.Where(m => m.IsActive == isActive.Value);
            if (mrfId.HasValue && mrfId > 0)
                query = query.Where(m => m.Mrfid == mrfId);


            query = query.Where(m => m.MrfstatusHistories
                .Any(h => h.Status.StatusAction == "Pending"));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(m => m.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }


        public async Task<Mrfmaster?> GetByIdAsync(int mrfId, CancellationToken ct)
        {
            return await _context.Mrfmasters
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .FirstOrDefaultAsync(m => m.Mrfid == mrfId, ct);
        }
        public async Task SaveAsync(MrfstatusHistory entity, CancellationToken ct)
        {
            _context.MrfstatusHistories.Add(entity);
            await _context.SaveChangesAsync(ct);
        }
        public async Task SaveAsync(Mrfmaster entity, CancellationToken ct)
        {
            _context.Mrfmasters.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Mrfmaster entity, CancellationToken ct)
        {
            _context.Mrfmasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<IEnumerable<Mrfmaster>> GetApprovedMrfByHrvpAndCeoAsync(Guid companyId, CancellationToken ct = default)
        {
            var query = _context.Mrfmasters
                .Include(m => m.RequestedByNavigation)
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.ApprovedByNavigation)
                        .ThenInclude(u => u.Role)
                .Where(m =>
                    
                    m.CompanyId == companyId &&

                    m.MrfstatusHistories.Any(h =>
                        h.Status.StatusAction == "Approved" &&
                        h.ApprovedByNavigation.Role.RoleName == "CEO" &&
                        h.IsActive)
                )
                .Where(m =>
                   
                    !m.MrfstatusHistories.Any(h =>
                        h.ApprovedByNavigation.Role.RoleName == "HRVP" &&
                        h.IsActive &&
                        (h.Status.StatusAction == "Approved" || h.Status.StatusAction == "Rejected"))
                    ||
                    m.MrfstatusHistories.Any(h =>
                        h.ApprovedByNavigation.Role.RoleName == "HRVP" &&
                        h.IsActive &&
                        (h.Status.StatusAction == "Approved" || h.Status.StatusAction == "Rejected"))
                );

            return await query.ToListAsync(ct);
        }




        public async Task<IEnumerable<Mrfmaster>> GetApprovedMrfByCeoAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _context.Mrfmasters
                .Include(m => m.RequestedByNavigation)
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.ApprovedByNavigation)
                        .ThenInclude(u => u.Role)
                .Where(m => m.CompanyId == companyId) 
                .ToListAsync(ct);
        }


        public async Task<IEnumerable<Mrfmaster>> GetAllMrfsWithStatusHistoriesAsync(CancellationToken ct = default)
        {
            return await _context.Mrfmasters
                .Include(m => m.RequestedByNavigation)
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.ApprovedByNavigation)
                        .ThenInclude(u => u.Role)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .ToListAsync(ct);
        }

    }
}
