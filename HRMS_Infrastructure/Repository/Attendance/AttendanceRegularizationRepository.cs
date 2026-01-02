using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Biometric;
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
        private readonly IBiometricRepository _biometricRepository;
        public AttendanceRegularizationRepository(HRMSDbContext db, IBiometricRepository biometricRepository)
        {
            _db = db;
            _biometricRepository = biometricRepository ?? throw new ArgumentNullException(nameof(biometricRepository));
        }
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

        public async Task<AttendanceStatusMaster> GetStatusIdAsync(string statusCode, CancellationToken ct)
        {
            return await _db.AttendanceStatusMasters
                .Where(s => s.StatusCode == statusCode.ToUpper())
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

            att.AttendanceStatusId = presentId.StatusId;
            att.FirstHalfStatusId = presentId.StatusId;
            att.SecondHalfStatusId = presentId.StatusId;
            att.AttendanceStatusCode = $"{presentId.ShortCode}{presentId.ShortCode}";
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

            // Validate joining date
            var joiningDate = await _db.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.JoiningDate)
                .FirstOrDefaultAsync(ct);

            if (joiningDate == default)
                return new List<PendingRegularizationDto>();

            // Clamp range
            DateOnly fromClamped = (DateOnly)(from < joiningDate ? joiningDate : from);
            DateOnly toClamped = (to > yesterday ? yesterday : to);

            if (fromClamped > toClamped)
                return new List<PendingRegularizationDto>();

            // Load Attendance Policy
            var policy = await _db.EmployeeAttendancePolicies
                .Include(p => p.Policy)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.IsActive, ct);

            if (policy == null)
                return new List<PendingRegularizationDto>();

            // ABSENT DAYS QUERY WITH LEAVE JOIN
            var qryAbsent =
                from att in _db.DailyAttendances
                    .Include(a => a.AttendanceStatus)
                from lv in _db.LeaveTransactions
                    .Where(l =>
                        l.EmpId == userId &&
                        l.IsActive &&
                        l.FromDate <= att.AttendanceDate &&
                        l.ToDate >= att.AttendanceDate)
                    .DefaultIfEmpty()
                where att.UserId == userId &&
                      att.AttendanceDate >= fromClamped &&
                      att.AttendanceDate <= toClamped &&
                      att.IsActive &&
                      att.AttendanceStatus.StatusCode == AttendanceConstants.Absent &&
                      !_db.AttendanceRegularizations.Any(r =>
                          r.AttendanceId == att.AttendanceId &&
                          r.UserId == userId &&
                          r.IsActive)
                select new PendingRegularizationDto
                {
                    AttendanceId = att.AttendanceId,
                    AttendanceDate = att.AttendanceDate,
                    WorkingHours = att.WorkingHours,
                    PolicyMinHours = policy.Policy.MinWorkingHours,
                    AttendanceStatus = att.AttendanceStatus.StatusCode,

                    // LEAVE FIELDS
                    FromLeaveDayPart = lv.FromLeaveDayPart,
                    ToLeaveDayPart = lv.ToLeaveDayPart,
                    LeaveStatus = lv.LeaveStatus
                };

            var result = await qryAbsent.ToListAsync(ct);

            // STEP 1: Fetch leave rows from database
            var approvedLeaveRows = await _db.LeaveTransactions
                .Where(l =>
                    l.EmpId == userId &&
                    l.LeaveStatus == LeaveStatusConstants.Approved &&
                    l.IsActive &&
                    l.FromDate <= toClamped &&
                    l.ToDate >= fromClamped)
                .ToListAsync(ct);
            // STEP 2: Expand each leave range in memory
            var approvedLeaveDates = approvedLeaveRows
                .SelectMany(l =>
                    Enumerable.Range(0, (l.ToDate.DayNumber - l.FromDate.DayNumber + 1))
                              .Select(o => l.FromDate.AddDays(o)))
                .ToHashSet();


            result = result
                .Where(r => !approvedLeaveDates.Contains(r.AttendanceDate))
                .ToList();

            // MISSING DATES → also join leave
            var totalDays = toClamped.DayNumber - fromClamped.DayNumber + 1;
            var allDates = Enumerable.Range(0, totalDays)
                                     .Select(o => fromClamped.AddDays(o));

            var existingDates = await _db.DailyAttendances
                .Where(a => a.UserId == userId &&
                            a.AttendanceDate >= fromClamped &&
                            a.AttendanceDate <= toClamped)
                .Select(a => a.AttendanceDate)
                .ToListAsync(ct);

            var missingDates = allDates
                .Except(existingDates)
                .Where(d => !approvedLeaveDates.Contains(d));

            // Build EF query for missing dates
            var missingDtos =
                from d in missingDates
                from lv in _db.LeaveTransactions
                     .Where(l =>
                         l.EmpId == userId &&
                         l.IsActive &&
                         l.FromDate <= d &&
                         l.ToDate >= d)
                     .DefaultIfEmpty()
                select new PendingRegularizationDto
                {
                    AttendanceId = 0,
                    AttendanceDate = d,
                    WorkingHours = null,
                    PolicyMinHours = policy.Policy.MinWorkingHours,
                    AttendanceStatus = AttendanceConstants.Absent,

                    FromLeaveDayPart = lv.FromLeaveDayPart,
                    ToLeaveDayPart = lv.ToLeaveDayPart,
                    LeaveStatus = lv.LeaveStatus
                };

            result.AddRange(missingDtos);

            // FINAL SORT & RETURN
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
                .Include(x => x.AttendanceStatus)
                .FirstOrDefaultAsync(d => d.UserId == userId && d.AttendanceDate == date, ct);
        }
        public Task<DailyAttendance?> GetDailyAsync(long attendanceId, CancellationToken ct)
        {
            return _db.DailyAttendances
                .Include(x => x.AttendanceStatus)
                .FirstOrDefaultAsync(d => d.AttendanceId == attendanceId, ct);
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
        public async Task<AttendanceRegularization> GetWithUserAndAttendanceAsync(long regularizationId, CancellationToken ct)
        {
            var result = await _db.AttendanceRegularizations
                .Include(r => r.User).ThenInclude(u => u.Department)
                .Include(r => r.User).ThenInclude(u => u.Designation)
                .Include(r => r.Attendance).ThenInclude(a => a.AttendanceStatus)
                .Include(r => r.Status)
                .Include(r => r.RegularizationType)
                .FirstOrDefaultAsync(r => r.RegularizationId == regularizationId && r.IsActive, ct);

            if (result == null)
            {
                throw new KeyNotFoundException($"AttendanceRegularization with ID {regularizationId} not found.");
            }
            return result;
        }

        public async Task<string> GetUserNameByIdAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }
        public async Task<User> GetUserDetailsAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Where(u => u.UserId == userId)
                .FirstOrDefaultAsync(ct) ?? new User();
        }
        public async Task<EmployeeAttendancePolicy?> GetPolicyByUserIdAsync(int userId, CancellationToken ct)
        {
            return await _db.EmployeeAttendancePolicies
                .Include(p => p.Policy)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.IsActive, ct);
        }
        public async Task<string> GetStatusCodeByIdAsync(int statusId, CancellationToken ct)
        {
            return await _db.AttendanceStatusMasters
                .Where(s => s.StatusId == statusId)
                .Select(s => s.StatusCode)
                .FirstOrDefaultAsync(ct) ?? AttendanceConstants.Absent;
        }
        public async Task<List<PendingRegularizationRowDto>> GetUsersPendingRegularizationForDateAsync(
            DateOnly date, CancellationToken ct)
        {
            // 1) Active users joined before date
            var usersQry = _db.Users
                .AsNoTracking()
                .Where(u => u.IsActive == true && u.JoiningDate != null && u.JoiningDate <= date);

            // 2) Holidays
            var holidaysQry = _db.Holidays
                .AsNoTracking()
                .Where(h => h.IsActive == true && h.Date == date);

            // 3) Leaves
            var leavesQry = _db.LeaveTransactions
                .AsNoTracking()
                .Where(l => l.IsActive &&
                            l.LeaveStatus == LeaveStatusConstants.Approved &&
                            l.FromDate <= date && l.ToDate >= date);

            // 4) Assigned shift
            var shiftQry = _db.AssignShifts
                .AsNoTracking()
                .Include(s => s.Shift)
                .Where(s => s.IsActive && s.ShiftDate == date);

            // 5) Daily attendance record
            var attQry = _db.DailyAttendances
                .AsNoTracking()
                .Include(a => a.AttendanceStatus)
                .Where(a => a.IsActive && a.AttendanceDate == date);

            // 6) Already regularized
            var regQry = _db.AttendanceRegularizations
                .AsNoTracking()
                .Where(r => r.IsActive && r.AttendanceDate == date);

            var query =
                from u in usersQry
                join att in attQry on u.UserId equals att.UserId into attJ
                from att in attJ.DefaultIfEmpty()

                join sh in shiftQry on u.UserId equals sh.UserId into shJ
                from sh in shJ.DefaultIfEmpty()

                join h in holidaysQry
                    on new { u.CompanyId, u.BranchId, Date = date }
                    equals new { h.CompanyId, h.BranchId, Date = h.Date } into hJ
                from h in hJ.DefaultIfEmpty()

                join lv in leavesQry on u.UserId equals lv.EmpId into lvJ
                from lv in lvJ.DefaultIfEmpty()

                join reg in regQry on u.UserId equals reg.UserId into regJ
                from reg in regJ.DefaultIfEmpty()

                select new
                {
                    User = u,
                    Att = att,
                    Shift = sh,
                    Holiday = h,
                    Leave = lv,
                    AlreadyReg = reg
                };

            var raw = await query.ToListAsync(ct);
            var result = new List<PendingRegularizationRowDto>();

            foreach (var r in raw)
            {
                bool isHoliday = r.Holiday != null;
                bool onLeave = r.Leave != null;
                bool isWeekOff = r.Shift?.Shift?.ShiftCode == AttendanceConstants.WeekOffCode;
                bool alreadyRegularized = r.AlreadyReg != null;

                // Skip non-working inputs
                if (isHoliday || onLeave || isWeekOff || alreadyRegularized)
                    continue;

                bool needsReg = false;
                string? reason = null;

                // 1) STATUS-BASED REGULARIZATION (highest priority)
                string? attStatusCode = r.Att?.AttendanceStatus?.StatusCode;

                if (attStatusCode == AttendanceConstants.Absent ||
                    attStatusCode == AttendanceConstants.FirstHalf ||
                    attStatusCode == AttendanceConstants.SecondHalf)
                {
                    needsReg = true;
                    reason = $"Attendance marked as {attStatusCode.Replace("_", " ")}";
                }

                // If status already demands regularization → add record & continue
                if (needsReg)
                {
                    result.Add(new PendingRegularizationRowDto
                    {
                        UserId = r.User.UserId,
                        CompanyId = r.User.CompanyId,
                        BranchId = r.User.BranchId,
                        UserName = r.User.UserName,
                        Email = r.User.Email,
                        AttendanceDate = date,
                        CheckIn = r.Att?.CheckInTime?.ToString("HH:mm") ?? "",
                        CheckOut = r.Att?.CheckOutTime?.ToString("HH:mm") ?? "",
                        Reason = reason
                    });
                    continue;
                }

                // 2) FALLBACK TO PUNCH/HOURS LOGIC
                try
                {
                    var empCode = r.User.EmployeeCode;
                    bool crossMidnight = r.Shift?.Shift?.CrossMidnight ?? false;

                    // Shift window (already corrected to UTC inside helper)
                    var (windowStart, windowEnd) =
                        AttendanceMergeHelper.GetShiftWindowStatic(date, crossMidnight);

                    // Web punches
                    var webPunches = await _db.AttendancePunches
                        .Include(p => p.PunchType)
                        .Include(p => p.PunchMode)
                        .Where(p => p.UserId == r.User.UserId &&
                                    p.PunchDateTime >= windowStart &&
                                    p.PunchDateTime <= windowEnd)
                        .ToListAsync(ct);

                    // Biometric punches
                    var bioLogs = new List<BiometricPunchDto>();
                    try
                    {
                        bioLogs = !string.IsNullOrWhiteSpace(empCode)
                                        ? await _biometricRepository.GetLogsBetween(empCode, windowStart, windowEnd, ct)
                                        : new List<BiometricPunchDto>();
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[Reg-User:{r.User.UserId}] Biometric fetch error: {ex.Message}");
                    }
                    // Merge punches
                    var events = AttendanceMergeHelper.MergePunchEvents(webPunches, bioLogs);

                    if (!events.Any())
                    {
                        needsReg = true;
                        reason = "No attendance captured";
                    }
                    else
                    {
                        var firstIn = events.FirstOrDefault(e => e.Type == AttendanceConstants.PTCheckIn)?.Timestamp;
                        var lastOut = events.LastOrDefault(e => e.Type == AttendanceConstants.PTCheckOut)?.Timestamp;

                        if (firstIn == null || lastOut == null)
                        {
                            needsReg = true;
                            reason = "Incomplete in/out punches";
                        }
                        else
                        {
                            if (lastOut < firstIn)
                                lastOut = lastOut.Value.AddDays(1);

                            decimal workMinutes = (decimal)(lastOut.Value - firstIn.Value).TotalMinutes;
                            decimal workHours = Math.Round(workMinutes / 60m, 2);

                            // Load policy
                            var empPolicy = await _db.EmployeeAttendancePolicies
                                .Include(p => p.Policy)
                                .FirstOrDefaultAsync(p => p.UserId == r.User.UserId && p.IsActive, ct);

                            decimal minHours = empPolicy?.Policy?.MinWorkingHours ?? 0;

                            if (workHours < minHours)
                            {
                                needsReg = true;
                                reason = $"Working hours {workHours} < required {minHours}";
                            }
                        }
                    }
                }
                catch
                {
                    needsReg = true;
                    reason = "Attendance processing error";
                }

                if (!needsReg)
                    continue;

                result.Add(new PendingRegularizationRowDto
                {
                    UserId = r.User.UserId,
                    CompanyId = r.User.CompanyId,
                    BranchId = r.User.BranchId,
                    UserName = r.User.UserName,
                    Email = r.User.Email,
                    AttendanceDate = date,
                    CheckIn = r.Att?.CheckInTime?.ToString("HH:mm") ?? "",
                    CheckOut = r.Att?.CheckOutTime?.ToString("HH:mm") ?? "",
                    Reason = reason
                });
            }

            return result.OrderBy(x => x.UserId).ToList();
        }
        public async Task<string> GetUserEmailByIdAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.Email)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }
        public async Task<string?> GetEmployeeCodeAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.EmployeeCode)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<AssignedShiftTimeOnly?> GetShiftForDateAsync(int userId, DateOnly date, CancellationToken ct)
        {
            var raw = await _db.AssignShifts
                           .AsNoTracking()
                           .Where(a => a.UserId == userId && a.IsActive
                                       && a.ShiftDate == date)
                           .OrderByDescending(a => a.ShiftDate)
                           .Select(a => new
                           {
                               a.ShiftId,
                               a.Shift.StartTime,
                               a.Shift.EndTime,
                               a.Shift.CrossMidnight,
                               a.Shift.ShiftCode
                           })
                           .FirstOrDefaultAsync(ct);

            if (raw is null) return null;

            return new AssignedShiftTimeOnly(
                raw.ShiftId,
                ShiftDecimalToTimeOnly(raw.StartTime),
                ShiftDecimalToTimeOnly(raw.EndTime),
                raw.CrossMidnight,
                raw.ShiftCode
                );
        }
        private static TimeOnly ShiftDecimalToTimeOnly(decimal value)
        {
            int hours;
            int minutes;

            if (value < 24m)
            {
                // decimal-hour format (e.g., 8.50 = 8 hours 30 minutes)
                hours = (int)Math.Floor(value);
                minutes = (int)Math.Round((value - hours) * 60m, MidpointRounding.AwayFromZero);

                // Fix edge case where 8.999 → 9:60
                if (minutes == 60)
                {
                    hours += 1;
                    minutes = 0;
                }
            }
            else
            {
                // HHmm numeric format (e.g., 930 = 09:30)
                var iv = (int)Math.Round(value);
                hours = iv / 100;
                minutes = iv % 100;
            }

            return new TimeOnly(hours, minutes, 0);
        }
        public async Task<List<RawAttendanceBundle>> LoadAllAttendanceInputsForDateAsync(
            DateOnly date, CancellationToken ct)
        {
            var users = await _db.Users
                .AsNoTracking()
                .Where(u => u.IsActive == true && u.JoiningDate <= date)
                .ToListAsync(ct);

            var attendance = await _db.DailyAttendances
                .AsNoTracking()
                .Include(a => a.AttendanceStatus)
                .Where(a => a.AttendanceDate == date && a.IsActive)
                .ToListAsync(ct);

            var shifts = await _db.AssignShifts
                .AsNoTracking()
                .Include(s => s.Shift)
                .Where(s => s.ShiftDate == date && s.IsActive)
                .ToListAsync(ct);

            var leaves = await _db.LeaveTransactions
                .AsNoTracking()
                .Where(l => l.IsActive &&
                            l.FromDate <= date &&
                            l.ToDate >= date)
                .ToListAsync(ct);

            var holidays = await _db.Holidays
                .AsNoTracking()
                .Where(h => h.Date == date && h.IsActive == true)
                .ToListAsync(ct);

            var regularizations = await _db.AttendanceRegularizations
                .AsNoTracking()
                .Where(r => r.AttendanceDate == date && r.IsActive)
                .ToListAsync(ct);

            var bundles = new List<RawAttendanceBundle>();

            foreach (var user in users)
            {
                var att = attendance.FirstOrDefault(a => a.UserId == user.UserId);
                var shift = shifts.FirstOrDefault(s => s.UserId == user.UserId);
                if (shift == null)
                {
                    AppLogger.Info($"[WeekOff] No shift assigned → treating as week-off | User={user.UserId}, Date={date}");
                }

                var leaveForUser = leaves.Where(l => l.EmpId == user.UserId).ToList();
                var reg = regularizations.FirstOrDefault(r => r.UserId == user.UserId);

                bool isHoliday = holidays.Any(h => h.CompanyId == user.CompanyId && h.BranchId == user.BranchId);
                bool isWeekOff =
                    shift == null ||
                    shift.Shift?.ShiftCode == AttendanceConstants.WeekOffCode;

                // LOAD WEB PUNCHES
                List<AttendancePunch> webPunches = await _db.AttendancePunches
                    .Where(p => p.UserId == user.UserId && p.PunchDate == date)
                    .Include(p => p.PunchType)
                    .Include(p => p.PunchMode)
                    .ToListAsync(ct);

                // LOAD BIOMETRIC PUNCHES (using FROM–TO)
                var empCode = user.EmployeeCode ?? "";
                List<BiometricPunchDto> bioPunches = new List<BiometricPunchDto>();

                if (!string.IsNullOrWhiteSpace(empCode))
                {
                    // Build punch window for the user’s shift
                    bool crossMidnight = shift?.Shift?.CrossMidnight ?? false;
                    var (windowStart, windowEnd) = AttendanceMergeHelper.GetShiftWindowStatic(date, crossMidnight);

                    try
                    {
                        bioPunches = await _biometricRepository.GetLogsBetween(
                                        empCode,
                                        windowStart,
                                        windowEnd,
                                        ct
                                    );
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[AttendanceBundle] Biometric fetch error for User={user.UserId} Date={date}: {ex.Message}");
                    }
                }

                // Add bundle
                bundles.Add(new RawAttendanceBundle
                {
                    User = user,
                    Attendance = att,
                    Leaves = leaveForUser,
                    Shift = shift,
                    IsHoliday = isHoliday,
                    IsWeekOff = isWeekOff,
                    ExistingRegularization = reg,
                    WebPunches = webPunches,
                    BioPunches = bioPunches
                });
            }

            return bundles;
        }
        public async Task<List<LeaveTransaction>> GetLeavesForUserOnDateAsync(
    int userId, DateOnly date, CancellationToken ct)
        {
            return await _db.LeaveTransactions
                .AsNoTracking()
                .Where(l =>
                    l.EmpId == userId &&
                    l.IsActive &&
                    l.FromDate <= date &&
                    l.ToDate >= date)
                .ToListAsync(ct);
        }
        public async Task<List<DailyAttendance>> GetAttendancesForUserRangeAsync(
    int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            return await _db.DailyAttendances
                .AsNoTracking()
                .Include(a => a.AttendanceStatus)
                .Where(a =>
                    a.UserId == userId &&
                    a.IsActive &&
                    a.AttendanceDate >= from &&
                    a.AttendanceDate <= to)
                .OrderBy(a => a.AttendanceDate)
                .ToListAsync(ct);
        }
        public async Task<List<RawAttendanceBundle>> LoadAttendanceInputsForRangeAsync(
    DateOnly from, DateOnly to, CancellationToken ct)
        {
            var users = await _db.Users
                .AsNoTracking()
                .Where(u => u.IsActive == true && u.JoiningDate <= to)
                .ToListAsync(ct);

            var attendances = await _db.DailyAttendances
                .AsNoTracking()
                .Include(a => a.AttendanceStatus)
                .Where(a => a.AttendanceDate >= from && a.AttendanceDate <= to && a.IsActive)
                .ToListAsync(ct);

            var shifts = await _db.AssignShifts
                .AsNoTracking()
                .Include(s => s.Shift)
                .Where(s => s.ShiftDate >= from && s.ShiftDate <= to && s.IsActive)
                .ToListAsync(ct);

            var leaves = await _db.LeaveTransactions
                .AsNoTracking()
                .Where(l => l.IsActive && l.FromDate <= to && l.ToDate >= from)
                .ToListAsync(ct);

            var holidays = await _db.Holidays
                .AsNoTracking()
                .Where(h => h.IsActive == true && h.Date >= from && h.Date <= to)
                .ToListAsync(ct);

            var regs = await _db.AttendanceRegularizations
                .AsNoTracking()
                .Where(r => r.IsActive && r.AttendanceDate >= from && r.AttendanceDate <= to)
                .ToListAsync(ct);

            var punches = await _db.AttendancePunches
                .AsNoTracking()
                .Include(p => p.PunchType)
                .Include(p => p.PunchMode)
                .Where(p => p.PunchDate >= from && p.PunchDate <= to)
                .ToListAsync(ct);

            var bundles = new List<RawAttendanceBundle>();

            foreach (var u in users)
            {
                for (var d = from; d <= to; d = d.AddDays(1))
                {
                    if (u.JoiningDate > d) continue;

                    var att = attendances.FirstOrDefault(a => a.UserId == u.UserId && a.AttendanceDate == d);
                    var shift = shifts.FirstOrDefault(s => s.UserId == u.UserId && s.ShiftDate == d);
                    var leave = leaves.Where(l => l.EmpId == u.UserId && l.FromDate <= d && l.ToDate >= d).ToList();
                    var reg = regs.FirstOrDefault(r => r.UserId == u.UserId && r.AttendanceDate == d);

                    bool isHoliday = holidays.Any(h => h.Date == d && h.CompanyId == u.CompanyId && h.BranchId == u.BranchId);
                    bool isWeekOff = shift?.Shift?.ShiftCode == AttendanceConstants.WeekOffCode;

                    var web = punches.Where(p => p.UserId == u.UserId && p.PunchDate == d).ToList();

                    var bio = new List<BiometricPunchDto>();
                    if (!string.IsNullOrWhiteSpace(u.EmployeeCode))
                    {
                        bool cross = shift?.Shift?.CrossMidnight ?? false;
                        var (start, end) = AttendanceMergeHelper.GetShiftWindowStatic(d, cross);
                        try
                        {
                            bio = await _biometricRepository.GetLogsBetween(u.EmployeeCode, start, end, ct);
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[AttendanceBundleRange] Biometric fetch error for User={u.UserId} Date={d}: {ex.Message}");
                        }
                    }

                    bundles.Add(new RawAttendanceBundle
                    {
                        User = u,
                        Attendance = att,
                        Leaves = leave,
                        Shift = shift,
                        AttendanceDate = d,
                        ExistingRegularization = reg,
                        IsHoliday = isHoliday,
                        IsWeekOff = isWeekOff,
                        WebPunches = web,
                        BioPunches = bio
                    });
                }
            }

            return bundles;
        }

    }
}
