
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class EmployeeQualificationRepo : IEmployeeQualificationData
    {
        private readonly HRMSDbContext _context;

        public EmployeeQualificationRepo(HRMSDbContext hRMSDbContext)
        {
            _context = hRMSDbContext;
        }

        public async Task<(IEnumerable<EmployeeQualification> Qualifications, int TotalCount)> GetAsync(
      int? userId = null,
      bool? isActive = null,
      int pageNo = 1,
      int pageSize = 10,
      Guid? companyId = null,
      short? branchId = null,
      CancellationToken ct = default)
        {
            var query = _context.EmployeeQualifications
                .Include(q => q.CreatedByNavigation)
                .Include(q => q.EditedByNavigation)
                .Include(q => q.Status)
                .Include(q => q.User)
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(x => x.UserId == userId.Value);

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            if (companyId.HasValue)
                query = query.Where(x => x.User.CompanyId == companyId.Value);

            if (branchId.HasValue)
                query = query.Where(x => x.User.BranchId == branchId.Value);

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(q => q.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
        }




        public async Task<EmployeeQualification?> GetByIdAsync(int qualificationId, CancellationToken ct = default)
        {
            return await _context.EmployeeQualifications.FindAsync(new object[] { qualificationId }, ct);
        }

        public async Task AddAsync(EmployeeQualification entity, CancellationToken ct = default)
        {
            _context.EmployeeQualifications.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(EmployeeQualification entity, CancellationToken ct = default)
        {
            
            _context.EmployeeQualifications.Update(entity);
            await _context.SaveChangesAsync(ct);
        }
        public async Task DeleteAsync(EmployeeQualification entity, CancellationToken ct = default)
        {
            _context.EmployeeQualifications.Update(entity); // soft delete handled in service
            await _context.SaveChangesAsync(ct);
        }
        public async Task UpdateEmployeeQualificationStatus(
    int qualificationId,
    int statusId,
    int userId,
    CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var qualification = await _context.EmployeeQualifications
                .FirstOrDefaultAsync(q => q.QualificationId == qualificationId, cancellationToken);

            if (qualification == null)
                throw new KeyNotFoundException("Employee qualification record not found.");

            qualification.StatusId = statusId;
            qualification.EditedBy = userId;
            qualification.EditedAt = DateTime.UtcNow;

            _context.EmployeeQualifications.Update(qualification);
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
