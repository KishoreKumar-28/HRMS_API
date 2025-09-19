using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeReferenceRepository;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.UserManagement.EmployeeReferenceRepository
{
    public sealed class EmployeeReferenceRepository : IEmployeeReferenceRepository
    {
        private readonly HRMSDbContext _db;
        public EmployeeReferenceRepository(HRMSDbContext db) => _db = db;

        public async Task<EmployeeReference?> GetByIdAsync(int referenceId, CancellationToken ct = default)
            => await _db.EmployeeReferences.FirstOrDefaultAsync(r => r.ReferenceId == referenceId && r.IsActive, ct);

        public async Task<(IEnumerable<EmployeeReference> Items, int TotalCount)> GetByUserAsync(
        int userId,
        int? referenceId = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken ct = default)
        {
            var query = _db.EmployeeReferences.Include(r => r.CreatedByNavigation).Include(r => r.EditedByNavigation).Include(r => r.Status)
                .Where(r => r.UserId == userId && r.IsActive == true);

            if (referenceId.HasValue && referenceId > 0)
                query = query.Where(r => r.ReferenceId == referenceId.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<IEnumerable<EmployeeReference>> GetByStatusAsync(int statusId, int? referenceId = null, int? userId = null, CancellationToken ct = default)
        {
            var query = _db.EmployeeReferences.Where(r => r.StatusId == statusId && r.IsActive);
            if (referenceId.HasValue && referenceId > 0)
                query = query.Where(r => r.ReferenceId == referenceId.Value);
            if (userId.HasValue && userId > 0)
                query = query.Where(r => r.UserId == userId.Value);

            return await query.ToListAsync(ct);
        }

        public async Task AddAsync(EmployeeReference entity, CancellationToken ct = default)
        {
            _db.EmployeeReferences.Add(entity);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(EmployeeReference entity, CancellationToken ct = default)
        {
            _db.EmployeeReferences.Update(entity);
            await _db.SaveChangesAsync(ct);
        }
        public async Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusAction == action && s.IsActive, ct);
        }
    }
}
