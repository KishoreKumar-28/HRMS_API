using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceRepository : IAttendanceRepository
    {
        private readonly HRMSDbContext _db;
        private readonly CurrentUserAccessor _me;

        public AttendanceRepository(HRMSDbContext db, CurrentUserAccessor me)
        {
            _db = db;
            _me = me;
        }

        #region Base Attendance Queries
        public Task<IQueryable<DailyAttendance>> QueryDailyAttendanceAsync(CancellationToken ct)
        {
            return Task.FromResult(
                _db.DailyAttendances
                    .AsNoTracking()
                    .Include(a => a.User)
                        .ThenInclude(u => u.AssignShiftUsers)
                        .ThenInclude(s => s.Shift)
                    .Include(a => a.AttendanceStatus)
                    .Include(a => a.AttendanceRegularizations)
                        .ThenInclude(r => r.Status)
                    .Include(a => a.User)
                        .ThenInclude(u => u.LeaveTransactionEmps)
                    .AsQueryable()
            );
        }

        public async Task<IReadOnlyList<AssignShift>> GetAssignedShiftsAsync(
            int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            return await _db.AssignShifts
                .AsNoTracking()
                .Include(a => a.Shift)
                .Where(a => a.UserId == userId &&
                            a.ShiftDate >= from &&
                            a.ShiftDate <= to &&
                            a.IsActive)
                .ToListAsync(ct)
                .ConfigureAwait(false);
        }
        public async Task<Dictionary<int, List<AssignShift>>> GetAssignShiftsForUsersAsync(
           List<int?> userIds,
           DateOnly from,
           DateOnly to,
           CancellationToken ct)
        {
            if (userIds == null || userIds.Count == 0)
                return new Dictionary<int, List<AssignShift>>();

            var rows = await _db.Set<AssignShift>()
                .AsNoTracking()
                .Include(x => x.Shift)
                .Where(a => userIds.Contains(a.UserId)
                            && a.ShiftDate >= from
                            && a.ShiftDate <= to
                            && a.IsActive)
                .ToListAsync(ct);

            return rows.GroupBy(r => r.UserId)
                .ToDictionary(g => g.Key, g => g.ToList());
        }
        public async Task<List<AttendancePunch>> GetAttendancePunchesForUsersAsync(
           DateOnly from,
           DateOnly to,
           List<int?> userIds,
           CancellationToken ct)
        {
            if (userIds == null || userIds.Count == 0)
                return new List<AttendancePunch>();

            // convert to UTC window covering entire days (small extra margin is ok)
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var startLocal = from.ToDateTime(TimeOnly.MinValue);
            var endLocal = to.ToDateTime(new TimeOnly(23, 59, 59)).AddTicks(9999);
            var startUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, istZone);
            var endUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal, istZone);

            // assume attendance punches table has CompanyId/BranchId/UserId and PunchDateTime in UTC
            var punches = await _db.Set<AttendancePunch>()
                .AsNoTracking()
                .Include(p => p.PunchMode)
                .Include(p => p.PunchType)
                .Where(p => p.PunchDateTime >= startUtc && p.PunchDateTime <= endUtc
                            && userIds.Contains(p.UserId)
                            && p.IsActive)
                .ToListAsync(ct);

            return punches;
        }

        public async Task<IReadOnlyList<DailyAttendance>> GetDailyAttendanceAsync(
            int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            return await _db.DailyAttendances
                .AsNoTracking()
                .Include(d => d.AttendanceStatus)
                .Include(d => d.User)
                .Include(d => d.AttendanceRegularizations)
                    .ThenInclude(d => d.Status)
                .Where(d => d.UserId == userId &&
                            d.AttendanceDate >= from &&
                            d.AttendanceDate <= to &&
                            d.IsActive)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Holiday>> GetHolidaysAsync(
            int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            var companyId = _me.CompanyId();
            var branchId = _me.BranchId();
            return await _db.Holidays
                .Where(h => h.Date >= from && h.Date <= to &&
                            h.CompanyId == companyId &&
                            h.BranchId == branchId &&
                            h.HolidayType == HolidayTypeConstants.RegionalHoliday &&
                            h.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<LeaveTransaction>> GetLeavesAsync(
            int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            return await _db.LeaveTransactions
                .Include(x => x.LeaveType)
                .Where(l => l.EmpId == userId &&
                            l.IsActive &&
                            l.LeaveStatus == LeaveStatusConstants.Approved &&
                            l.FromDate <= to && l.ToDate >= from)
                .ToListAsync(ct);
        }

        public async Task<UserBasicDto?> GetUserBasicAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Where(u => u.UserId == userId)
                .Select(u => new UserBasicDto(
                    u.UserId,
                    u.UserName,
                    u.EmployeeCode,
                    u.Department!.DepartmentName ?? string.Empty,
                    u.Team!.TeamName ?? string.Empty,
                    u.JoiningDate,
                    u.CompanyId,
                    u.BranchId))
                .FirstOrDefaultAsync(ct);
        }
        public async Task<User?> GetUserDetailsAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Include(u => u.PersonalDatumUsers)
                .Include(u => u.EmployeeAttendancePolicies)
                .ThenInclude(u => u.Policy)
                .Where(u => u.UserId == userId)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<List<UserBasicDto>> GetUsersByCompanyBranchAsync(
            Guid companyId,
            short branchId,
            CancellationToken ct,
            int? userId = null,
            int? departmentId = null,
            int? divisionId = null,
            string? employeeCode = null,
            string? searchText = null)
        {
            var qry = _db.Users
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Include(u => u.EmployeeAttendancePolicies)
                .ThenInclude(u => u.Policy)
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId && u.BranchId == branchId && u.IsActive == true);

            if (userId.HasValue)
                qry = qry.Where(u => u.UserId == userId.Value);
            if (departmentId.HasValue)
                qry = qry.Where(u => u.DepartmentId == departmentId.Value);
            if (divisionId.HasValue)
                qry = qry.Where(u => u.TeamId == divisionId.Value);
            if (!string.IsNullOrWhiteSpace(employeeCode))
                qry = qry.Where(u => u.EmployeeCode != null &&
                                     EF.Functions.ILike(u.EmployeeCode, $"%{employeeCode.Trim()}%"));
            if (!string.IsNullOrWhiteSpace(searchText))
                qry = qry.Where(u =>
                    (u.UserName != null && EF.Functions.ILike(u.UserName, $"%{searchText.Trim()}%")) ||
                    (u.EmployeeCode != null && EF.Functions.ILike(u.EmployeeCode, $"%{searchText.Trim()}%")));

            return await qry
                .OrderBy(u => u.EmployeeCode)
                .Select(u => new UserBasicDto(
                    u.UserId,
                    u.UserName,
                    u.EmployeeCode,
                    u.Department!.DepartmentName ?? string.Empty,
                    u.Team!.TeamName ?? string.Empty,
                    u.JoiningDate,
                    u.CompanyId,
                    u.BranchId))
                .ToListAsync(ct);
        }

        public async Task<User?> GetUserJoiningDateAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .AsNoTracking()
                .Where(u => u.UserId == userId)
                .Select(u => new User { JoiningDate = u.JoiningDate })
                .FirstOrDefaultAsync(ct);
        }
        #endregion

        #region Custom DB Functions / Views


        public async Task<List<VwCaptureAttendance>> GetCaptureAttendanceAsync(
                  Guid companyId,
                  short branchId,
                  DateOnly from,
                  DateOnly to,
                  int? departmentId,
                  int? divisionId,
                  int? designationId,
                  List<int>? employeeIds,
                  string? attendanceStatus,
                  string? regularizationStatus,
                  int? leaveStatus,
                  string? searchText,
                  CancellationToken ct)
        {
            var superAdminRoleId = await _db.Roles.Where(r => r.RoleName == "Super Admin").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var companyAdminRoleId = await _db.Roles.Where(r => r.RoleName == "Company Admin").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var tempUserRoleId = await _db.Roles.Where(r => r.RoleName == "Temp User").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var dummyUserRoleId = await _db.Roles.Where(r => r.RoleName == "Dummy User").Select(r => r.RoleId).FirstOrDefaultAsync(ct);

            var qry = _db.Set<VwCaptureAttendance>()
                .AsNoTracking()
                .Where(a => a.AttendanceDate >= from && a.AttendanceDate <= to && a.CompanyId == companyId && a.BranchId == branchId);

            if (superAdminRoleId > 0) qry = qry.Where(a => a.RoleId != superAdminRoleId);
            if (companyAdminRoleId > 0) qry = qry.Where(a => a.RoleId != companyAdminRoleId);
            if (tempUserRoleId > 0) qry = qry.Where(a => a.RoleId != tempUserRoleId);
            if (dummyUserRoleId > 0) qry = qry.Where(a => a.RoleId != dummyUserRoleId);

            if (departmentId.HasValue) qry = qry.Where(a => a.DepartmentId == departmentId.Value);
            if (divisionId.HasValue) qry = qry.Where(a => a.DivisionId == divisionId.Value);
            if (designationId.HasValue) qry = qry.Where(a => a.DesignationId == designationId.Value);
            if (employeeIds is { Count: > 0 }) qry = qry.Where(a => employeeIds.Contains((int)a.UserId));
            if (!string.IsNullOrWhiteSpace(attendanceStatus)) qry = qry.Where(a => a.AttendanceStatus == attendanceStatus);
            if (!string.IsNullOrWhiteSpace(regularizationStatus)) qry = qry.Where(a => a.RegularizationStatus == regularizationStatus);
            if (leaveStatus.HasValue) qry = qry.Where(a => a.LeaveStatus == leaveStatus.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                qry = qry.Where(a => EF.Functions.ILike(a.EmployeeCode, $"%{searchText.Trim()}%") || EF.Functions.ILike(a.UserName, $"%{searchText.Trim()}%"));
            }

            return await qry
                .OrderBy(a => a.EmployeeCode)
                .ThenBy(a => a.AttendanceDate)
                .ToListAsync(ct);
        }

        public async Task<List<AttendanceSummaryDto>> GetAttendanceSummaryAsync(
            Guid companyId,
            short branchId,
            DateOnly from,
            DateOnly to,
            int? departmentId,
            int? divisionId,
            int? designationId,
            List<int>? employeeIds,
            string search,
            CancellationToken ct)
        {
            var employeeArray = employeeIds?.Any() == true
                ? employeeIds.ToArray()
                : Array.Empty<int>();

            var parameters = new[]
            {
                new NpgsqlParameter("p_company_id", companyId),
                new NpgsqlParameter("p_branch_id", branchId),
                new NpgsqlParameter("p_from", from),
                new NpgsqlParameter("p_to", to),
                new NpgsqlParameter("p_department_id", (object?)departmentId ?? DBNull.Value),
                new NpgsqlParameter("p_division_id", (object?)divisionId ?? DBNull.Value),
                new NpgsqlParameter("p_designation_id", (object?)designationId ?? DBNull.Value),
                new NpgsqlParameter("p_employee_ids", employeeArray.Length > 0 ? employeeArray : DBNull.Value),
                new NpgsqlParameter("p_search", (object?)search ?? DBNull.Value)
            };

            return await _db.Set<AttendanceSummaryDto>()
                .FromSqlRaw("SELECT * FROM fn_attendance_summary(@p_company_id,@p_branch_id,@p_from,@p_to,@p_department_id,@p_division_id,@p_designation_id,@p_employee_ids,@p_search)", parameters)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<List<LateEarlyReportRawDto>> GetLateEarlyReportAsync(
            Guid companyId,
            short branchId,
            DateOnly from,
            DateOnly to,
            int? departmentId,
            int? designationId,
            List<int>? employeeIds,
            string search,
            CancellationToken ct)
        {
            var fromDt = from.ToDateTime(TimeOnly.MinValue);
            var toDt = to.ToDateTime(TimeOnly.MinValue);

            var parameters = new[]
            {
        new NpgsqlParameter("p_company_id", companyId),
        new NpgsqlParameter("p_branch_id", branchId),
        new NpgsqlParameter("p_from", NpgsqlTypes.NpgsqlDbType.Date) { Value = fromDt },
        new NpgsqlParameter("p_to", NpgsqlTypes.NpgsqlDbType.Date) { Value = toDt },
        new NpgsqlParameter("p_department_id", (object?)departmentId ?? DBNull.Value),
        new NpgsqlParameter("p_designation_id", (object?)designationId ?? DBNull.Value),
        new NpgsqlParameter("p_employee_ids", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Integer)
        {
            Value = (object?)employeeIds?.ToArray() ?? DBNull.Value
        },
        new NpgsqlParameter("p_search", (object?)search ?? DBNull.Value)
    };

            var result = await _db.Set<LateEarlyReportRawDto>()
                .FromSqlRaw(@"SELECT * FROM fn_late_early_report(
            @p_company_id, 
            @p_branch_id, 
            @p_from, 
            @p_to, 
            @p_department_id, 
            @p_designation_id,
            @p_employee_ids,
            @p_search)", parameters)
                .AsNoTracking()
                .ToListAsync(ct);


            return result;
        }

        #endregion
        public async Task<IReadOnlyList<AttendanceStatusMaster>> GetAttendanceStatusMastersAsync(
    CancellationToken ct)
        {
            return await _db.AttendanceStatusMasters
                .AsNoTracking()
                .Where(x => x.IsActive)
                .ToListAsync(ct);
        }
        public async Task<List<UserReportDetailDto>> GetUsersForReportAsync(
             Guid companyId,
             short branchId,
             CancellationToken ct,
             DateOnly? from = null,
             DateOnly? to = null,
             int? departmentId = null,
             int? divisionId = null,
             int? designationId = null,
             List<int>? employeeIds = null,
             string? searchText = null)
        {
            var superAdminRoleId = await _db.Roles
                .Where(r => r.RoleName == "Super Admin")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            var companyAdminRoleId = await _db.Roles
                .Where(r => r.RoleName == "Company Admin")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            var tempUserRoleId = await _db.Roles
                .Where(r => r.RoleName == "Temp User")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            var dummyUserRoleId = await _db.Roles
                .Where(r => r.RoleName == "Dummy User")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            var qry = _db.Users
                 .Include(u => u.PersonalDatumUsers)
                 .Include(u => u.Grade)
                 .Include(u => u.Branch)
                 .Include(u => u.Team)
                 .Include(u => u.Designation)
                 .Include(u => u.Department)
                 .AsNoTracking()
                 .Where(u => u.CompanyId == companyId && u.BranchId == branchId);

            // Exclude users with these roles
            if (superAdminRoleId > 0) qry = qry.Where(u => u.RoleId != superAdminRoleId);
            if (companyAdminRoleId > 0) qry = qry.Where(u => u.RoleId != companyAdminRoleId);
            if (tempUserRoleId > 0) qry = qry.Where(u => u.RoleId != tempUserRoleId);
            if (dummyUserRoleId > 0) qry = qry.Where(u => u.RoleId != dummyUserRoleId);

            if (from.HasValue)
            {
                qry = qry.Where(u => u.IsActive == true || (u.RelievedDate != null && u.RelievedDate >= from.Value));
            }
            else
            {
                qry = qry.Where(u => u.IsActive == true);
            }

            if (departmentId.HasValue) qry = qry.Where(u => u.DepartmentId == departmentId.Value);
            if (divisionId.HasValue) qry = qry.Where(u => u.TeamId == divisionId.Value);
            if (designationId.HasValue) qry = qry.Where(u => u.DesignationId == designationId.Value);
            if (employeeIds != null && employeeIds.Any()) qry = qry.Where(u => employeeIds.Contains(u.UserId));

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var s = searchText.Trim();
                qry = qry.Where(u =>
                    (u.UserName != null && EF.Functions.ILike(u.UserName, $"%{s}%")) ||
                    (u.EmployeeCode != null && EF.Functions.ILike(u.EmployeeCode, $"%{s}%")));
            }

            // Project to DTO
            // Handling DateOfBirth from PersonalDatum (Collection) -> FirstOrDefault
            var data = await qry
                .Select(u => new
                {
                    u.UserId,
                    u.EmployeeCode,
                    u.UserName,
                    u.JoiningDate,
                    DateOfBirth = u.PersonalDatumUsers.Select(p => p.Dob).FirstOrDefault(),
                    Grade = u.Grade != null ? u.Grade.GradeCode : "",
                    BranchName = u.Branch != null ? u.Branch.BranchName : "",
                    SubFunction = u.Team != null ? u.Team.TeamName : "", // Team is used as SubFunction/Division
                    DesignationName = u.Designation != null ? u.Designation.DesignationName : "",
                    DepartmentName = u.Department != null ? u.Department.DepartmentName : ""
                })
                .ToListAsync(ct);

            // Client-side mapping for DateOfBirth conversion if needed (DateTime? to DateOnly?)
            // Assuming DTO asks for DateOnly? and Entity has DateTime?

            return data.Select(x => new UserReportDetailDto(
                x.UserId,
                x.EmployeeCode ?? "",
                x.UserName,
                x.DateOfBirth.HasValue ? DateOnly.FromDateTime(x.DateOfBirth.Value) : null,
                x.JoiningDate,
                x.Grade,
                x.BranchName,
                x.SubFunction,
                x.DesignationName,
                x.DepartmentName
            )).ToList();
        }

        public async Task<List<LeaveEntitlement>> GetLeaveEntitlementsForReportAsync(
             Guid companyId,
             short branchId,
             List<int> years,
             CancellationToken ct,
             int? departmentId = null,
             int? divisionId = null,
             int? designationId = null,
             List<int>? employeeIds = null,
             string? searchText = null)
        {
            var qry = _db.LeaveEntitlements
                .Include(x => x.LeaveType)
                .Include(x => x.Emp)
                .ThenInclude(u => u.PersonalDatumUsers)
                .Include(x => x.Emp.Grade)
                .Include(x => x.Emp.Branch)
                .Include(x => x.Emp.Team)
                .Include(x => x.Emp.Designation)
                .Include(x => x.Emp.Department)
                .AsNoTracking()
                .Where(x => x.Emp.CompanyId == companyId && x.Emp.BranchId == branchId && x.IsActive && years.Contains(x.Year));

            // Access Roles for filtering
            var superAdminRoleId = await _db.Roles.Where(r => r.RoleName == "Super Admin").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var companyAdminRoleId = await _db.Roles.Where(r => r.RoleName == "Company Admin").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var tempUserRoleId = await _db.Roles.Where(r => r.RoleName == "Temp User").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var dummyUserRoleId = await _db.Roles.Where(r => r.RoleName == "Dummy User").Select(r => r.RoleId).FirstOrDefaultAsync(ct);

            if (superAdminRoleId > 0) qry = qry.Where(u => u.Emp.RoleId != superAdminRoleId);
            if (companyAdminRoleId > 0) qry = qry.Where(u => u.Emp.RoleId != companyAdminRoleId);
            if (tempUserRoleId > 0) qry = qry.Where(u => u.Emp.RoleId != tempUserRoleId);
            if (dummyUserRoleId > 0) qry = qry.Where(u => u.Emp.RoleId != dummyUserRoleId);

            if (departmentId.HasValue) qry = qry.Where(x => x.Emp.DepartmentId == departmentId);
            if (divisionId.HasValue) qry = qry.Where(x => x.Emp.TeamId == divisionId);
            if (designationId.HasValue) qry = qry.Where(x => x.Emp.DesignationId == designationId);
            if (employeeIds != null && employeeIds.Any()) qry = qry.Where(x => employeeIds.Contains(x.EmpId));

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var s = searchText.Trim();
                qry = qry.Where(x =>
                    (x.Emp.UserName != null && EF.Functions.ILike(x.Emp.UserName, $"%{s}%")) ||
                    (x.Emp.EmployeeCode != null && EF.Functions.ILike(x.Emp.EmployeeCode, $"%{s}%")));
            }

            return await qry.ToListAsync(ct);
        }

        public async Task<List<LeaveTransaction>> GetLeaveTransactionsForReportAsync(
             Guid companyId,
             short branchId,
             DateOnly from,
             DateOnly to,
             CancellationToken ct,
             int? departmentId = null,
             int? divisionId = null,
             int? designationId = null,
             List<int>? employeeIds = null,
             string? searchText = null)
        {
            var qry = _db.LeaveTransactions
                .Include(x => x.LeaveType)
                .Include(x => x.Emp)
                .AsNoTracking()
                .Where(x => x.Emp.CompanyId == companyId
                         && x.Emp.BranchId == branchId
                         && x.IsActive
                         && x.LeaveStatus == LeaveStatusConstants.Approved
                         && x.FromDate <= to
                         && x.ToDate >= from);

            // Access Roles for filtering
            var superAdminRoleId = await _db.Roles.Where(r => r.RoleName == "Super Admin").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var companyAdminRoleId = await _db.Roles.Where(r => r.RoleName == "Company Admin").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var tempUserRoleId = await _db.Roles.Where(r => r.RoleName == "Temp User").Select(r => r.RoleId).FirstOrDefaultAsync(ct);
            var dummyUserRoleId = await _db.Roles.Where(r => r.RoleName == "Dummy User").Select(r => r.RoleId).FirstOrDefaultAsync(ct);

            if (superAdminRoleId > 0) qry = qry.Where(u => u.Emp.RoleId != superAdminRoleId);
            if (companyAdminRoleId > 0) qry = qry.Where(u => u.Emp.RoleId != companyAdminRoleId);
            if (tempUserRoleId > 0) qry = qry.Where(u => u.Emp.RoleId != tempUserRoleId);
            if (dummyUserRoleId > 0) qry = qry.Where(u => u.Emp.RoleId != dummyUserRoleId);

            if (departmentId.HasValue) qry = qry.Where(x => x.Emp.DepartmentId == departmentId);
            if (divisionId.HasValue) qry = qry.Where(x => x.Emp.TeamId == divisionId);
            if (designationId.HasValue) qry = qry.Where(x => x.Emp.DesignationId == designationId);
            if (employeeIds != null && employeeIds.Any()) qry = qry.Where(x => employeeIds.Contains(x.EmpId));

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var s = searchText.Trim();
                qry = qry.Where(x =>
                    (x.Emp.UserName != null && EF.Functions.ILike(x.Emp.UserName, $"%{s}%")) ||
                    (x.Emp.EmployeeCode != null && EF.Functions.ILike(x.Emp.EmployeeCode, $"%{s}%")));
            }

            return await qry.ToListAsync(ct);
        }
    }
}