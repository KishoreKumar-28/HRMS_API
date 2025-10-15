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
        [ProducesResponseType(typeof(List<LateEarlyReportDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<LateEarlyReportDto>>> GetLateEarlyReport(
            [FromQuery] DateOnly fromDate,
            [FromQuery] DateOnly toDate,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.UserManagement.ManageHr, ct);
            if (!canViewAll)
                throw new SecurityException("You do not have permission to view late/early report.");

            var result = await _svc.GetLateEarlyReportAsync(fromDate, toDate, _me, ct);
            return Ok(result);
        }
        /// <summary>
        /// Exports attendance data in multiple formats (XLS, XLSX, CSV, or PDF) based on the selected report type.
        /// </summary>
        /// <remarks>
        /// This endpoint allows exporting attendance-related data (List, Summary, or Late/Early Report)
        /// with optional filters such as date range, department, division, employee code, and search text.
        ///
        /// <para><b>Supported Export Types:</b></para>
        /// <list type="bullet">
        ///   <item><description><b>list</b> – Capture Attendance Report (daily records of employees)</description></item>
        ///   <item><description><b>summary</b> – Monthly Attendance Summary Report (aggregated by user)</description></item>
        ///   <item><description><b>lateearly</b> – Late/Early Attendance Report (check-in/out deviations)</description></item>
        /// </list>
        ///
        /// <para><b>Supported File Formats:</b></para>
        /// <list type="bullet">
        ///   <item><description>XLS</description></item>
        ///   <item><description>XLSX</description></item>
        ///   <item><description>CSV</description></item>
        ///   <item><description>PDF</description></item>
        /// </list>
        ///
        /// <para>
        /// The exported file is dynamically generated with the latest data based on user permissions:
        /// </para>
        /// <list type="bullet">
        ///   <item><description>Users with <c>ManageHr</c> permission can export all records in their company/branch.</description></item>
        ///   <item><description>Users with <c>ViewOwn</c> permission can export only their own attendance records.</description></item>
        /// </list>
        ///
        /// <para><b>Example API Calls:</b></para>
        /// <list type="number">
        ///   <item><description><c>GET /api/attendance/export?type=list&format=pdf</c></description></item>
        ///   <item><description><c>GET /api/attendance/export?type=summary&format=xlsx&departmentId=3</c></description></item>
        ///   <item><description><c>GET /api/attendance/export?type=lateearly&fromDate=2025-10-01&toDate=2025-10-31&format=csv</c></description></item>
        /// </list>
        /// </remarks>
        /// <param name="type">
        /// The type of attendance report to export.  
        /// Valid values: <c>list</c>, <c>summary</c>, <c>lateearly</c>.  
        /// Default is <c>list</c>.
        /// </param>
        /// <param name="format">
        /// The desired output file format.  
        /// Valid values: <c>xls</c>, <c>xlsx</c>, <c>csv</c>, <c>pdf</c>.  
        /// Default is <c>xlsx</c>.
        /// </param>
        /// <param name="fromDate">
        /// Optional start date filter.  
        /// Required only for <c>lateearly</c> reports.
        /// </param>
        /// <param name="toDate">
        /// Optional end date filter.  
        /// Required only for <c>lateearly</c> reports.
        /// </param>
        /// <param name="req">
        /// Additional filter options including user, department, division, employee code, and search text.
        /// Used for both <c>list</c> and <c>summary</c> reports.
        /// </param>
        /// <param name="ct">Cancellation token for asynchronous operation.</param>
        /// <returns>
        /// Returns a downloadable <see cref="FileContentResult"/> containing the exported attendance data file
        /// in the requested format.
        ///
        /// <para>On success: HTTP 200 with file download.</para>
        /// <para>On missing permissions: HTTP 401 or 403.</para>
        /// <para>On invalid request parameters: HTTP 400.</para>
        /// </returns>
        /// <response code="200">Returns the exported file as <c>FileContentResult</c>.</response>
        /// <response code="400">Returned when the request type or parameters are invalid.</response>
        /// <response code="401">Returned when the user is not authenticated.</response>
        /// <response code="403">Returned when the user lacks permission to export data.</response>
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
                    var lateEarlyData = await _svc.GetLateEarlyReportAsync(fromDate.Value, toDate.Value, _me, ct);
                    fileBytes = await _svc.GenerateExportFileAsync(lateEarlyData, format, type, ct);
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
