using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repositories.Reimbursement
{
    public class ShiftAllowanceRepository : IShiftAllowanceRepository
    {
        private readonly HRMSDbContext _context;

        public ShiftAllowanceRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<ShiftAllowance?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.ShiftAllowances
                .FirstOrDefaultAsync(x => x.ShiftAllowancesId == id, cancellationToken);
        }

        public async Task<(IEnumerable<ShiftAllowance> Items, int TotalCount)> GetAllAsync(
     Guid companyId,
     string? searchTerm,
     int pageNumber,
     int pageSize,
     CancellationToken cancellationToken = default)
        {
            var query = _context.ShiftAllowances.Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string lowerSearch = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Description.ToLower().Contains(lowerSearch) ||
                    x.Period.ToLower().Contains(lowerSearch));
            }

            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.Date) 
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }


        public async Task<int> CreateAsync(ShiftAllowance entity, CancellationToken cancellationToken = default)
        {
            _context.ShiftAllowances.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.ShiftAllowancesId;
        }

        public async Task UpdateAsync(ShiftAllowance entity, CancellationToken cancellationToken = default)
        {
            _context.ShiftAllowances.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.ShiftAllowances.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses
                .FirstOrDefaultAsync(s => s.StatusAction == statusAction, cancellationToken);
            return status?.StatusId ?? 0;
        }

        public async Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses.FindAsync(new object[] { statusId }, cancellationToken);
            return status?.StatusAction ?? "Unknown";
        }

        public async Task<List<ShiftAllowance>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default)
        {
            return await _context.ShiftAllowances
                .Where(x => x.StatusId == statusId)
                .ToListAsync(cancellationToken);
        }

        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
        }

        public async Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Role.RoleName == roleName, cancellationToken);
        }
    }
}
