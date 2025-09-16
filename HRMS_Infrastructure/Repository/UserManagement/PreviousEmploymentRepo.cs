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

        public async Task<IEnumerable<PreviousEmployment>> GetAsync(int? userId, int? roleId, int? designationId, bool? isActive, CancellationToken ct)
        {
            return await _context.PreviousEmployments
                .Where(p =>
                    (!userId.HasValue || p.UserId == userId) &&
                    (!roleId.HasValue || p.RoleId == roleId) &&
                    (!designationId.HasValue || p.DesignationId == designationId) &&
                    (!isActive.HasValue || p.IsActive == isActive))
                .ToListAsync(ct);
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
    }
}
