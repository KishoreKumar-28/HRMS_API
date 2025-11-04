using HRMS_Domain.Constants;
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
            await _db.AttendanceRegularizations.Where(r => ids.Contains(r.RegularizationId)).Include(r => r.User).ToListAsync(ct);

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
            var presentId = await GetStatusIdAsync(AttendanceConstants.Present, ct);

            att.AttendanceStatusId = presentId;
            att.EditedBy = updatedBy;
            att.EditedAt = DateTime.UtcNow;

            _db.DailyAttendances.Update(att);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<IReadOnlyList<PendingRegularizationDto>> GetPendingAttendancesForUserAsync(
            int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var yesterday = today.AddDays(-1);

            var joiningDate = await _db.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.JoiningDate)
                .FirstOrDefaultAsync(ct);

            if (joiningDate == default)
                return new List<PendingRegularizationDto>();

            DateOnly fromClamped = (DateOnly)(from < joiningDate ? joiningDate : from);
            DateOnly toClamped = to > yesterday ? yesterday : to;

            if (fromClamped > toClamped)
                return new List<PendingRegularizationDto>();

            var policy = await _db.EmployeeAttendancePolicies
                .Include(p => p.Policy)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.IsActive, ct);

            if (policy == null)
                return new List<PendingRegularizationDto>();

            var approvedLeaves = await _db.LeaveTransactions
                .Where(l =>
                    l.EmpId == userId &&
                    l.LeaveStatus == LeaveStatusConstants.Approved &&
                    l.IsActive &&
                    l.FromDate <= toClamped &&
                    l.ToDate >= fromClamped)
                .Select(l => new
                {
                    l.FromDate,
                    l.ToDate,
                    l.FromLeaveDayPart,
                    l.ToLeaveDayPart
                })
                .ToListAsync(ct);

            var qryAbsent = _db.DailyAttendances
                .Include(att => att.AttendanceStatus)
                .Where(att =>
                    att.UserId == userId &&
                    att.AttendanceDate >= fromClamped &&
                    att.AttendanceDate <= toClamped &&
                    att.IsActive &&
                    att.AttendanceStatus.StatusCode == AttendanceConstants.Absent &&
                    !_db.AttendanceRegularizations.Any(r =>
                        r.AttendanceId == att.AttendanceId &&
                        r.UserId == userId &&
                        r.IsActive))
                .Select(att => new PendingRegularizationDto(
                    att.AttendanceId,
                    att.AttendanceDate,
                    att.WorkingHours,
                    policy.Policy.MinWorkingHours,
                    att.AttendanceStatus.StatusCode
                ));

            var result = await qryAbsent.ToListAsync(ct);

            result = result
                .Where(r => !approvedLeaves.Any(l => r.AttendanceDate >= l.FromDate && r.AttendanceDate <= l.ToDate))
                .ToList();

            var dayCount = toClamped.DayNumber - fromClamped.DayNumber + 1;
            if (dayCount < 0) return result;

            var allDates = Enumerable.Range(0, dayCount)
                                     .Select(offset => fromClamped.AddDays(offset));

            var existingDates = await _db.DailyAttendances
                .Where(a => a.UserId == userId &&
                            a.AttendanceDate >= fromClamped &&
                            a.AttendanceDate <= toClamped)
                .Select(a => a.AttendanceDate)
                .ToListAsync(ct);

            var missingDates = allDates.Except(existingDates)
                .Where(d => !approvedLeaves.Any(l => d >= l.FromDate && d <= l.ToDate));

            var missingDtos = missingDates.Select(d => new PendingRegularizationDto(
                0,
                d,
                null,
                policy.Policy.MinWorkingHours,
                AttendanceConstants.Absent
            ));

            result.AddRange(missingDtos);

            return result
                .Where(r => r.AttendanceDate <= yesterday)
                .OrderBy(r => r.AttendanceDate)
                .ToList();
        }

        public async Task<DailyAttendance> InsertDailyAsync(DailyAttendance entity, CancellationToken ct)
        {
            _db.DailyAttendances.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<AttendanceRegularization?> GetWithUserAsync(long id, CancellationToken ct)
        {
            return await _db.AttendanceRegularizations
                .Include(r => r.User).ThenInclude(u => u.Department)
                .Include(r => r.User).ThenInclude(u => u.Designation)
                .Include(r => r.Status)
                .Include(r => r.RegularizationType)
                .FirstOrDefaultAsync(r => r.RegularizationId == id, ct);
        }
        public Task<DailyAttendance?> GetDailyAsync(int userId, DateOnly date, CancellationToken ct)
        {
            return _db.DailyAttendances
                .FirstOrDefaultAsync(d => d.UserId == userId && d.AttendanceDate == date, ct);
        }
        public async Task<bool> ExistsAsync(int userId, DateOnly attendanceDate, CancellationToken ct)
        {
            return await _db.AttendanceRegularizations
                .AsNoTracking()
                .AnyAsync(r =>
                    r.UserId == userId &&
                    r.AttendanceDate == attendanceDate &&
                    r.IsActive, ct);
        }
        public async Task<AttendanceRegularization?> GetWithUserAndAttendanceAsync(long regularizationId, CancellationToken ct)
        {
            return await _db.AttendanceRegularizations
                .Include(r => r.User).ThenInclude(u => u.Department)
                .Include(r => r.User).ThenInclude(u => u.Designation)
                .Include(r => r.Attendance).ThenInclude(a => a.AttendanceStatus)
                .Include(r => r.Status)
                .Include(r => r.RegularizationType)
                .FirstOrDefaultAsync(r => r.RegularizationId == regularizationId && r.IsActive, ct);
        }

        public async Task<string> GetUserNameByIdAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }
        public async Task<EmployeeAttendancePolicy?> GetPolicyByUserIdAsync(int userId, CancellationToken ct)
        {
            return await _db.EmployeeAttendancePolicies
                .Include(p => p.Policy)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.IsActive, ct);
        }

        public Task<string> GetStatusCodeByIdAsync(int statusId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<List<PendingRegularizationRowDto>> GetUsersPendingRegularizationForDateAsync(DateOnly date, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        //    public async Task<string> GetStatusCodeByIdAsync(int statusId, CancellationToken ct)
        //    {
        //        return await _db.AttendanceStatusMasters
        //            .Where(s => s.StatusId == statusId)
        //            .Select(s => s.StatusCode)
        //            .FirstOrDefaultAsync(ct) ?? AttendanceConstants.Absent;
        //    }
        //    public async Task<List<PendingRegularizationRowDto>> GetUsersPendingRegularizationForDateAsync(
        //DateOnly date, CancellationToken ct)
        //    {
        //        // (1) Active users who joined on/before the date
        //        var usersQry = _db.Users
        //            .AsNoTracking()
        //            .Where(u => u.IsActive == true && u.JoiningDate != null && u.JoiningDate <= date);

        //        // (2) Holidays (company/branch)
        //        var holidaysQry = _db.Holidays
        //            .AsNoTracking()
        //            .Where(h => h.IsActive == true && h.Date == date);

        //        // (3) Approved leaves covering the date
        //        var leavesQry = _db.LeaveTransactions
        //            .AsNoTracking()
        //            .Where(l => l.IsActive &&
        //                        l.LeaveStatus == LeaveStatusConstants.Approved &&
        //                        l.FromDate <= date && l.ToDate >= date);

        //        // (4) Assigned shift for the date (to detect week-off vs working day)
        //        var shiftQry = _db.AssignShifts
        //            .AsNoTracking()
        //            .Include(s => s.Shift)
        //            .Where(s => s.IsActive && s.ShiftDate == date);

        //        // (5) Attendance record for the date
        //        var attQry = _db.DailyAttendances
        //            .AsNoTracking()
        //            .Include(a => a.AttendanceStatus)
        //            .Where(a => a.IsActive && a.AttendanceDate == date);

        //        // (6) Already regularized for this date
        //        var regQry = _db.AttendanceRegularizations
        //            .AsNoTracking()
        //            .Where(r => r.IsActive && r.AttendanceDate == date);

        //        // Build the set of users for whom yesterday is a working day
        //        var query = from u in usersQry
        //                     join att in attQry on u.UserId equals att.UserId into attJ
        //                     from att in attJ.DefaultIfEmpty()

        //                     join sh in shiftQry on u.UserId equals sh.UserId into shJ
        //                     from sh in shJ.DefaultIfEmpty()

        //                     join h in holidaysQry
        //                         on new { CompanyId = u.CompanyId, BranchId = u.BranchId, Date = date }
        //                         equals new { h.CompanyId, h.BranchId, Date = h.Date } into hJ
        //                     from h in hJ.DefaultIfEmpty()

        //                     join lv in leavesQry
        //                         on u.UserId equals lv.EmpId into lvJ
        //                     from lv in lvJ.DefaultIfEmpty()

        //                     join reg in regQry
        //                         on u.UserId equals reg.UserId into regJ
        //                     from reg in regJ.DefaultIfEmpty()

        //                     select new
        //                     {
        //                         User = u,
        //                         Att = att,
        //                         Shift = sh,
        //                         Holiday = h,
        //                         Leave = lv,
        //                         AlreadyReg = reg
        //                     };


        //        var raw = await query.ToListAsync(ct);

        //        // Filter to *working day* only:
        //        // - Not holiday
        //        // - Not approved leave
        //        // - Not a week-off shift (ShiftCode != "WO" or null treated as working if your policy says so)
        //        // - Not already regularized
        //        // - Consider “missing day” (no attendance row) or absent / missing in/out
        //        var result = new List<PendingRegularizationRowDto>();

        //        foreach (var r in raw)
        //        {
        //            bool isHoliday = r.Holiday != null;
        //            bool onLeave = r.Leave != null;
        //            bool isWeekOff = r.Shift?.Shift?.ShiftCode == AttendanceConstants.WeekOffCode;
        //            bool alreadyRegularized = r.AlreadyReg != null;

        //            if (isHoliday || onLeave || isWeekOff || alreadyRegularized)
        //                continue;

        //            bool needsReg;
        //            string? reason = null;

        //            if (r.Att == null)
        //            {
        //                needsReg = true;
        //                reason = "No attendance captured";
        //            }
        //            else
        //            {
        //                var code = r.Att.AttendanceStatus?.StatusCode ?? "";
        //                var noIn = !r.Att.CheckInTime.HasValue;
        //                var noOut = !r.Att.CheckOutTime.HasValue;

        //                needsReg = code == AttendanceConstants.Absent || noIn || noOut;
        //                if (needsReg)
        //                {
        //                    if (noIn && noOut) reason = "Check in and Check out is missing";
        //                    else if (noIn) reason = "Check in is missing";
        //                    else if (noOut) reason = "Check out is missing";
        //                    else reason = "Marked Absent";
        //                }
        //            }

        //            if (!needsReg) continue;

        //            result.Add(new PendingRegularizationRowDto
        //            {
        //                UserId = r.User.UserId,
        //                CompanyId = r.User.CompanyId,
        //                BranchId = r.User.BranchId,
        //                UserName = r.User.UserName,
        //                Email = r.User.Email,
        //                AttendanceDate = date,
        //                CheckIn = r.Att?.CheckInTime.HasValue == true ? r.Att.CheckInTime.Value.ToString("HH:mm") : "",
        //                CheckOut = r.Att?.CheckOutTime.HasValue == true ? r.Att.CheckOutTime.Value.ToString("HH:mm") : "",
        //                Reason = reason
        //            });
        //        }

        //        return result
        //            .OrderBy(x => x.UserId)
        //            .ToList();
        //    }
    }
}
