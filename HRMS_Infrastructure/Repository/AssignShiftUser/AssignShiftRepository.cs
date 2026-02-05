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
                    BranchId = u.BranchId,
                    EmployeeCode = u.EmployeeCode,   
                    UserName = u.UserName,           
                    Email = u.Email                 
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
        public async Task<(string ShiftName, decimal StartTime, decimal EndTime)> GetShiftDetailsAsync(int shiftId, CancellationToken cancellationToken = default)
        {
            var shiftDetails = await _context.Shifts
                .Where(s => s.ShiftId == shiftId)
                .Select(s => new
                {
                    s.ShiftName,
                    s.StartTime,
                    s.EndTime
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (shiftDetails != null)
            {
                return (shiftDetails.ShiftName, shiftDetails.StartTime, shiftDetails.EndTime);
            }

            return (null, 0.0m, 0.0m);
        }

        public async Task<Dictionary<string, short>> GetShiftsByCodesAsync(
         List<string> shiftCodes,
         Guid companyId,
         CancellationToken cancellationToken = default)
        {
            var normalizedCodes = shiftCodes
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim().ToLower())
                .Distinct()
                .ToList();

            return await _context.Shifts
                .Where(s =>
                    s.IsActive &&
                    s.CompanyId == companyId &&
                    normalizedCodes.Contains(s.ShiftCode.Trim().ToLower()))
                .ToDictionaryAsync(
                    s => s.ShiftCode.Trim().ToLower(),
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
      List<int>? allowedEmployeeIds,
      DateOnly start,
      DateOnly end,
      int pageNumber,
      int pageSize,
      CancellationToken cancellationToken = default)
        {
            // 1) base employees query (always include active users)
            var employeesQuery = _context.Users
                .Where(u => u.IsActive == true);

            // search filter (case-insensitive)
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var st = searchTerm.Trim();
                var stLower = st.ToLower();

                employeesQuery = employeesQuery.Where(u =>
                    (!string.IsNullOrEmpty(u.EmployeeCode) && u.EmployeeCode.ToLower().Contains(stLower)) ||
                    (!string.IsNullOrEmpty(u.UserName) && u.UserName.ToLower().Contains(stLower)));
            }

            // employee-level restriction (null => all employees)
            if (allowedEmployeeIds != null && allowedEmployeeIds.Any())
            {
                employeesQuery = employeesQuery.Where(u => allowedEmployeeIds.Contains(u.UserId));
            }

            // total employees (for paging) — this is employee count, not shift count
            var totalEmployees = await employeesQuery.CountAsync(cancellationToken);

            // apply paging on employees (order by name)
            var employeesPage = await employeesQuery
                .OrderBy(u => u.UserName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new { u.UserId, u.EmployeeCode, u.UserName })
                .ToListAsync(cancellationToken);

            var employeeIdsPage = employeesPage.Select(e => e.UserId).ToList();

            // If no employees in this page, return empty result
            if (!employeeIdsPage.Any())
            {
                return new PagedResult<AssignShiftResponseDto>(pageNumber, pageSize, totalEmployees, new List<AssignShiftResponseDto>());
            }

            // Fetch assign shifts for employees in page and in date range (and active)
            var shiftsQuery = _context.AssignShifts
                .Include(s => s.Shift)
                .Where(s => s.IsActive
                            && s.ShiftDate >= start
                            && s.ShiftDate <= end
                            && employeeIdsPage.Contains(s.UserId));

            if (assignShiftId.HasValue)
            {
                shiftsQuery = shiftsQuery.Where(s => s.AssignShiftId == assignShiftId.Value);
            }

            var shiftsList = await shiftsQuery.ToListAsync(cancellationToken);

            // Build all dates list inclusive
            var allDates = new List<DateOnly>();
            for (var d = start; d <= end; d = d.AddDays(1))
                allDates.Add(d);

            // Group shifts by employee id for quick lookup
            var shiftsByUser = shiftsList.GroupBy(s => s.UserId)
                                         .ToDictionary(g => g.Key, g => g.ToList());

            // Build response per employee (ensuring employees with zero shifts get "No Shift Assigned" days)
            var resultList = new List<AssignShiftResponseDto>(employeeIdsPage.Count);

            foreach (var emp in employeesPage)
            {
                var assignedShiftsForUser = shiftsByUser.ContainsKey(emp.UserId) ? shiftsByUser[emp.UserId] : new List<AssignShift>();

                // Map assigned shifts to dictionary keyed by ShiftDate
                var assignedDict = assignedShiftsForUser
                    .GroupBy(s => s.ShiftDate)
                    .ToDictionary(
                        g => g.Key,
                        g => g.OrderByDescending(x => x.AssignShiftId).First() // if multiple same date, pick latest (policy)
                    );

                var assignedDetails = new Dictionary<DateOnly, AssignShiftDetailsDto>();
                foreach (var kv in assignedDict)
                {
                    var s = kv.Value;
                    assignedDetails[kv.Key] = new AssignShiftDetailsDto
                    {
                        ShiftDate = s.ShiftDate,
                        ShiftId = s.ShiftId,
                        ShiftCode = s.Shift.ShiftCode,
                        ShiftName = s.Shift?.ShiftName ?? "",
                        ShiftStart = s.Shift != null ? ConvertDecimalToTime(s.Shift.StartTime) : null,
                        ShiftEnd = s.Shift != null ? ConvertDecimalToTime(s.Shift.EndTime) : null
                    };
                }

                // Build full list for month
                var fullShiftList = allDates
                    .Select(d => assignedDetails.ContainsKey(d)
                        ? assignedDetails[d]
                        : new AssignShiftDetailsDto
                        {
                            ShiftDate = d,
                            ShiftId = 0,
                            ShiftCode = "",
                            ShiftName = "No Shift Assigned",
                            ShiftStart = null,
                            ShiftEnd = null
                        })
                    .OrderBy(x => x.ShiftDate)
                    .ToList();

                resultList.Add(new AssignShiftResponseDto
                {
                    EmployeeId = emp.UserId,
                    EmployeeCode = emp.EmployeeCode ?? "",
                    EmployeeName = emp.UserName ?? "",
                    Shifts = fullShiftList,
                    AssignedShiftCount = assignedDetails.Count
                });
            }

            return new PagedResult<AssignShiftResponseDto>(pageNumber, pageSize, totalEmployees, resultList);
        }
        //private static TimeOnly ConvertDecimalToTime(decimal value)
        //{
        //    int hours = (int)value;
        //    decimal fractionalPart = value - hours;

        //    int minutes = (int)(fractionalPart * 60);

        //    return new TimeOnly(hours, minutes);
        //}

        private static TimeOnly? ConvertDecimalToTime(decimal value)
        {
            if (value < 0 || value >= 24)
                return null; // return null instead of crashing

            int hours = (int)value;
            decimal fractionalPart = value - hours;

            int minutes = (int)(fractionalPart * 60);
            if (minutes >= 60)
                minutes = 59;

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