using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

namespace HRMS_Infrastructure.Repository.UserManagement.EmployeeBankInfoRepository
{
    public sealed class EmployeeBankInfoRepository : IEmployeeBankInfoRepository
    {
        private readonly HRMSDbContext _db;
        public EmployeeBankInfoRepository(HRMSDbContext db) => _db = db;

        public async Task<EmployeeBankInfo?> GetByIdAsync(int bankInfoId, CancellationToken ct = default)
            => await _db.EmployeeBankInfos.FirstOrDefaultAsync(b => b.BankInfoId == bankInfoId && b.IsActive == true, ct);
            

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

        
        public async Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusAction == action && s.IsActive, ct);
        }

        public async Task<Status?> GetStatusByIdAsync(int statusId, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive, ct);
        }


        // for hr as well as own use
        public async Task<(IEnumerable<EmployeeBankInfo> Items, int TotalCount)> GetEmployeeBankByUserAsync(
            int userId,
            int? bankInfoId = null,
            int? targetUserId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            Guid? companyId = null,
            short? branchId = null,
            CancellationToken ct = default)
        {
            var query = _db.EmployeeBankInfos
                .AsNoTracking()
                .Include(b => b.CreatedByNavigation)
                .Include(b => b.EditedByNavigation)
                .Include(b => b.Status)
                .Where(b => b.IsActive == true);

            if (targetUserId.HasValue && targetUserId > 0)
                query = query.Where(b => b.UserId == targetUserId.Value);
            else
                query = query.Where(b => b.UserId == userId);

            if (bankInfoId.HasValue && bankInfoId.Value > 0)
                query = query.Where(b => b.BankInfoId == bankInfoId.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lowered = searchText.ToLower();
                query = query.Where(b =>
                    (b.BankAccountName ?? "").ToLower().Contains(lowered) ||
                    (b.BankAccountNo ?? "").ToLower().Contains(lowered) ||
                    (b.BranchName ?? "").ToLower().Contains(lowered) ||
                    (b.Ifsccode ?? "").ToLower().Contains(lowered) ||
                    (b.AccountName ?? "").ToLower().Contains(lowered));
            }

            var totalCount = await query.CountAsync(ct);

            var itemsQuery = query
                .OrderByDescending(b => b.EditedAt ?? b.CreatedAt)
                .ThenByDescending(b => b.CreatedAt);

            List<EmployeeBankInfo> items;
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                items = await itemsQuery                    
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {
                items = await itemsQuery.ToListAsync();
            }

            return (items, totalCount);
        }


        public async Task<bool> EmployeeBankInfoExistsAsync(
            int userId,
            string bankAccountName,
            string bankAccountNo,
            string ifsccode,
            CancellationToken ct)
        {
            return await _db.EmployeeBankInfos
                .AnyAsync(x =>
                    x.UserId == userId &&
                    x.IsActive == true &&
                    x.BankAccountName.ToLower() == bankAccountName.ToLower() &&
                    x.BankAccountNo == bankAccountNo &&
                    x.Ifsccode.ToLower() == ifsccode.ToLower(),
                    ct);
        }

    }
}
