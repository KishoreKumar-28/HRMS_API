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
    public sealed class AttendancePolicyRepository : IAttendancePolicyRepository
    {
        private readonly HRMSDbContext _db;
        public AttendancePolicyRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<AttendancePolicy>> ListAsync(Guid companyId, short branchId, bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.AttendancePolicies.AsNoTracking()
                        .Where(x => x.CompanyId == companyId && x.BranchId == branchId);

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.PolicyName.Contains(q));

            return await qry.OrderBy(x => x.PolicyName).ToListAsync(ct);
        }

        public Task<AttendancePolicy?> GetAsync(int id, CancellationToken ct = default) =>
            _db.AttendancePolicies.AsNoTracking().FirstOrDefaultAsync(x => x.PolicyId == id, ct);

        public async Task<AttendancePolicy> CreateAsync(AttendancePolicy entity, CancellationToken ct = default)
        {
            _db.AttendancePolicies.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<AttendancePolicy> UpdateAsync(AttendancePolicy entity, CancellationToken ct = default)
        {
            _db.AttendancePolicies.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(AttendancePolicy entity, CancellationToken ct = default)
        {
            _db.AttendancePolicies.Update(entity); // soft delete flag is set in service
            await _db.SaveChangesAsync(ct);
        }
    }
}
