using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller responsible for <b>Attendance Management</b> APIs.
    /// Provides endpoints to view detailed attendance lists, summaries, calendar views,
    /// and employee-specific work schedules.
    /// </summary>
    /// <remarks>
    /// All endpoints are secured via JWT authentication and permission checks.
    /// Employees can only view their own data, while HR/Managers can view department- or
    /// organization-wide data depending on permissions.
    /// </remarks>
    [Authorize]
    [ApiController]
    [Route("api/attendance")]
    public sealed class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _svc;
        private readonly CurrentUserAccessor _me;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttendanceController"/>.
        /// </summary>
        /// <param name="svc">Service for attendance operations.</param>
        /// <param name="me">Accessor for the current logged-in user.</param>
        public AttendanceController(
            IAttendanceService svc,
            CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>
        /// Retrieves a detailed, paginated attendance list.
        /// </summary>
        /// <remarks>
        /// <para><b>Permissions:</b></para>
        /// <list type="bullet">
        /// <item><description><c>Attendance.RegularizationView</c> → View all attendance</description></item>
        /// <item><description><c>UserManagement.ManageHr</c> → View attendance for employees in the same branch</description></item>
        /// <item><description><c>UserManagement.ViewOwn</c> → View only own attendance</description></item>
        /// </list>
        ///
        /// Employees with only "ViewOwn" permission cannot query other users’ data.
        /// </remarks>
        /// <param name="req">Request object containing filters (UserId, date range, pagination).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Returns paged attendance list.</description></item>
        /// <item><description><c>403 Forbidden</c> → If user lacks required permissions.</description></item>
        /// <item><description><c>401 Unauthorized</c> → If JWT is missing/invalid.</description></item>
        /// </list>
        /// </returns>
        [HttpPost("list")]
        [ProducesResponseType(typeof(PagedResult<EmployeeAttendanceGroupDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<EmployeeAttendanceGroupDto>>> GetAttendanceList(
                    [FromBody] AttendanceListRequestDto req,
                    CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.ListViewAll, ct);

            var canViewTeam = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.ListViewTeam, ct);

            var canViewOwn = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.ListViewOwn, ct);

            if (!canViewAll && !canViewTeam && !canViewOwn)
                throw new SecurityException("You do not have permission to view attendance data.");

            var result = await _svc.GetAttendanceListAsync(req, ct, canViewAll, canViewTeam, canViewOwn);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a summary of attendance data based on the provided filters.
        /// </summary>
        /// <remarks>
        /// <para><b>Permissions:</b></para>
        /// <list type="bullet">
        /// <item><description><c>UserManagement.ManageHr</c> → View attendance for employees in the same branch.</description></item>
        /// <item><description><c>UserManagement.ViewOwn</c> → View only own attendance summary.</description></item>
        /// </list>
        /// 
        /// Employees with only "ViewOwn" permission cannot query other users’ data.
        /// </remarks>
        /// <param name="req">Request object containing filters such as UserId, year, month, department, and pagination.</param>
        /// <param name="ct">Cancellation token for the asynchronous operation.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Returns the attendance summary.</description></item>
        /// <item><description><c>403 Forbidden</c> → If the user lacks required permissions.</description></item>
        /// <item><description><c>401 Unauthorized</c> → If JWT is missing or invalid.</description></item>
        /// </list>
        /// </returns>
        [HttpPost("summary")]
        [ProducesResponseType(typeof(PagedResult<AttendanceSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PagedResult<AttendanceSummaryDto>>> GetSummary(
            [FromBody] AttendanceSummaryRequestDto req,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewAll, ct);

            var canViewTeam = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewTeam, ct);

            var canViewOwn = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewOwn, ct);

            if (!canViewAll && !canViewTeam && !canViewOwn)
                throw new SecurityException("You do not have permission to view attendance data.");

            var result = await _svc.GetSummaryAsync(req, ct, canViewAll, canViewTeam, canViewOwn);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the current user’s attendance calendar for a specific month and year.
        /// </summary>
        /// <remarks>
        /// <para><b>Permissions:</b></para>
        /// <list type="bullet">
        /// <item><description><c>Attendance.CalendarViewSelf</c> → Required to view own attendance calendar.</description></item>
        /// </list>
        /// </remarks>
        /// <param name="month">Month (1–12).</param>
        /// <param name="year">Year (e.g., 2025).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Calendar with daily attendance statuses.</description></item>
        /// <item><description><c>401 Unauthorized</c> → If user is not logged in.</description></item>
        /// <item><description><c>403 Forbidden</c> → If user lacks required permission.</description></item>
        /// </list>
        /// </returns>
        [HttpGet("calendar")]
        [ProducesResponseType(typeof(AttendanceCalendarDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<AttendanceCalendarDto>> GetMyCalendar(
            [FromQuery] int month,
            [FromQuery] int year,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (uid <= 0) throw new UnauthorizedAccessException("Invalid user token.");

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.CalendarViewSelf, ct))
                throw new SecurityException("You do not have permission to view your attendance calendar.");

            var result = await _svc.GetCalendarAsync(uid, year, month, ct);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the current user’s assigned work schedule (shift, week schedule, timings).
        /// </summary>
        /// <remarks>
        /// <para><b>Permissions:</b></para>
        /// <list type="bullet">
        /// <item><description><c>Attendance.WorkScheduleViewSelf</c> → Required to view own work schedule.</description></item>
        /// </list>
        /// </remarks>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Work schedule for logged-in user.</description></item>
        /// <item><description><c>401 Unauthorized</c> → If user is not logged in.</description></item>
        /// <item><description><c>403 Forbidden</c> → If user lacks required permission.</description></item>
        /// </list>
        /// </returns>
        [HttpGet("my/work-schedule")]
        [ProducesResponseType(typeof(WorkScheduleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<WorkScheduleDto>> GetMyWorkSchedule(CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.WorkScheduleViewSelf, ct))
                throw new SecurityException("You do not have permission to view your work schedule.");

            var result = await _svc.GetWorkScheduleAsync(uid, ct);
            return Ok(result);
        }
        /// <summary>
        /// Retrieves the logged-in user's full monthly attendance calendar with roster details.
        /// </summary>
        /// <remarks>
        /// This API returns each day's shift assignment, check-in/out times, and attendance status
        /// for a given month and year.
        /// <br/><br/>
        /// <b>Returned Data Includes:</b>
        /// <br/>• Date and Day name (e.g., Monday)
        /// <br/>• Assigned shift name
        /// <br/>• Actual check-in and check-out times
        /// <br/>• Daily attendance status (e.g., Present, Leave, Holiday, Week-Off, Absent)
        /// <br/><br/>
        /// <b>Usage:</b>
        /// <br/>• Typically used to display a visual attendance calendar in employee self-service portals.
        /// <br/>• The data is scoped to the currently authenticated user.
        /// <br/><br/>
        /// <b>Example API Call:</b>
        /// <br/>GET /api/attendance/calendar-roster?year=2025&amp;month=10
        /// <br/><br/>
        /// <para><b>Permissions:</b></para>
        /// <list type="bullet">
        /// <item><description><c>Attendance.CalendarRosterViewSelf</c> → Required to view own calendar roster.</description></item>
        /// </list>
        /// </remarks>
        /// <param name="year">
        /// The calendar year to fetch the roster for (e.g., 2025).
        /// </param>
        /// <param name="month">
        /// The calendar month to fetch the roster for (1–12).
        /// </param>
        /// <param name="ct">
        /// Cancellation token for asynchronous operation.
        /// </param>
        /// <returns>
        /// Returns a list of <see cref="CalendarRosterDto"/> representing each day’s shift,
        /// attendance status, and check-in/out details.
        /// </returns>
        /// <response code="200">Successfully returns the monthly calendar roster.</response>
        /// <response code="401">Returned when the user is not authenticated.</response>
        /// <response code="403">Returned when the user does not have permission to view the calendar roster.</response>
        /// <response code="500">Returned when an internal server error occurs.</response>
        [HttpGet("calendar-roster")]
        [ProducesResponseType(typeof(List<CalendarRosterDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<CalendarRosterDto>>> GetCalendarRoster(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.CalendarRosterViewSelf, ct))
                throw new SecurityException("You do not have permission to view your calendar roster.");

            var result = await _svc.GetCalendarRosterAsync(uid, year, month, ct);
            return Ok(result);
        }
        /// <summary>
        /// Retrieves a report of employees who arrived late or left early
        /// based on their assigned attendance policy and shift timings.
        /// </summary>
        /// <remarks>
        /// <para><b>Purpose:</b> Enables HR to view late/early attendance violations for their company/branch.</para>
        /// <para><b>Permissions:</b></para>
        /// <list type="bullet">
        ///   <item><description><c>UserManagement.ManageHr</c> → Required to view this report.</description></item>
        /// </list>
        /// </remarks>
        /// <param name="req"></param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        ///   <item><description><c>200 OK</c> → Returns list of late/early attendance records.</description></item>
        ///   <item><description><c>403 Forbidden</c> → If user lacks permission.</description></item>
        /// </list>
        /// </returns>
        [HttpPost("late-early-report")]
        [ProducesResponseType(typeof(PagedResult<LateEarlyReportDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PagedResult<LateEarlyReportDto>>> GetLateEarlyReport(
            [FromBody] AttendanceSummaryRequestDto req,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.LateViewAll, ct);

            var canViewTeam = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.LateViewTeam, ct);

            if (!canViewAll && !canViewTeam)
                throw new SecurityException("You do not have permission to view attendance data.");

            // Ensure date defaults
            var from = req.FromDate ?? DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-30));
            var to = req.ToDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

            var result = await _svc.GetLateEarlyReportAsync(
                from, to, ct,
                req.DepartmentId, req.DesignationId, req.EmployeeIds,
                req.Page, req.PageSize, req.SearchText, canViewAll, canViewTeam
            );

            return Ok(result);
        }

        /// <summary>
        /// Retrieves a regularization report with counts of pending, approved, and rejected requests per employee.
        /// Also calculates "pending with employee" (absent days eligible for regularization but not applied).
        /// </summary>
        /// <param name="req">Filter params (date range, department, etc.)</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Paged list of regularization stats per employee.</returns>
        [HttpPost("regularization-report")]
        [ProducesResponseType(typeof(PagedResult<RegularizationReportDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<RegularizationReportDto>>> GetRegularizationReport(
            [FromBody] AttendanceSummaryRequestDto req,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            // Reusing the same permissions structure as specific Regularization reports or Summary View
            // Checking "AttendanceReport.SummaryView..." permissions as this is a summary-style report
            
            var canViewAll = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewAll, ct);

            var canViewTeam = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewTeam, ct);

            var canViewOwn = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewOwn, ct);

            if (!canViewAll && !canViewTeam && !canViewOwn)
                throw new SecurityException("You do not have permission to view attendance reports.");

            var result = await _svc.GetRegularizationReportAsync(req, ct, canViewAll, canViewTeam, canViewOwn);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the Leave Balance Report (Monthly).
        /// </summary>
        [HttpPost("leave-balance-report")]
        [ProducesResponseType(typeof(PagedResult<LeaveBalanceReportDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<LeaveBalanceReportDto>>> GetLeaveBalanceReport(
            [FromBody] AttendanceSummaryRequestDto req,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewAll, ct);

            var canViewTeam = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewTeam, ct);

            var canViewOwn = await _me.HasPermissionAsync(
                uid, PermissionConstants.AttendanceReport.SummaryViewOwn, ct);

            if (!canViewAll && !canViewTeam && !canViewOwn)
                throw new SecurityException("You do not have permission to view this report.");

            var result = await _svc.GetLeaveBalanceReportAsync(req, ct, canViewAll, canViewTeam, canViewOwn);
            return Ok(result);
        }
    }
}
