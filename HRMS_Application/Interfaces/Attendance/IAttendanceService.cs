using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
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
        Task<byte[]> GenerateExportFileAsync<T>(IReadOnlyList<T> data, string format, string reportType, CancellationToken ct);
        Task<PagedResult<EmployeeAttendanceGroupDto>> GetAttendanceListAsync(
                    AttendanceListRequestDto req,
                    CurrentUserAccessor me,
                    CancellationToken ct,
                    bool canViewAll,
                    bool canViewOwn);

        Task<PagedResult<AttendanceSummaryDto>> GetSummaryAsync(
            AttendanceSummaryRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewOwn);

        Task<PagedResult<LateEarlyReportDto>> GetLateEarlyReportAsync(
            DateOnly from,
            DateOnly to,
            CurrentUserAccessor me,
            CancellationToken ct,
            int? departmentId,
            int? designationId,
            List<int>? employeeIds,
            int page,
            int pageSize);

    }
}
