using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Helpers;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendancePunchRepository : IAttendancePunchRepository
    {
        private readonly HRMSDbContext _db;
        public AttendancePunchRepository(HRMSDbContext db) => _db = db;

        public async Task<int> GetPunchTypeIdByCodeAsync(string code, CancellationToken ct = default)
        {
            var id = await _db.PunchTypeMasters
                .Where(x => x.PunchTypeCode == code && x.IsActive)
                .Select(x => x.PunchTypeId)
                .FirstOrDefaultAsync(ct);

            if (id == 0) throw new InvalidOperationException($"PunchType '{code}' not found/active.");
            return id;
        }

        public async Task<int> GetPunchModeIdByCodeAsync(string code, CancellationToken ct = default)
        {
            var id = await _db.PunchModeMasters
                .Where(x => x.PunchModeCode == code && x.IsActive)
                .Select(x => x.PunchModeId)
                .FirstOrDefaultAsync(ct);

            if (id == 0) throw new InvalidOperationException($"PunchMode '{code}' not found/active.");
            return id;
        }

        public async Task<int> GetStatusIdByCodeAsync(string statusCode, CancellationToken ct = default)
        {
            var id = await _db.AttendanceStatusMasters
                .Where(s => s.StatusCode == statusCode && s.IsActive)
                .Select(s => s.StatusId)
                .FirstOrDefaultAsync(ct);

            if (id == 0) throw new InvalidOperationException($"Attendance status '{statusCode}' not found/active.");
            return id;
        }
        public async Task<int> GetStatusIdByShortCodeAsync(string statusCode, CancellationToken ct = default)
        {
            var id = await _db.AttendanceStatusMasters
                .Where(s => s.ShortCode == statusCode && s.IsActive)
                .Select(s => s.StatusId)
                .FirstOrDefaultAsync(ct);

            if (id == 0) throw new InvalidOperationException($"Attendance status '{statusCode}' not found/active.");
            return id;
        }

        public async Task<AttendanceStatusMaster> GetStatusAsync(
    int statusId,
    CancellationToken ct)
        {
            return await _db.AttendanceStatusMasters
                .AsNoTracking()
                .Where(s => s.StatusId == statusId && s.IsActive)
                .FirstAsync(ct);
        }

        public async Task<AttendancePunch> InsertPunchAsync(AttendancePunch entity, CancellationToken ct = default)
        {
            _db.AttendancePunches.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<List<AttendancePunch>> ListDayPunchesAsync(
            int userId,
            DateOnly attendanceDate,
            bool? crossMidnight = null,
            TimeOnly? shiftStart = null,
            TimeOnly? shiftEnd = null,
            CancellationToken ct = default)
        {
            if (crossMidnight is null)
            {
                return await _db.AttendancePunches
                    .AsNoTracking()
                    .Include(p => p.PunchType)
                    .Include(p => p.PunchMode)
                    .Where(p => p.UserId == userId && p.PunchDate == attendanceDate)
                    .OrderBy(p => p.PunchDateTime)
                    .ToListAsync(ct);
            }

            DateTime logicalStart;
            DateTime logicalEnd;

            if (crossMidnight.Value)
            {
                // Determine logical window based on current local time
                var nowLocal = DateTime.Now;
                var today = DateOnly.FromDateTime(nowLocal);

                if (nowLocal.TimeOfDay < new TimeSpan(12, 0, 0)) // before 12 PM
                {
                    logicalStart = today.AddDays(-1).ToDateTime(new TimeOnly(12, 0));
                    logicalEnd = today.ToDateTime(new TimeOnly(12, 0));
                }
                else
                {
                    logicalStart = today.ToDateTime(new TimeOnly(12, 0));
                    logicalEnd = today.AddDays(1).ToDateTime(new TimeOnly(12, 0));
                }
            }
            else
            {
                // For non-cross-midnight, use normal attendance date boundaries
                logicalStart = attendanceDate.ToDateTime(new TimeOnly(0, 0));
                logicalEnd = attendanceDate.ToDateTime(new TimeOnly(23, 59, 59));
            }

            // Convert to UTC for PostgreSQL timestamp with time zone
            logicalStart = ToUtc(logicalStart);
            logicalEnd = ToUtc(logicalEnd);

            AppLogger.Info($"[PunchRepo] Logical window | Start={logicalStart:yyyy-MM-dd HH:mm:ss} | End={logicalEnd:yyyy-MM-dd HH:mm:ss}");

            return await _db.AttendancePunches
                .AsNoTracking()
                .Include(p => p.PunchType)
                .Include(p => p.PunchMode)
                .Where(p => p.UserId == userId &&
                            p.PunchDateTime >= logicalStart &&
                            p.PunchDateTime <= logicalEnd)
                .OrderBy(p => p.PunchDateTime)
                .ToListAsync(ct);
        }
        public Task<DailyAttendance?> GetDailyAsync(int userId, DateOnly attendanceDate, CancellationToken ct = default)
        {
            return _db.DailyAttendances
                .FirstOrDefaultAsync(d => d.UserId == userId && d.AttendanceDate == attendanceDate, ct);
        }

        public async Task UpsertDailyAsync(DailyAttendance daily, CancellationToken ct = default)
        {
            var existing = await _db.DailyAttendances
                .FirstOrDefaultAsync(d => d.UserId == daily.UserId && d.AttendanceDate == daily.AttendanceDate, ct);

            if (existing is null)
            {
                _db.DailyAttendances.Add(daily);
            }
            else
            {
                existing.CheckInTime = daily.CheckInTime;
                existing.CheckOutTime = daily.CheckOutTime;
                existing.TotalHours = daily.TotalHours;
                existing.WorkingHours = daily.WorkingHours;
                existing.BreakHours = daily.BreakHours;
                existing.AttendanceStatusId = daily.AttendanceStatusId;
                existing.EditedBy = daily.EditedBy;
                existing.EditedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync(ct);
        }

        public async Task<AssignedShiftDto?> GetAssignedShiftAsync(int userId, DateOnly date, CancellationToken ct = default)
        {

            var raw = await _db.AssignShifts
                .AsNoTracking()
                .Where(a => a.UserId == userId && a.IsActive
                            && a.ShiftDate == date)
                .OrderByDescending(a => a.ShiftDate)
                .Select(a => new { a.ShiftId, a.Shift.StartTime, a.Shift.EndTime, a.Shift.CrossMidnight, a.Shift.ShiftCode 
                })
                .FirstOrDefaultAsync(ct);

            if (raw is null) return null;

            return new AssignedShiftDto(
                raw.ShiftId,
                ShiftDecimalToTimeSpan(raw.StartTime),
                ShiftDecimalToTimeSpan(raw.EndTime),
                raw.CrossMidnight,
                raw.ShiftCode
                );
        }

        private static TimeSpan ShiftDecimalToTimeSpan(decimal value)
        {
            if (value < 24m)
            {
                var hours = (int)Math.Floor(value);
                var minutes = (int)Math.Round((value - hours) * 60m, MidpointRounding.AwayFromZero);
                if (minutes == 60) { hours += 1; minutes = 0; }
                return new TimeSpan(hours, minutes, 0);
            }
            else
            {
                var iv = (int)Math.Round(value);
                var hours = iv / 100;
                var minutes = iv % 100;
                return new TimeSpan(hours, minutes, 0);
            }
        }

        public async Task<AttendanceLocation?> GetLocationAsync(int locationId, CancellationToken ct = default)
        {
            return await _db.AttendanceLocations
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.LocationId == locationId && x.IsActive, ct);
        }
        public async Task<bool> IsHolidayAsync(int userId, DateOnly date, CancellationToken ct)
        {
            var companyId = await _db.Users.Where(u => u.UserId == userId)
                .Select(u => u.CompanyId)
                .FirstOrDefaultAsync(ct);

            return await _db.Holidays
                .AnyAsync(h => h.CompanyId == companyId && h.Date == date && h.HolidayType == HolidayTypeConstants.RegionalHoliday && h.IsActive == true, ct);
        }

        public async Task<bool> IsWeeklyOffAsync(int userId, DateOnly date, CancellationToken ct)
        {
            var shift = await _db.AssignShifts
                .Include(a => a.Shift)
                .Where(a => a.UserId == userId && a.IsActive && a.Shift.ShiftCode == "WO" && a.ShiftDate == date)
                .Select(a => a.Shift)
                .FirstOrDefaultAsync(ct);

            if (shift == null) return false;
            else return true;


        }
        public async Task<decimal?> GetRequiredHoursFromPolicyAsync(int userId, CancellationToken ct)
        {
            var policy = await _db.EmployeeAttendancePolicies
                .Include(e => e.Policy)
                .Where(e => e.UserId == userId && e.IsActive && e.Policy.IsActive)
                .Select(e => e.Policy.MinWorkingHours)
                .FirstOrDefaultAsync(ct);

            return policy > 0 ? policy : null;
        }
        public async Task<Shift?> GetShiftForDateAsync(int userId, DateOnly date, CancellationToken ct)
        {
            var assign = await _db.AssignShifts
                .Include(a => a.Shift)
                .Where(a => a.UserId == userId && a.IsActive
                            && (a.ShiftDate == date))
                .OrderByDescending(a => a.ShiftDate)
                .FirstOrDefaultAsync(ct);

            return assign?.Shift;
        }
        public async Task<string?> GetHalfDayLeaveTypeAsync(int userId, DateOnly date, CancellationToken ct)
        {
            var leave = await _db.LeaveTransactions
                .AsNoTracking()
                .Where(l =>
                    l.EmpId == userId &&
                    l.IsActive &&
                    l.LeaveStatus == LeaveStatusConstants.Approved &&
                    date >= l.FromDate && date <= l.ToDate)
                .Select(l => new
                {
                    l.FromDate,
                    l.ToDate,
                    l.FromLeaveDayPart,
                    l.ToLeaveDayPart
                })
                .FirstOrDefaultAsync(ct);

            if (leave == null)
                return null;

            bool isSingleDay = leave.FromDate == leave.ToDate;

            if (isSingleDay)
            {
                return leave.FromLeaveDayPart switch
                {
                    LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                    LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                    _ => AttendanceConstants.Leave
                };
            }
            if (date == leave.FromDate)
            {
                return leave.FromLeaveDayPart switch
                {
                    LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                    LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                    _ => AttendanceConstants.Leave
                };
            }
            else if (date == leave.ToDate)
            {
                return leave.ToLeaveDayPart switch
                {
                    LeaveDayPartConstants.FirstHalf => AttendanceConstants.FirstHalf,
                    LeaveDayPartConstants.SecondHalf => AttendanceConstants.SecondHalf,
                    _ => AttendanceConstants.Leave
                };
            }

            return AttendanceConstants.Leave;
        }
        public async Task<PolicyConfigDto?> GetPolicyConfigForUserOnDateAsync(int userId, DateOnly date, CancellationToken ct)
        {
            // policy that is active for the employee on 'date' AND the policy definition that is valid on 'date'
            return await _db.EmployeeAttendancePolicies
                .AsNoTracking()
                .Include(e => e.Policy)
                .Where(e =>
                    e.UserId == userId &&
                    e.IsActive &&
                    e.Policy.IsActive &&
                    // employee–policy assignment range
                    e.EffectiveFrom <= date &&
                    (e.EffectiveTo == null || e.EffectiveTo >= date) &&
                    // policy definition’s own validity window
                    e.Policy.EffectiveFrom <= date &&
                    (e.Policy.EffectiveTo == null || e.Policy.EffectiveTo >= date)
                )
                // if, by any chance, multiple overlap, prefer the latest AssignedFrom
                .OrderByDescending(e => e.EffectiveFrom)
                .Select(e => new PolicyConfigDto(
                    e.Policy.MinWorkingHours,
                    e.Policy.MaxLateAllowedMinutes,
                    e.Policy.EarlyGoingAllowedMinutes,
                    e.Policy.GracePeriodMinutes,
                    e.Policy.EnforceLateCheckinStrictly,
                    e.Policy.EnforceEarlyCheckoutStrictly,
                    e.Policy.IsLocationRestricted,
                    e.Policy.IsAutoPresent,
                    e.Policy.HalfDayThresholdHours
                ))
                .FirstOrDefaultAsync(ct);
        }

        public async Task<decimal?> GetRequiredHoursFromPolicyOnDateAsync(int userId, DateOnly date, CancellationToken ct)
        {
            var min = await _db.EmployeeAttendancePolicies
                .AsNoTracking()
                .Include(e => e.Policy)
                .Where(e =>
                    e.UserId == userId &&
                    e.IsActive &&
                    e.Policy.IsActive &&
                    e.EffectiveFrom <= date &&
                    (e.EffectiveTo == null || e.EffectiveTo >= date) &&
                    e.Policy.EffectiveFrom <= date &&
                    (e.Policy.EffectiveTo == null || e.Policy.EffectiveTo >= date)
                )
                .OrderByDescending(e => e.EffectiveFrom)
                .Select(e => e.Policy.MinWorkingHours)
                .FirstOrDefaultAsync(ct);

            return min > 0 ? min : null;
        }
        private static DateTime ToUtc(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Utc) return dt;
            if (dt.Kind == DateTimeKind.Unspecified)
                return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
            return dt.ToUniversalTime();
        }
        public async Task<bool> HasApprovedWfhAsync(int userId, DateOnly date, CancellationToken ct = default)
        {
            return await _db.WfhTransactions
                .AsNoTracking()
                .AnyAsync(w => w.EmpId == userId
                    && w.IsActive
                    && w.Status == LeaveStatusConstants.Approved
                    && w.FromDate <= date
                    && w.ToDate >= date, ct);
        }
/*        public async Task<List<AttendancePunch>> ListAllPunchesForUserAsync(int userId, CancellationToken ct)
        {
            return await _db.AttendancePunches
                .Include(p => p.PunchType)
                .Include(p => p.PunchMode)
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.PunchDateTime)
                .ToListAsync(ct);
        }*/
        public async Task<List<AttendancePunch>> ListPunchesBetweenAsync(
        int userId,
        DateTime windowStartLocal,
        DateTime windowEndLocal,
        CancellationToken ct = default)
        {
            var startUtc = TimeConversionHelper.ToUtcFromLocal(windowStartLocal);
            var endUtc = TimeConversionHelper.ToUtcFromLocal(windowEndLocal);

            AppLogger.Info(
                $"[PunchRepo] Fetch punches | User={userId} | WindowUTC={startUtc} → {endUtc}");

            return await _db.AttendancePunches
                .AsNoTracking()
                .Include(p => p.PunchType)
                .Include(p => p.PunchMode)
                .Where(p =>
                    p.UserId == userId &&
                    p.PunchDateTime >= startUtc &&
                    p.PunchDateTime <= endUtc)
                .OrderBy(p => p.PunchDateTime)
                .ToListAsync(ct);
        }
        public async Task<List<int>> GetUsersByShiftTypeAsync(bool crossMidnight, DateOnly date, CancellationToken ct)
        {
            return await _db.AssignShifts
                .Where(s => s.ShiftDate == date && s.Shift.CrossMidnight == crossMidnight && s.IsActive)
                .Select(s => s.UserId)
                .Distinct()
                .ToListAsync(ct);
        }
        public async Task<(string? fh, string? sh)> GetLeaveShortCodesForDateAsync(
    int userId,
    DateOnly date,
    CancellationToken ct)
        {
            var leave = await _db.LeaveTransactions
                .Include(l => l.LeaveType)
                .AsNoTracking()
                .Where(l =>
                    l.EmpId == userId &&
                    l.IsActive &&
                    l.LeaveStatus == LeaveStatusConstants.Approved &&
                    l.FromDate <= date &&
                    l.ToDate >= date)
                .FirstOrDefaultAsync(ct);

            if (leave == null)
                return (null, null);

            string code = leave.LeaveType.ShortCode; // CL / SL / etc.

            bool singleDay = leave.FromDate == leave.ToDate;

            if (singleDay)
            {
                return leave.FromLeaveDayPart switch
                {
                    LeaveDayPartConstants.FullDay => (code, code),
                    LeaveDayPartConstants.FirstHalf => (code, null),
                    LeaveDayPartConstants.SecondHalf => (null, code),
                    _ => (null, null)
                };
            }

            if (date == leave.FromDate)
            {
                return leave.FromLeaveDayPart switch
                {
                    LeaveDayPartConstants.FirstHalf => (code, null),
                    LeaveDayPartConstants.FullDay => (code, code),
                    _ => (null, null)
                };
            }

            if (date == leave.ToDate)
            {
                return leave.ToLeaveDayPart switch
                {
                    LeaveDayPartConstants.SecondHalf => (null, code),
                    LeaveDayPartConstants.FullDay => (code, code),
                    _ => (null, null)
                };
            }

            // middle day → full day leave
            return (code, code);
        }
        public async Task<List<LeaveTransaction>> GetLeavesForUserOnDateAsync(
    int userId, DateOnly date, CancellationToken ct)
        {
            return await _db.LeaveTransactions
                .Include(l => l.LeaveType)
                .AsNoTracking()
                .Where(l =>
                    l.EmpId == userId &&
                    l.IsActive &&
                    l.FromDate <= date &&
                    l.ToDate >= date)
                .ToListAsync(ct);
        }
        public async Task<string> GetStatusShortCodeByIdAsync(int statusId, CancellationToken ct)
        {
            var code = await _db.AttendanceStatusMasters
                .Where(s => s.StatusId == statusId && s.IsActive)
                .Select(s => s.ShortCode)
                .FirstOrDefaultAsync(ct);

            if (string.IsNullOrWhiteSpace(code))
                throw new InvalidOperationException($"Status code not found for StatusId={statusId}");

            return code;
        }
        public async Task<AttendanceRegularization?> GetApprovedRegularizationAsync(
    int userId,
    DateOnly date,
    CancellationToken ct)
        {
            var approvedStatusId = await GetStatusIdByCodeAsync(AttendanceConstants.Approved, ct);
            return await _db.AttendanceRegularizations
                .AsNoTracking()
                .Where(r =>
                    r.UserId == userId &&
                    r.AttendanceDate == date &&
                    r.StatusId == approvedStatusId &&
                    r.IsActive)
                .FirstOrDefaultAsync(ct);
        }

        /// Validates whether attendance is frozen for a user on a given date.
        public async Task EnsureAttendanceNotFrozenAsync(
    int userId,
    DateOnly date,
    CancellationToken ct)
        {
            var isFrozen = await _db.DailyAttendances
                .AsNoTracking()
                .Where(d =>
                    d.UserId == userId &&
                    d.AttendanceDate == date &&
                    d.IsActive)
                .Select(d => d.IsFreezed)
                .FirstOrDefaultAsync(ct);

            if (isFrozen)
            {
                throw new InvalidOperationException(
                    $"Attendance is frozen for the selected date ({date}).");
            }
        }
        public async Task<IReadOnlyList<DailyAttendance>> ListFreezeAsync(
    int? userId,
    bool? isFreezed,
    DateOnly? fromDate,
    DateOnly? toDate,
    CancellationToken ct)
        {
            var query = _db.DailyAttendances
                .AsNoTracking()
                .Include(d => d.User)
                .Where(d => d.IsActive);

            if (userId.HasValue)
                query = query.Where(d => d.UserId == userId.Value);

            if (isFreezed.HasValue)
                query = query.Where(d => d.IsFreezed == isFreezed.Value);

            if (fromDate.HasValue)
                query = query.Where(d => d.AttendanceDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(d => d.AttendanceDate <= toDate.Value);

            return await query
                .OrderByDescending(d => d.AttendanceDate)
                .ThenBy(d => d.UserId)
                .ToListAsync(ct);
        }

        public async Task EnsureAttendanceNotFrozenAsync(
            int userId,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken ct)
        {
            var start = fromDate <= toDate ? fromDate : toDate;
            var end = fromDate <= toDate ? toDate : fromDate;

            for (var day = start; day <= end; day = day.AddDays(1))
            {
                await EnsureAttendanceNotFrozenAsync(userId, day, ct);
            }
        }
    }
}
