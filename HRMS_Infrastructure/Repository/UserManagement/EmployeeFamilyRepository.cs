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
        public async Task<(IEnumerable<EmployeeFamily> EmployeeFamilies, int TotalCount)> GetAsync(
     int? userId = null,
     bool? isActive = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            var query = _context.EmployeeFamilies
                .Include(f => f.CreatedByNavigation)
                .Include(f => f.EditedByNavigation)
                .Include(f => f.Status) // 👈 include Status entity
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(f => f.UserId == userId.Value);

            if (isActive.HasValue)
                query = query.Where(f => f.IsActive == isActive.Value);

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(f => f.CreatedAt) // optional ordering
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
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
    }
}
