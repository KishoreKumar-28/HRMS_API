using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using Microsoft.EntityFrameworkCore;
using System.Linq;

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
                .AnyAsync(s => s.UserId == userId &&
                              s.IsActive &&
                              s.ShiftDate.Contains(shiftDate),
                         cancellationToken);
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

        public async Task<AssignShift?> GetAssignShiftByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.AssignShifts
                .FirstOrDefaultAsync(a => a.UserId == userId && a.IsActive, cancellationToken);
        }
        #endregion

        #region Query Operations
        public IQueryable<AssignShift> GetActiveAssignShiftsQuery()
        {
            return _context.AssignShifts
                .Include(x => x.User)
                .Include(x => x.Shift)
                .Where(x => x.IsActive &&
                            x.CompanyId == _userAccessor.CompanyId() &&
                            x.BranchId == _userAccessor.BranchId());
        }

        public async Task<(IEnumerable<AssignShiftResponseDto> Data, int TotalCount)> GetAssignShiftsAsync(
            int? assignShiftId = null,
            string? searchTerm = null,
            int? employeeId = null,
            DateOnly? fromDate = null,
            DateOnly? toDate = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var query = _context.AssignShifts
                .Include(x => x.User)
                .Include(x => x.Shift)
                .Where(x => x.IsActive &&
                            x.CompanyId == _userAccessor.CompanyId() &&
                            x.BranchId == _userAccessor.BranchId());

            if (assignShiftId.HasValue)
                query = query.Where(x => x.AssignShiftId == assignShiftId.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var loweredTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.User.UserName.ToLower().Contains(loweredTerm) ||
                    x.User.EmployeeCode.ToLower().Contains(loweredTerm) ||
                    x.Shift.ShiftName.ToLower().Contains(loweredTerm));
            }

            if (employeeId.HasValue)
                query = query.Where(x => x.User.UserId == employeeId.Value);

            // Filter by date range - check if any date in ShiftDate array falls within range
            if (fromDate.HasValue || toDate.HasValue)
            {
                query = query.Where(x => x.ShiftDate.Any(date =>
                    (!fromDate.HasValue || date >= fromDate.Value) &&
                    (!toDate.HasValue || date <= toDate.Value)
                ));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var entities = await query
                .OrderBy(x => x.AssignShiftId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var data = entities.Select(a => new AssignShiftResponseDto
            {
                AssignShiftId = a.AssignShiftId,
                UserId = a.UserId,
                ShiftId = a.ShiftId,
                ShiftDates = a.ShiftDate,
                ShiftName = a.Shift?.ShiftName,
                EmployeeCode = a.User.EmployeeCode,
                EmployeeName = a.User.UserName,
                StartTime = a.Shift?.StartTime,
                EndTime = a.Shift?.EndTime
            }).ToList();

            return (data, totalCount);
        }

        public async Task<List<ExistingShiftDto>> GetExistingShiftsAsync(
            List<int> userIds,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default)
        {
            var shifts = await _context.AssignShifts
                .Where(s => s.IsActive && userIds.Contains(s.UserId))
                .ToListAsync(cancellationToken);

            var result = new List<ExistingShiftDto>();

            foreach (var shift in shifts)
            {
                foreach (var date in shift.ShiftDate)
                {
                    if (date >= fromDate && date <= toDate)
                    {
                        result.Add(new ExistingShiftDto
                        {
                            UserId = shift.UserId,
                            ShiftDate = date
                        });
                    }
                }
            }

            return result;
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
        public async Task<List<AssignShift>> GetAssignShiftsByDatesAsync(
      int userId,
      List<DateOnly> shiftDates,
      CancellationToken cancellationToken = default)
        {
            // Query the database for active shift assignments for the given user and dates
            return await _context.AssignShifts
                           .Where(s => s.UserId == userId && s.IsActive && s.ShiftDate.Any(date => shiftDates.Contains(date)))
                .ToListAsync(cancellationToken);
        }
    }
}