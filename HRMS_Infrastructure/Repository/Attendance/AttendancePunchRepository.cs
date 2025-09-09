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
    public sealed class AttendancePunchRepository : IAttendancePunchRepository
    {
        private readonly HRMSDbContext _db;
        public AttendancePunchRepository(HRMSDbContext db) => _db = db;

        public async Task<int> GetPunchTypeIdByCodeAsync(string code, CancellationToken ct = default)
        {
            var id = await _db.PunchTypeMasters
                .Where(x => x.PunchTypeCode == code && x.IsActive == true)
                .Select(x => x.PunchTypeId)
                .FirstOrDefaultAsync(ct);

            if (id == 0) throw new InvalidOperationException($"PunchType '{code}' not found/active.");
            return id;
        }

        public async Task<int> GetPunchModeIdByCodeAsync(string code, CancellationToken ct = default)
        {
            var id = await _db.PunchModeMasters
                .Where(x => x.PunchModeCode == code && x.IsActive == true)
                .Select(x => x.PunchModeId)
                .FirstOrDefaultAsync(ct);

            if (id == 0) throw new InvalidOperationException($"PunchMode '{code}' not found/active.");
            return id;
        }

        public async Task<AttendancePunches> InsertPunchAsync(AttendancePunches entity, CancellationToken ct = default)
        {
            _db.AttendancePunches.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<List<AttendancePunches>> ListDayPunchesAsync(
            int userId, DateOnly attendanceDate, CancellationToken ct = default)
        {
            return await _db.AttendancePunches
                .AsNoTracking()
                .Include(p => p.PunchType) 
                .Include(p => p.PunchMode)
                .Where(p => p.UserId == userId && p.PunchDate == attendanceDate)
                .OrderBy(p => p.PunchDateTime)
                .ToListAsync(ct);
        }

        public Task<DailyAttendance?> GetDailyAsync(
            int userId, DateOnly attendanceDate, CancellationToken ct = default)
        {
            return _db.DailyAttendance
                .FirstOrDefaultAsync(d => d.UserId == userId && d.AttendanceDate == attendanceDate, ct);
        }

        public async Task UpsertDailyAsync(DailyAttendance daily, CancellationToken ct = default)
        {
            var tracked = _db.Entry(daily).State;
            if (tracked == EntityState.Detached)
            {
                // If exists, attach; else add.
                var existing = await _db.DailyAttendance
                    .FirstOrDefaultAsync(d => d.UserId == daily.UserId && d.AttendanceDate == daily.AttendanceDate, ct);

                if (existing is null)
                {
                    _db.DailyAttendance.Add(daily);
                }
                else
                {
                    // update only the fields we calculated
                    existing.CheckInTime = daily.CheckInTime;
                    existing.CheckOutTime = daily.CheckOutTime;
                    existing.TotalHours = daily.TotalHours;
                    existing.WorkingHours = daily.WorkingHours;
                    existing.BreakHours = daily.BreakHours;
                    existing.AttendanceStatusId = daily.AttendanceStatusId;
                    existing.EditedAt = DateTime.UtcNow;
                    existing.EditedBy = daily.EditedBy;
                }
            }

            await _db.SaveChangesAsync(ct);
        }
    }
}
