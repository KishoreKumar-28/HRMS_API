using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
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
    public sealed class AttendanceRegularizationRepository : IAttendanceRegularizationRepository
    {
        private readonly HRMSDbContext _db;
        public AttendanceRegularizationRepository(HRMSDbContext db) => _db = db;

        public Task<IQueryable<AttendanceRegularization>> QueryAsync(CancellationToken ct) =>
            Task.FromResult(_db.AttendanceRegularizations
                .Include(r => r.User).ThenInclude(u => u.Department)
                .Include(r => r.User).ThenInclude(u => u.Designation)
                .Include(r => r.Attendance)
                .Include(r => r.Status)
                .Include(r => r.RegularizationType)
                .AsQueryable());

        public Task<AttendanceRegularization?> GetAsync(long id, CancellationToken ct) =>
            _db.AttendanceRegularizations.FirstOrDefaultAsync(r => r.RegularizationId == id, ct);

        public async Task<IReadOnlyList<AttendanceRegularization>> GetManyAsync(IReadOnlyList<long> ids, CancellationToken ct) =>
            await _db.AttendanceRegularizations.Where(r => ids.Contains(r.RegularizationId)).ToListAsync(ct);

        public async Task<AttendanceRegularization> CreateAsync(AttendanceRegularization entity, CancellationToken ct)
        {
            _db.AttendanceRegularizations.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<AttendanceRegularization> UpdateAsync(AttendanceRegularization entity, CancellationToken ct)
        {
            _db.AttendanceRegularizations.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateManyAsync(IEnumerable<AttendanceRegularization> entities, CancellationToken ct)
        {
            _db.AttendanceRegularizations.UpdateRange(entities);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<int> GetStatusIdAsync(string statusCode, CancellationToken ct)
        {
            return await _db.AttendanceStatusMasters
                .Where(s => s.StatusCode == statusCode.ToUpper())
                .Select(s => s.StatusId)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<int?> GetReviewerForUserAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.ReportingTo)
                .FirstOrDefaultAsync(ct);
        }

        public async Task MarkAttendanceAsPresentAsync(long attendanceId, int updatedBy, CancellationToken ct)
        {
            var att = await _db.DailyAttendances.FirstAsync(a => a.AttendanceId == attendanceId, ct);
            var presentId = await GetStatusIdAsync("PRESENT", ct);

            att.AttendanceStatusId = presentId;
            att.EditedBy = updatedBy;
            att.EditedAt = DateTime.UtcNow;

            _db.DailyAttendances.Update(att);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<IReadOnlyList<PendingRegularizationDto>> GetPendingAttendancesForUserAsync(
            int userId, CancellationToken ct)
        {
            var qry = from att in _db.DailyAttendances
                      join policy in _db.EmployeeAttendancePolicies on att.UserId equals policy.UserId
                      join status in _db.AttendanceStatusMasters on att.AttendanceStatusId equals status.StatusId
                      where att.UserId == userId
                            && att.IsActive
                            && policy.IsActive
                            && status.StatusCode == "ABSENT"
                            && !_db.AttendanceRegularizations
                                   .Any(r => r.AttendanceId == att.AttendanceId && r.UserId == userId && r.IsActive)
                      select new PendingRegularizationDto(
                          att.AttendanceId,
                          att.AttendanceDate,
                          att.WorkingHours,
                          policy.Policy.MinWorkingHours,
                          status.StatusCode
                      );

            return await qry.ToListAsync(ct);
        }
    }
}
