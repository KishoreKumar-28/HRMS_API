using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        //public async Task<IReadOnlyList<AssignShift>> GetAssignedShiftsAsync(
        //    int userId,
        //    DateOnly from,
        //    DateOnly to,
        //    CancellationToken ct)
        //{

        //    return await _db.AssignShifts
        //        .AsNoTracking()              
        //        .Include(a => a.Shift)
        //        .Where(a => a.UserId == userId &&
        //                    a.ShiftDate >= from &&
        //                    a.ShiftDate <= to &&
        //                    a.IsActive)
        //        .ToListAsync(ct)
        //        .ConfigureAwait(false);   
        //}

        public async Task<IReadOnlyList<DailyAttendance>> GetDailyAttendanceAsync(int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            return await _db.DailyAttendances
                .AsNoTracking()
                .Include(d => d.AttendanceStatus)
                .Include(d => d.User)
                .Include(d => d.AttendanceRegularizations).ThenInclude(d => d.Status)
                .Where(d => d.UserId == userId && d.AttendanceDate >= from && d.AttendanceDate <= to && d.IsActive)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Holiday>> GetHolidaysAsync(int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            var companyId = _me.CompanyId();
            var branchId = _me.BranchId();
            return await _db.Holidays
                .Where(h => h.Date >= from && h.Date <= to && h.CompanyId == companyId && h.BranchId == branchId && h.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<LeaveTransaction>> GetLeavesAsync(int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            return await _db.LeaveTransactions
                .Include(x=>x.LeaveType)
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
                    u.JoiningDate
                ))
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
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId && u.BranchId == branchId && u.IsActive == true);

            if (userId.HasValue)
                qry = qry.Where(u => u.UserId == userId.Value);
            if (departmentId.HasValue)
                qry = qry.Where(u => u.DepartmentId == departmentId.Value);
            if (divisionId.HasValue)
                qry = qry.Where(u => u.TeamId == divisionId.Value);
            if (!string.IsNullOrWhiteSpace(employeeCode))
            {
                var emp = employeeCode.Trim();
                qry = qry.Where(u => u.EmployeeCode != null &&
                                     EF.Functions.ILike(u.EmployeeCode, $"%{emp}%"));
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.Trim();
                qry = qry.Where(u =>
                    (u.UserName != null && EF.Functions.ILike(u.UserName, $"%{search}%")) ||
                    (u.EmployeeCode != null && EF.Functions.ILike(u.EmployeeCode, $"%{search}%"))
                );
            }

            qry = qry.OrderBy(u => u.EmployeeCode);

            return await qry
                .Select(u => new UserBasicDto(u.UserId, u.UserName, u.EmployeeCode, u.Department!.DepartmentName ?? string.Empty, u.Team!.TeamName ?? string.Empty, u.JoiningDate))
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

        public Task<IReadOnlyList<AssignShift>> GetAssignedShiftsAsync(int userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
