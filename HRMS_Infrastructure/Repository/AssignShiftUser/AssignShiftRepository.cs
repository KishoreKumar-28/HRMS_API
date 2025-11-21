using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.AssignShiftRepository
{
    public class AssignShiftRepository : IAssignShiftRepo
    {
        private readonly HRMSDbContext _context;
        private readonly CurrentUserAccessor _userAccessor;

        public AssignShiftRepository(HRMSDbContext context, CurrentUserAccessor userAccessor)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userAccessor = userAccessor ?? throw new ArgumentNullException(nameof(userAccessor));
        }

        #region Check Operations
        public async Task<bool> IsShiftAlreadyAssignedAsync(int userId, DateOnly shiftDate, CancellationToken cancellationToken = default)
        {
            return await _context.AssignShifts
                .AnyAsync(s => s.UserId == userId && s.IsActive && s.ShiftDate == shiftDate, cancellationToken);
        }

        public async Task<bool> ShiftExistsAsync(int shiftId, CancellationToken cancellationToken = default)
        {
            return await _context.Shifts
                .AnyAsync(s => s.ShiftId == shiftId && s.IsActive, cancellationToken);
        }
        #endregion

        #region User Operations
        public async Task<UserBasicInfoDto?> GetUserBasicInfoAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Where(u => u.UserId == userId && u.IsActive == true)
                .Select(u => new UserBasicInfoDto
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Email = u.Email,
                    EmployeeCode = u.EmployeeCode ?? string.Empty
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<UserBasicInfoDto>> GetActiveUsersByIdsAsync(List<int> userIds, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Where(u => userIds.Contains(u.UserId) && u.IsActive == true)
                .Select(u => new UserBasicInfoDto
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Email = u.Email,
                    EmployeeCode = u.EmployeeCode ?? string.Empty
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<Dictionary<string, UserCompanyBranchDto>> GetUsersByEmployeeCodesAsync(
            List<string> employeeCodes,
            CancellationToken cancellationToken = default)
        {
            var normalizedCodes = employeeCodes.Select(e => e.Trim().ToLower()).ToList();

            return await _context.Users
                .Where(u => u.IsActive == true && !string.IsNullOrWhiteSpace(u.EmployeeCode))
                .Where(u => normalizedCodes.Contains(u.EmployeeCode.Trim().ToLower()))
                .ToDictionaryAsync(
                    u => u.EmployeeCode.Trim().ToLower(),
                    u => new UserCompanyBranchDto
                    {
                        UserId = u.UserId,
                        CompanyId = u.CompanyId,
                        BranchId = u.BranchId
                    },
                    cancellationToken);
        }

        public async Task<List<ReportingUserDto>> GetReportingUsersAsync(int managerId, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Where(u => u.IsActive == true && u.ReportingTo == managerId)
                .Select(u => new ReportingUserDto
                {
                    UserId = u.UserId,
                    EmployeeCode = u.EmployeeCode ?? string.Empty,
                    UserName = u.UserName,
                    Email = u.Email
                })
                .ToListAsync(cancellationToken);
        }
        #endregion

        #region Shift Operations
        public async Task<string?> GetShiftNameAsync(int shiftId, CancellationToken cancellationToken = default)
        {
            return await _context.Shifts
                .Where(s => s.ShiftId == shiftId)
                .Select(s => s.ShiftName)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<string?> GetShiftCodeAsync(int shiftId, CancellationToken cancellationToken = default)
        {
            return await _context.Shifts
                .Where(s => s.ShiftId == shiftId)
                .Select(s => s.ShiftCode)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Dictionary<string, short>> GetShiftsByNamesAsync(
            List<string> shiftNames,
            CancellationToken cancellationToken = default)
        {
            var normalizedNames = shiftNames.Select(n => n.Trim().ToLower()).ToList();

            return await _context.Shifts
                .Where(s => s.IsActive && normalizedNames.Contains(s.ShiftName.Trim().ToLower()))
                .ToDictionaryAsync(
                    s => s.ShiftName.Trim().ToLower(),
                    s => (short)s.ShiftId,
                    cancellationToken);
        }
        #endregion

        #region AssignShift CRUD
        public async Task AddAssignShiftAsync(AssignShift entity, CancellationToken cancellationToken = default)
        {
            await _context.AssignShifts.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<AssignShift?> GetActiveShiftByUserAndDateAsync(int userId, DateOnly shiftDate, CancellationToken cancellationToken)
        {
            return await _context.AssignShifts
                .FirstOrDefaultAsync(x => x.UserId == userId
                                          && x.ShiftDate == shiftDate
                                          && x.IsActive,
                                      cancellationToken);
        }


        public async Task AddMultipleAssignShiftsAsync(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default)
        {
            await _context.AssignShifts.AddRangeAsync(shifts, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAssignShiftAsync(AssignShift entity, CancellationToken cancellationToken = default)
        {
            _context.AssignShifts.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateMultipleAssignShiftsAsync(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default)
        {
            _context.AssignShifts.UpdateRange(shifts);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<AssignShift?> GetAssignShiftByIdAsync(int assignShiftId, CancellationToken cancellationToken = default)
        {
            return await _context.AssignShifts
                .FirstOrDefaultAsync(a => a.AssignShiftId == assignShiftId, cancellationToken);
        }
        #endregion

        #region Query Operations
        public async Task<PagedResult<AssignShiftResponseDto>> GetAssignShiftsAsync(
     int? assignShiftId,
     string? searchTerm,
     int? employeeId,
     DateOnly? fromDate,
     DateOnly? toDate,
     int pageNumber,
     int pageSize,
     CancellationToken cancellationToken)
        {
            var query = _context.AssignShifts
                .Include(x => x.User)
                .Include(x => x.Shift)
                .Where(x => x.IsActive);

            if (assignShiftId.HasValue)
                query = query.Where(x => x.AssignShiftId == assignShiftId);

            if (employeeId.HasValue)
                query = query.Where(x => x.UserId == employeeId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(x =>
                    x.User.EmployeeCode.Contains(searchTerm) ||
                    x.User.UserName.Contains(searchTerm));

            // Determine month date range
            var start = fromDate ?? new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var end = toDate ?? start.AddMonths(1).AddDays(-1);

            query = query.Where(x => x.ShiftDate >= start && x.ShiftDate <= end);

            var totalCount = await query.CountAsync(cancellationToken);

            var rawData = await query
                .OrderByDescending(x => x.ShiftDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            // Build ALL dates in the selected month
            var allDates = Enumerable.Range(0, end.DayNumber - start.DayNumber + 1)
                                     .Select(offset => start.AddDays(offset))
                                     .ToList();

            // GROUP BY EMPLOYEE
            var result = rawData
                .GroupBy(x => new { x.UserId, x.User.EmployeeCode, x.User.UserName })
                .Select(g =>
                {
                    // Dictionary of ASSIGNED shifts
                    var assigned = g.ToDictionary(
                        s => s.ShiftDate,
                        s => new AssignShiftDetailsDto
                        {
                            ShiftDate = s.ShiftDate,
                            ShiftId = s.ShiftId,
                            ShiftName = s.Shift.ShiftName,
                            ShiftStart = ConvertDecimalToTime(s.Shift.StartTime),
                            ShiftEnd = ConvertDecimalToTime(s.Shift.EndTime)
                        });

                    // Final list containing ALL DAYS
                    var fullShiftList = allDates
                        .Select(d =>
                            assigned.ContainsKey(d)
                                ? assigned[d]
                                : new AssignShiftDetailsDto
                                {
                                    ShiftDate = d,
                                    ShiftId = 0,
                                    ShiftName = "No Shift Assigned",
                                    ShiftStart = null,
                                    ShiftEnd = null
                                })
                        .OrderBy(x => x.ShiftDate)
                        .ToList();

                    return new AssignShiftResponseDto
                    {
                        EmployeeId = g.Key.UserId,
                        EmployeeCode = g.Key.EmployeeCode ?? "",
                        EmployeeName = g.Key.UserName ?? "",
                        Shifts = fullShiftList
                    };
                })
                .ToList();

            // Return paged result
            return new PagedResult<AssignShiftResponseDto>(
                pageNumber,
                pageSize,
                totalCount,
                result.AsReadOnly()
            );
        }



        private static TimeOnly ConvertDecimalToTime(decimal value)
        {
            int intValue = (int)value;
            int hours = intValue / 100;
            int minutes = intValue % 100;
            return new TimeOnly(hours, minutes);
        }


        public async Task<List<ExistingShiftDto>> GetExistingShiftsAsync(
            List<int> userIds,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default)
        {
            return await _context.AssignShifts
                .Where(s => s.IsActive &&
                           userIds.Contains(s.UserId) &&
                           s.ShiftDate >= fromDate &&
                           s.ShiftDate <= toDate)
                .Select(s => new ExistingShiftDto
                {
                    UserId = s.UserId,
                    ShiftDate = s.ShiftDate
                })
                .ToListAsync(cancellationToken);
        }
        #endregion

        #region Audit Operations
        public async Task<int> AddAuditLogAsync(AuditLog auditLog, CancellationToken cancellationToken = default)
        {
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync(cancellationToken);
            return (int)auditLog.AuditId;
        }

        public async Task AddMultipleAuditLogsAsync(IEnumerable<AuditLog> auditLogs, CancellationToken cancellationToken = default)
        {
            await _context.AuditLogs.AddRangeAsync(auditLogs, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        #endregion
    }
}