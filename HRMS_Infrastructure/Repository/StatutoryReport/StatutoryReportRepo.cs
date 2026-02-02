using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.StatutoryReport;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.StatutoryReport
{
    public class StatutoryReportRepo : IStatutoryReportRepo
    {
        private readonly HRMSDbContext _db;
        public StatutoryReportRepo(HRMSDbContext db)
        {
            _db = db;
        }
        public async Task<User?> GetUserDetailsAsync(int userId, CancellationToken ct)
        {
            return await _db.Users
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Include(u => u.Designation)
                .Include(u => u.Grade)
                .Include(u => u.EmployeeAttendancePolicies)
                .ThenInclude(u => u.Policy)
                .Where(u => u.UserId == userId)
                .FirstOrDefaultAsync(ct);
        }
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
            var qry = _db.Set<VwCaptureAttendance>()
                .AsNoTracking()
                .Where(a => a.AttendanceDate >= from && a.AttendanceDate <= to && a.CompanyId == companyId && a.BranchId == branchId);

            if (departmentId.HasValue) qry = qry.Where(a => a.DepartmentId == departmentId.Value);
            if (divisionId.HasValue) qry = qry.Where(a => a.DivisionId == divisionId.Value);
            if (designationId.HasValue) qry = qry.Where(a => a.DesignationId == designationId.Value);
            if (employeeIds is { Count: > 0 }) qry = qry.Where(a => a.UserId.HasValue && employeeIds.Contains(a.UserId.Value));
            if (!string.IsNullOrWhiteSpace(attendanceStatus)) qry = qry.Where(a => a.AttendanceStatus == attendanceStatus);
            if (!string.IsNullOrWhiteSpace(regularizationStatus)) qry = qry.Where(a => a.RegularizationStatus == regularizationStatus);
            if (leaveStatus.HasValue) qry = qry.Where(a => a.LeaveStatus == leaveStatus.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var trimmedSearchText = searchText.Trim();
                qry = qry.Where(a =>
                    (a.EmployeeCode != null && EF.Functions.ILike(a.EmployeeCode, $"%{trimmedSearchText}%")) ||
                    (a.UserName != null && EF.Functions.ILike(a.UserName, $"%{trimmedSearchText}%"))
                );
            }

            return await qry
                .OrderBy(a => a.EmployeeCode)
                .ThenBy(a => a.AttendanceDate)
                .ToListAsync(ct);
        }
        public async Task<IReadOnlyList<AttendanceStatusMaster>> GetAttendanceStatusMastersAsync(
    CancellationToken ct)
        {
            return await _db.AttendanceStatusMasters
                .AsNoTracking()
                .Where(x => x.IsActive)
                .ToListAsync(ct);
        }
    }
}
