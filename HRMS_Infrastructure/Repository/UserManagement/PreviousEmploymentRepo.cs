using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class PreviousEmploymentRepo : IPreviousEmployment
    {
        private readonly HRMSDbContext _context;

        public PreviousEmploymentRepo(HRMSDbContext hRMSDbContext)
        {
            _context = hRMSDbContext;
        }

        public async Task<(IEnumerable<PreviousEmployment> PreviousEmployments, int TotalCount)> GetAsync(
      int? userId = null,
      int? roleId = null,
      int? designationId = null,
      bool? isActive = null,
      int pageNo = 1,
      int pageSize = 10,
      Guid? companyId = null,
      short? branchId = null,
      CancellationToken ct = default)
        {
            var query = _context.PreviousEmployments
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .Include(p => p.Role)
                .Include(p => p.Designation)
                .Include(p => p.Status)
                .Include(p => p.User) // for company & branch filtering
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(p => p.UserId == userId.Value);

            if (roleId.HasValue)
                query = query.Where(p => p.RoleId == roleId.Value);

            if (designationId.HasValue)
                query = query.Where(p => p.DesignationId == designationId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            if (companyId.HasValue)
                query = query.Where(p => p.User.CompanyId == companyId.Value);

            if (branchId.HasValue)
                query = query.Where(p => p.User.BranchId == branchId.Value);

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
        }

        public async Task<PreviousEmployment?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.PreviousEmployments.FindAsync(new object[] { id }, ct);
        }

        public async Task AddAsync(PreviousEmployment entity, CancellationToken ct)
        {
            _context.PreviousEmployments.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(PreviousEmployment entity, CancellationToken ct)
        {
            _context.PreviousEmployments.Update(entity);
            await _context.SaveChangesAsync(ct);
        }
        public async Task DeleteAsync(EmployeeFamily entity, CancellationToken ct = default)
        {
            entity.IsActive = false; // 🔹 Soft delete
            _context.EmployeeFamilies.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdatePreviousEmploymentStatus(
    int employmentId,
    int statusId,
    int userId,
    CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var employment = await _context.PreviousEmployments
                .FirstOrDefaultAsync(e => e.Id == employmentId, cancellationToken);

            if (employment == null)
                throw new KeyNotFoundException("Previous employment record not found.");

            employment.StatusId = statusId;
            employment.EditedBy = userId;
            employment.EditedAt = DateTime.UtcNow;

            _context.PreviousEmployments.Update(employment);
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
        public async Task<List<PreviousEmployment>> GetByUserIdAsync(int userId, CancellationToken ct)
        {
            return await _context.PreviousEmployments
                .Include(p => p.Role)
                .Include(p => p.Designation)
                .Where(p => p.UserId == userId && p.IsActive == true)
                .OrderBy(p => p.FromDate)
                .ToListAsync(ct);
        }
    }
}
