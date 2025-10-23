using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repositories.Reimbursement
{
    public class RelocationAllowanceRepository : IRelocationAllowanceRepository
    {
        private readonly HRMSDbContext _context;

        public RelocationAllowanceRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<RelocationAllowance?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _context.RelocationAllowances
                    .FirstOrDefaultAsync(x => x.RelocationAllowancesId == id, cancellationToken);

        public async Task<(IEnumerable<RelocationAllowance> Items, int TotalCount)> GetAllAsync(
     Guid companyId,
     string? searchBillNo,
     int pageNumber,
     int pageSize,
     CancellationToken cancellationToken = default)
        {
            var query = _context.RelocationAllowances
                .Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(searchBillNo))
            {
                var search = searchBillNo.ToLower();
                query = query.Where(x => x.BillNo != null && x.BillNo.ToLower().Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.CreatedAt) // Assuming you have a CreatedAt field
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }


        public async Task<int> CreateAsync(RelocationAllowance entity, CancellationToken cancellationToken = default)
        {
            _context.RelocationAllowances.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.RelocationAllowancesId;
        }

        public async Task UpdateAsync(RelocationAllowance entity, CancellationToken cancellationToken = default)
        {
            _context.RelocationAllowances.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.RelocationAllowances.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == statusAction, cancellationToken);
            return status?.StatusId ?? 0;
        }

        public async Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses.FindAsync(new object[] { statusId }, cancellationToken);
            return status?.StatusAction ?? "Unknown";
        }

        public async Task<List<RelocationAllowance>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default)
            => await _context.RelocationAllowances
                    .Where(x => x.StatusId == statusId)
                    .ToListAsync(cancellationToken);

        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
            => await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        public async Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default)
            => await _context.Users.FirstOrDefaultAsync(u => u.Role.RoleName == roleName, cancellationToken);
        public IQueryable<RelocationAllowance> Query()
        {
            return _context.RelocationAllowances.AsQueryable();
        }
    }
}
