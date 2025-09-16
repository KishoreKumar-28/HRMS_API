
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

        public async Task<IEnumerable<EmployeeQualification>> GetAsync(int? userId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = _context.EmployeeQualifications.AsQueryable();
            if (userId.HasValue) query = query.Where(x => x.UserId == userId);
            if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive);
            return await query.ToListAsync(ct);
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
    }
}
