using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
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
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttendanceController"/>.
        /// </summary>
        /// <param name="svc">Service for attendance operations.</param>
        /// <param name="me">Accessor for the current logged-in user.</param>
        /// <param name="permissions">Configured permission settings.</param>
        public AttendanceController(
            IAttendanceService svc,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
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
        [HttpGet("list")]
        [ProducesResponseType(typeof(PagedResult<AttendanceListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PagedResult<AttendanceListItemDto>>> GetAttendanceList(
            [FromQuery] AttendanceListRequestDto req,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ManageHr, ct);
            var canViewOwn = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ViewOwn, ct);

            if (!canViewAll && !canViewOwn)
                throw new SecurityException("You do not have permission to view attendance.");

            if (canViewOwn && !canViewAll)
            {
                if (req.UserId.HasValue && req.UserId.Value != uid)
                    throw new SecurityException("Employees can only view their own attendance.");
                req = req with { UserId = uid };
            }

            var result = await _svc.GetAttendanceListAsync(req, _me, ct, canViewAll, canViewOwn);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves an attendance summary for a given user, month, or custom date range.
        /// </summary>
        /// <remarks>
        /// <para>Can be filtered by:</para>
        /// <list type="bullet">
        /// <item><description>User ID</description></item>
        /// <item><description>Year and Month (to fetch monthly summary)</description></item>
        /// <item><description>Custom From / To date range</description></item>
        /// </list>
        ///
        /// Permissions:
        /// - Employees can only view their own summary.
        /// - HR/Managers can view others depending on configuration.
        /// </remarks>
        /// <param name="userId">Optional user ID. Required for HR/Manager queries.</param>
        /// <param name="year">Optional year filter.</param>
        /// <param name="month">Optional month filter.</param>
        /// <param name="from">Optional custom start date.</param>
        /// <param name="to">Optional custom end date.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Returns summary report.</description></item>
        /// <item><description><c>403 Forbidden</c> → If user lacks permission.</description></item>
        /// </list>
        /// </returns>
        [HttpGet("summary")]
        [ProducesResponseType(typeof(AttendanceSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<AttendanceSummaryDto>>> GetSummary(
            [FromQuery] AttendanceSummaryRequestDto req,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ManageHr, ct);
            var canViewOwn = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ViewOwn, ct);

            if (!canViewAll && !canViewOwn)
                throw new SecurityException("You do not have permission to view summary.");

            if (canViewOwn && !canViewAll)
            {
                if (req.UserId.HasValue && req.UserId.Value != uid)
                    throw new SecurityException("Employees can only view their own summary.");
                req = req with { UserId = uid };
            }

            var result = await _svc.GetSummaryAsync(req, _me, ct, canViewAll, canViewOwn);

            return Ok(result);
        }

        /// <summary>
        /// Retrieves the current user’s attendance calendar for a specific month and year.
        /// </summary>
        /// <param name="month">Month (1–12).</param>
        /// <param name="year">Year (e.g., 2025).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Calendar with daily attendance statuses.</description></item>
        /// <item><description><c>401 Unauthorized</c> → If user is not logged in.</description></item>
        /// </list>
        /// </returns>
        [HttpGet("calendar")]
        [ProducesResponseType(typeof(AttendanceCalendarDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AttendanceCalendarDto>> GetMyCalendar(
            [FromQuery] int month,
            [FromQuery] int year,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (uid <= 0) throw new UnauthorizedAccessException("Invalid user token.");

            var result = await _svc.GetCalendarAsync(uid, year, month, ct);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the current user’s assigned work schedule (shift, week schedule, timings).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> → Work schedule for logged-in user.</description></item>
        /// <item><description><c>401 Unauthorized</c> → If user is not logged in.</description></item>
        /// </list>
        /// </returns>
        [HttpGet("my/work-schedule")]
        [ProducesResponseType(typeof(WorkScheduleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<WorkScheduleDto>> GetMyWorkSchedule(CancellationToken ct)
        {
            var uid = _me.UserIdInt();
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
        /// <response code="500">Returned when an internal server error occurs.</response>
        [HttpGet("calendar-roster")]
        [ProducesResponseType(typeof(List<CalendarRosterDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CalendarRosterDto>>> GetCalendarRoster(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct)
        {
            var uid = _me.UserIdInt();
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
        /// <param name="fromDate">Start date for the report (inclusive).</param>
        /// <param name="toDate">End date for the report (inclusive).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        ///   <item><description><c>200 OK</c> → Returns list of late/early attendance records.</description></item>
        ///   <item><description><c>403 Forbidden</c> → If user lacks permission.</description></item>
        /// </list>
        /// </returns>
        [HttpGet("late-early-report")]
        [ProducesResponseType(typeof(PagedResult<LateEarlyReportDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PagedResult<LateEarlyReportDto>>> GetLateEarlyReport(
            [FromQuery] DateOnly fromDate,
            [FromQuery] DateOnly toDate,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 25,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ManageHr, ct);
            if (!canViewAll)
                throw new SecurityException("You do not have permission to view late/early report.");

            var result = await _svc.GetLateEarlyReportAsync(fromDate, toDate, _me, ct, page, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// Exports attendance data in multiple formats (XLS, XLSX, CSV, or PDF) 
        /// based on the selected report type.
        /// </summary>
        /// <remarks>
        /// This API allows exporting three types of attendance reports:
        /// <br/><br/>
        /// <b>Supported Report Types:</b>
        /// <br/>• <b>list</b> – Capture Attendance Report (daily attendance records)
        /// <br/>• <b>summary</b> – Monthly Attendance Summary Report (aggregated by employee)
        /// <br/>• <b>lateearly</b> – Late/Early Attendance Report (check-in/out deviations)
        /// <br/><br/>
        /// <b>Supported File Formats:</b>
        /// <br/>• XLS, XLSX, CSV, PDF
        /// <br/><br/>
        /// <b>Permission Rules:</b>
        /// <br/>• Users with <c>UserManagement.ManageHr</c> can export all data in their company/branch.
        /// <br/>• Users with <c>UserManagement.ViewOwn</c> can export only their own records.
        /// <br/><br/>
        /// <b>Example API Calls:</b>
        /// <br/>• GET /api/attendance/export?type=list&amp;format=pdf
        /// <br/>• GET /api/attendance/export?type=summary&amp;format=xlsx&amp;departmentId=3
        /// <br/>• GET /api/attendance/export?type=lateearly&amp;fromDate=2025-10-01&amp;toDate=2025-10-31&amp;format=csv
        /// </remarks>
        /// <param name="type">
        /// Report type to export. Allowed values: <c>list</c>, <c>summary</c>, <c>lateearly</c>. 
        /// Default is <c>list</c>.
        /// </param>
        /// <param name="format">
        /// File format for the export. Allowed values: <c>xls</c>, <c>xlsx</c>, <c>csv</c>, <c>pdf</c>. 
        /// Default is <c>xlsx</c>.
        /// </param>
        /// <param name="fromDate">
        /// Start date filter (required only for <c>lateearly</c> reports).
        /// </param>
        /// <param name="toDate">
        /// End date filter (required only for <c>lateearly</c> reports).
        /// </param>
        /// <param name="req">
        /// Filter options for user, department, division, employee code, and search text.
        /// Used for <c>list</c> and <c>summary</c> reports.
        /// </param>
        /// <param name="ct">Cancellation token for asynchronous operation.</param>
        /// <returns>
        /// Returns a downloadable file (<see cref="FileContentResult"/>) containing the requested report data.
        /// </returns>
        /// <response code="200">Successfully returns the exported file for download.</response>
        /// <response code="400">Invalid parameters or missing required fields.</response>
        /// <response code="401">User is not authenticated.</response>
        /// <response code="403">User lacks permission to export attendance data.</response>
        [HttpGet("export")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ExportAttendanceData(
        [FromQuery] string type,
        [FromQuery] string format,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] AttendanceSummaryRequestDto req,
        CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ManageHr, ct);
            var canViewOwn = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ViewOwn, ct);

            if (!canViewAll && !canViewOwn)
                throw new SecurityException("You do not have permission to export attendance.");

            format = format?.ToLowerInvariant() ?? "xlsx";
            type = type?.ToLowerInvariant() ?? "list";

            byte[] fileBytes;
            string mimeType, fileExt, fileName;

            switch (type)
            {
                case "list":
                    var listReq = new AttendanceListRequestDto(
                        1, int.MaxValue, req.UserId, req.DepartmentId, req.DivisionId,
                        req.FromDate, req.ToDate, req.EmployeeCode, req.SearchText
                    );
                    var listData = await _svc.GetAttendanceListAsync(listReq, _me, ct, canViewAll, canViewOwn);
                    fileBytes = await _svc.GenerateExportFileAsync(listData.Items, format, type, ct);
                    break;

                case "summary":
                    var summaryData = await _svc.GetSummaryAsync(req with { Page = 1, PageSize = int.MaxValue }, _me, ct, canViewAll, canViewOwn);
                    fileBytes = await _svc.GenerateExportFileAsync(summaryData.Items, format, type, ct);
                    break;

                case "lateearly":
                    if (!fromDate.HasValue || !toDate.HasValue)
                        return BadRequest("FromDate and ToDate are required for late/early report.");
                    var lateEarlyData = await _svc.GetLateEarlyReportAsync(fromDate.Value, toDate.Value, _me, ct, 1,int.MaxValue);
                    fileBytes = await _svc.GenerateExportFileAsync(lateEarlyData.Items, format, type, ct);
                    break;

                default:
                    return BadRequest("Invalid type. Allowed values: list, summary, lateearly.");
            }

            fileExt = format == "csv" ? "csv" :
                      format == "pdf" ? "pdf" :
                      format == "xls" ? "xls" : "xlsx";

            mimeType = format switch
            {
                "csv" => "text/csv",
                "pdf" => "application/pdf",
                "xls" => "application/vnd.ms-excel",
                _ => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            };

            fileName = $"{type}_export_{DateTime.UtcNow:yyyyMMddHHmm}.{fileExt}";

            return File(fileBytes, mimeType, fileName);
        }

    }
}
