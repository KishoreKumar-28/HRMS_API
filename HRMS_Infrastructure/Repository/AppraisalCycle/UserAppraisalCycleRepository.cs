using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AppraisalCycle;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.AppraisalCycle
{
    public class UserAppraisalCycleRepository : IUserAppraisalCycleRepository
    {
        private readonly HRMSDbContext _context;

        public UserAppraisalCycleRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetEligibleEmployeesAsync(
            Guid companyId,
            CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.Department)
                .Include(u => u.Designation)
                .Where(u =>
                    u.CompanyId == companyId &&
                    u.IsActive == true &&
                    !_context.UserAppraisalCycles.Any(uac =>
                        uac.UserId == u.UserId &&
                        uac.IsActive == true && 
                        uac.Cycle.CycleEndDate >= today
                    ))
                .OrderBy(u => u.UserName)
                .ToListAsync(ct);
        }

        public async Task<List<UserAppraisalCycle>> GetActiveMappingsForUsersAsync(
            List<int> userIds,
            CancellationToken ct)
        {
            return await _context.UserAppraisalCycles
                .Where(uac => userIds.Contains(uac.UserId) && uac.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task AddUserAppraisalCyclesBulkAsync(
            List<UserAppraisalCycle> mappings,
            CancellationToken ct)
        {
            await _context.UserAppraisalCycles.AddRangeAsync(mappings, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateUserAppraisalCyclesBulkAsync(
            List<UserAppraisalCycle> mappings,
            CancellationToken ct)
        {
            _context.UserAppraisalCycles.UpdateRange(mappings);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<(List<UserAppraisalCycle> Items, int TotalCount)> GetAssignedUsersAsync(
            int cycleId,
            Guid companyId,
            string? search,
            int pageNo,
            int pageSize,
            CancellationToken ct)
        {
            var query = _context.UserAppraisalCycles
                .Include(uac => uac.User)
                .ThenInclude(u => u.Department)
                .Include(uac => uac.User)
                .ThenInclude(u => u.Designation)
                .Where(uac =>
                    uac.CycleId == cycleId &&
                    uac.IsActive == true &&
                    uac.User.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string s = search.Trim().ToLower();
                query = query.Where(uac =>
                    uac.User.UserName.ToLower().Contains(s) ||
                    (uac.User.EmployeeCode != null && uac.User.EmployeeCode.ToLower().Contains(s)));
            }

            int totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(uac => uac.User.UserName)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }
    }
}
