using HRMS_Domain.Constants;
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
             Guid? companyId = null,
             short? branchId = null,
             CancellationToken ct = default)
                {
            var query = _context.EmployeeFamilies
                .Include(f => f.Status)
                .Include(f => f.CreatedByNavigation)
                .Include(f => f.EditedByNavigation)
                .AsQueryable();

         
            if (companyId.HasValue)
                query = query.Where(f => f.User.CompanyId == companyId.Value);

            if (branchId.HasValue)
                query = query.Where(f => f.User.BranchId == branchId.Value);

          
            if (targetUserId.HasValue)
                query = query.Where(f => f.UserId == targetUserId.Value);

            if (employeeFamilyId.HasValue)
                query = query.Where(f => f.FamilyId == employeeFamilyId.Value);

            if (isActive.HasValue)
                query = query.Where(f => f.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(f =>
                    f.MemberName.Contains(searchText) ||
                    f.Relationship.Contains(searchText));

            var totalCount = await query.CountAsync(ct);

            var result = await query
                .OrderByDescending(f => f.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (result, totalCount);
        }



        public async Task<EmployeeFamily> AddAsync(EmployeeFamily entity, CancellationToken ct = default)
        {
            _context.EmployeeFamilies.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateAsync(EmployeeFamily entity, CancellationToken ct = default)
        {
            var pendingStatus = await _context.Statuses
               .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct)
               ?? throw new Exception("Pending status not found.");
            entity.StatusId = pendingStatus.StatusId;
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

        // In your repository/Db-backed data class
        public async Task UpdateEmployeeFamilyStatus(int familyId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if (familyId <= 0) throw new ArgumentException(nameof(familyId));
            if (statusId <= 0) throw new ArgumentException(nameof(statusId));
            if (userId <= 0) throw new ArgumentException(nameof(userId));

            var family = await _context.EmployeeFamilies
                .FirstOrDefaultAsync(f => f.FamilyId == familyId, cancellationToken);

            if (family == null)
                throw new KeyNotFoundException("Employee family record not found.");

            // Persist old values if you want audit in repository (optional)
            family.StatusId = statusId;
            family.EditedBy = userId;
            family.EditedAt = DateTime.UtcNow;

            _context.EmployeeFamilies.Update(family);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);
        }
        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }

        public async Task<int> GetEmployeePFShare(int userId, CancellationToken ct = default)
        {
            var employeeShare = await _context.EmployeeFamilies
                .Where(ef => ef.UserId == userId && ef.IsActive == true)
                .SumAsync(ef => (int?)ef.PfsharePercentage, ct) ?? 0;
            return employeeShare;
        }

        public async Task<int> GetEmployeePFShareExceptFamilyId(int userId, int familyId, CancellationToken ct = default)
        {
            var employeeShare = await _context.EmployeeFamilies
                .Where(ef => ef.UserId == userId && ef.IsActive == true && ef.FamilyId!= familyId)
                .SumAsync(ef => (int?)ef.PfsharePercentage, ct) ?? 0;
            return employeeShare;
        }
        public async Task<int> GetEmployeeGratuityShare(int userId, CancellationToken ct = default)
        {
            var employeeShare = await _context.EmployeeFamilies
                .Where(ef => ef.UserId == userId && ef.IsActive == true)
                .SumAsync(ef => (int?)ef.GratuitySharePercentage, ct) ?? 0;
            return employeeShare;
        }
        public async Task<int> GetEmployeeGratuityShareExceptFamilyId(int userId, int familyId, CancellationToken ct = default)
        {
            var employeeShare = await _context.EmployeeFamilies
                .Where(ef => ef.UserId == userId && ef.IsActive == true && ef.FamilyId != familyId)
                .SumAsync(ef => (int?)ef.GratuitySharePercentage, ct) ?? 0;
            return employeeShare;
        }
    }
}
