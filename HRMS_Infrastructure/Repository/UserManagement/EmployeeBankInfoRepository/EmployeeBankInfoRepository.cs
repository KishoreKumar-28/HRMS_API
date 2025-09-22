using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.UserManagement.EmployeeBankInfoRepository
{
    public sealed class EmployeeBankInfoRepository : IEmployeeBankInfoRepository
    {
        private readonly HRMSDbContext _db;
        public EmployeeBankInfoRepository(HRMSDbContext db) => _db = db;

        public async Task<EmployeeBankInfo?> GetByIdAsync(int bankInfoId, CancellationToken ct = default)
            => await _db.EmployeeBankInfos.FirstOrDefaultAsync(b => b.BankInfoId == bankInfoId && b.IsActive == true, ct);

        public async Task<(IEnumerable<EmployeeBankInfo> Items, int TotalCount)>GetByUserAsync(int userId, int? bankInfoId, int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
        {
            var query = _db.EmployeeBankInfos.Include(b => b.CreatedByNavigation).Include(b => b.EditedByNavigation).Include(b => b.Status)
                .Where(b => b.UserId == userId && b.IsActive == true);

            if (bankInfoId.HasValue && bankInfoId.Value > 0)
                query = query.Where(b => b.BankInfoId == bankInfoId.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(b => b.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<IEnumerable<EmployeeBankInfo>> GetByStatusAsync(int statusId, int? bankInfoId = null, int? userId = null, CancellationToken ct = default)
        {
            var query = _db.EmployeeBankInfos.Where(b => b.StatusId == statusId && b.IsActive == true);
            if (bankInfoId.HasValue && bankInfoId > 0)
                query = query.Where(b => b.BankInfoId == bankInfoId.Value);
            if (userId.HasValue && userId > 0)
                query = query.Where(b => b.UserId == userId.Value);

            return await query.ToListAsync(ct);
        }

        public async Task AddAsync(EmployeeBankInfo entity, CancellationToken ct = default)
        {
            _db.EmployeeBankInfos.Add(entity);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(EmployeeBankInfo entity, CancellationToken ct = default)
        {
            _db.EmployeeBankInfos.Update(entity);
            await _db.SaveChangesAsync(ct);
        }

        // 🔹 Status lookup
        public async Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusAction == action && s.IsActive, ct);
        }
    }
}
