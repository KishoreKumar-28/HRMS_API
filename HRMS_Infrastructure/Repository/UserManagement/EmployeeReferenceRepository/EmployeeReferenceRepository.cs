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
        public async Task<Status?> GetStatusByIdAsync(int statusId, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive, ct);
        }

        public async Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusAction == action && s.IsActive, ct);
        }

        // for both Hr and own use
        public async Task<(IEnumerable<EmployeeReference> Items, int TotalCount)> GetByUserAsync(
            int userId,
            int? referenceId = null,
            int? targetUserId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            Guid? companyId = null,
            short? branchId = null,
            CancellationToken ct = default)
        {
            var query = _db.EmployeeReferences
                .AsNoTracking()
                .Include(r => r.CreatedByNavigation)
                .Include(r => r.EditedByNavigation)
                .Include(r => r.User)
                .Include(r => r.Status)
                .Where(r => r.IsActive == true);

            // HR can pass targetUserId, else restrict to caller
            if (targetUserId.HasValue && targetUserId.Value > 0)
                query = query.Where(r => r.UserId == targetUserId.Value);
            else
                query = query.Where(r => r.UserId == userId);

            if (referenceId.HasValue && referenceId > 0)
                query = query.Where(r => r.ReferenceId == referenceId.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lowered = searchText.ToLower();
                query = query.Where(r =>
                    (r.ReferrerName ?? "").ToLower().Contains(lowered) ||
                    (r.CompanyCollegeName ?? "").ToLower().Contains(lowered) ||
                    (r.Designation ?? "").ToLower().Contains(lowered) ||
                    (r.Address ?? "").ToLower().Contains(lowered) ||
                    (r.PhoneNo ?? "").ToLower().Contains(lowered));
            }

            var totalCount = await query.CountAsync(ct);

            var orderedQuery = query
                .OrderByDescending(r => r.EditedAt ?? r.CreatedAt)
                .ThenByDescending(r => r.CreatedAt);

            List<EmployeeReference> items;
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                items = await orderedQuery                    
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {
                items = await orderedQuery.ToListAsync();
            }

            return (items, totalCount);
        }

    }
}
