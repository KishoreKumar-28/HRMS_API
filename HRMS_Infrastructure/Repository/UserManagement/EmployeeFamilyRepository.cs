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
