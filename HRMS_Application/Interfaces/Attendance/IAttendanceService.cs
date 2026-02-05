using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IAttendanceService
    {

        Task<AttendanceCalendarDto> GetCalendarAsync(
    int userId, int year, int month, CancellationToken ct);
        Task<WorkScheduleDto> GetWorkScheduleAsync(int userId, CancellationToken ct);
        Task<List<CalendarRosterDto>> GetCalendarRosterAsync(int userId, int year, int month, CancellationToken ct);
        Task<PagedResult<EmployeeAttendanceGroupDto>> GetAttendanceListAsync(
    AttendanceListRequestDto req,
    CancellationToken ct,
    bool canViewAll,
    bool canViewTeam,
    bool canViewOwn);

        Task<PagedResult<AttendanceSummaryDto>> GetSummaryAsync(
            AttendanceSummaryRequestDto req,
            CancellationToken ct,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn);

        Task<PagedResult<LateEarlyReportDto>> GetLateEarlyReportAsync(
    DateOnly from,
    DateOnly to,
    CancellationToken ct,
    int? departmentId,
    int? designationId,
    List<int>? employeeIds,
    int page,
    int pageSize,
    string SearchText,
    bool canViewAll,
    bool canViewTeam);

        Task<PagedResult<RegularizationReportDto>> GetRegularizationReportAsync(
            AttendanceSummaryRequestDto req,
            CancellationToken ct,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn);

        Task<PagedResult<LeaveBalanceReportDto>> GetLeaveBalanceReportAsync(
            AttendanceSummaryRequestDto req,
            CancellationToken ct,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn);

    }
}
