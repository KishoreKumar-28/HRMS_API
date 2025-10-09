using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repositories.Reimbursement
{
    public class LocalConveyanceRepository : ILocalConveyanceRepository
    {
        private readonly HRMSDbContext _context;

        public LocalConveyanceRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<LocalConveyance?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _context.LocalConveyances.FirstOrDefaultAsync(x => x.LocalConveyanceId == id, cancellationToken);

        public async Task<(IEnumerable<LocalConveyance> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            LocalConveyanceQueryParameters queryParams,
            CancellationToken cancellationToken = default)
        {
            if (queryParams.PageNumber <= 0) queryParams.PageNumber = 1;
            if (queryParams.PageSize <= 0) queryParams.PageSize = 10;

            var query = _context.LocalConveyances
                .Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(queryParams.SearchBillNo))
            {
                var search = queryParams.SearchBillNo.ToLower();
                query = query.Where(x => x.BillNo != null && x.BillNo.ToLower().Contains(search));
            }

            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<int> CreateAsync(LocalConveyance entity, CancellationToken cancellationToken = default)
        {
            _context.LocalConveyances.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.LocalConveyanceId;
        }

        public async Task UpdateAsync(LocalConveyance entity, CancellationToken cancellationToken = default)
        {
            _context.LocalConveyances.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.LocalConveyances.Remove(entity);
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

        public async Task<List<LocalConveyance>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default)
            => await _context.LocalConveyances.Where(x => x.StatusId == statusId).ToListAsync(cancellationToken);

        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
            => await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        public async Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default)
            => await _context.Users.FirstOrDefaultAsync(u => u.Role.RoleName == roleName, cancellationToken);
    }
}
