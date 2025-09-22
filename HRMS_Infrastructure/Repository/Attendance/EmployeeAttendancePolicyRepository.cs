using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class EmployeeAttendancePolicyRepository : IEmployeeAttendancePolicyRepository
    {
        private readonly HRMSDbContext _db;

        public EmployeeAttendancePolicyRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<EmployeeAttendancePolicy>> ListAsync(
            int userId, bool? isActive, CancellationToken ct = default)
        {
            var query = _db.EmployeeAttendancePolicies.AsNoTracking()
                .Where(x => x.UserId == userId);

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            return await query
                .OrderByDescending(x => x.EffectiveFrom)
                .ToListAsync(ct);
        }

        public async Task<EmployeeAttendancePolicy?> GetAsync(
            int id, CancellationToken ct = default)
        {
            return await _db.EmployeeAttendancePolicies
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MappingId == id, ct);
        }

        public async Task<EmployeeAttendancePolicy> CreateAsync(
            EmployeeAttendancePolicy entity, CancellationToken ct = default)
        {
            _db.EmployeeAttendancePolicies.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<EmployeeAttendancePolicy> UpdateAsync(
            EmployeeAttendancePolicy entity, CancellationToken ct = default)
        {
            _db.EmployeeAttendancePolicies.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(
            EmployeeAttendancePolicy entity, CancellationToken ct = default)
        {
            _db.EmployeeAttendancePolicies.Update(entity); // soft-delete
            await _db.SaveChangesAsync(ct);
        }
    }
}
