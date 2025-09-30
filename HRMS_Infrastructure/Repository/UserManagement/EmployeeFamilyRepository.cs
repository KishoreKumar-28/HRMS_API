using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class EmployeeFamilyRepo : IEmployeeFamilyData
    {
        private readonly HRMSDbContext _context;

        public EmployeeFamilyRepo(HRMSDbContext hRMSDbContext)
        {
            _context = hRMSDbContext;
        }
        public async Task<(IEnumerable<EmployeeFamily> EmployeeFamilies, int TotalCount)> GetEmployeeFamiliesAsync(
        int userId,
        int? targetUserId = null,
        int? employeeFamilyId = null,
        bool? isActive = null,
        string? searchText = null,
        int pageNo = 1,
        int pageSize = 10,
        CancellationToken ct = default
    )
        {
            var query = _context.EmployeeFamilies
                .AsNoTracking()
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c => c.IsActive == true); // default filter

            // if HR passes a targetUserId → filter by it
            if (targetUserId.HasValue && targetUserId.Value > 0)
            {
                query = query.Where(c => c.UserId == targetUserId.Value);
            }
            else
            {
                // otherwise always restrict to the caller's own userId
                query = query.Where(c => c.UserId == userId);
            }

            if (employeeFamilyId.HasValue && employeeFamilyId.Value > 0)
                query = query.Where(c => c.FamilyId == employeeFamilyId.Value);

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

           

            var totalCount = await query.CountAsync(ct);

            var courses = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
            return (courses, totalCount);
        }


        public async Task<EmployeeFamily> AddAsync(EmployeeFamily entity, CancellationToken ct = default)
        {
            _context.EmployeeFamilies.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateAsync(EmployeeFamily entity, CancellationToken ct = default)
        {
            _context.EmployeeFamilies.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(EmployeeFamily entity, CancellationToken ct = default)
        {
            // In soft delete scenario, entity.IsActive will already be set to false in service
            _context.EmployeeFamilies.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<EmployeeFamily?> GetByIdAsync(int familyId, CancellationToken ct = default)
        {
            return await _context.EmployeeFamilies.FirstOrDefaultAsync(f => f.FamilyId == familyId, ct);
        }
       
        public async Task UpdateEmployeeFamilyStatus(int familyId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var family = await _context.EmployeeFamilies.FirstOrDefaultAsync(f => f.FamilyId == familyId, cancellationToken);

            if (family == null)
                throw new KeyNotFoundException("Employee family record not found.");

            family.StatusId = statusId;
            family.EditedBy = userId;
            family.EditedAt = DateTime.UtcNow;

            _context.EmployeeFamilies.Update(family);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);
        }
        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }
    }
}
