using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceRepository
    {
        Task<IQueryable<DailyAttendance>> QueryDailyAttendanceAsync(CancellationToken ct);
        Task<IReadOnlyList<HRMS_Domain.Models.Entity.AssignShift>> GetAssignedShiftsAsync(
    int userId, DateOnly from, DateOnly to, CancellationToken ct);

        Task<IReadOnlyList<DailyAttendance>> GetDailyAttendanceAsync(
            int userId, DateOnly from, DateOnly to, CancellationToken ct);

        Task<IReadOnlyList<Holiday>> GetHolidaysAsync(
            int userId, DateOnly from, DateOnly to, CancellationToken ct);

        Task<IReadOnlyList<LeaveTransaction>> GetLeavesAsync(
            int userId, DateOnly from, DateOnly to, CancellationToken ct);
        Task<UserBasicDto?> GetUserBasicAsync(int userId, CancellationToken ct);
        Task<List<UserBasicDto>> GetUsersByCompanyBranchAsync(
            Guid companyId,
            short branchId,
            CancellationToken ct,
            int? userId = null,
            int? departmentId = null,
            int? divisionId = null,
            string? employeeCode = null,
            string? searchText = null);
        Task<User?> GetUserDetailsAsync(int userId, CancellationToken ct);
        Task<User?> GetUserJoiningDateAsync(int userId, CancellationToken ct);
        Task<List<VwCaptureAttendance>> GetCaptureAttendanceAsync(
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
       CancellationToken ct);

        Task<List<AttendanceSummaryDto>> GetAttendanceSummaryAsync(
            Guid companyId,
            short branchId,
            DateOnly from,
            DateOnly to,
            int? departmentId,
            int? divisionId,
            int? designationId,
            List<int>? employeeIds,
            string SearchText,
            CancellationToken ct);

        Task<List<LateEarlyReportRawDto>> GetLateEarlyReportAsync(
             Guid companyId,
             short branchId,
             DateOnly from,
             DateOnly to,
             int? departmentId,
             int? designationId,
             List<int>? employeeIds,
             string SearchText,
             CancellationToken ct);
        Task<Dictionary<int, List<AssignShift>>> GetAssignShiftsForUsersAsync(
                  List<int?> userIds,
                  DateOnly from,
                  DateOnly to,
                  CancellationToken ct);
        Task<List<AttendancePunch>> GetAttendancePunchesForUsersAsync(
            DateOnly from,
            DateOnly to,
            List<int?> userIds,
            CancellationToken ct);
        Task<IReadOnlyList<AttendanceStatusMaster>> GetAttendanceStatusMastersAsync(
            CancellationToken ct);

        Task<List<UserReportDetailDto>> GetUsersForReportAsync(
             Guid companyId,
             short branchId,
             CancellationToken ct,
             DateOnly? from = null,
             DateOnly? to = null,
             int? departmentId = null,
             int? divisionId = null,
             int? designationId = null,
             List<int>? employeeIds = null,
             string? searchText = null);

        Task<List<LeaveEntitlement>> GetLeaveEntitlementsForReportAsync(
             Guid companyId,
             short branchId,
             List<int> years,
             CancellationToken ct,
             int? departmentId = null,
             int? divisionId = null,
             int? designationId = null,
             List<int>? employeeIds = null,
             string? searchText = null);

        Task<List<LeaveTransaction>> GetLeaveTransactionsForReportAsync(
             Guid companyId,
             short branchId,
             DateOnly from,
             DateOnly to,
             CancellationToken ct,
             int? departmentId = null,
             int? divisionId = null,
             int? designationId = null,
             List<int>? employeeIds = null,
             string? searchText = null);
    }

}
