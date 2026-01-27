using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net;
using System.Security;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>  
    /// Controller for handling <b>Attendance Punches</b> such as:  
    /// <list type="bullet">
    ///   <item><description>Check-in</description></item>
    ///   <item><description>Check-out</description></item>
    ///   <item><description>Break-in</description></item>
    ///   <item><description>Break-out</description></item>
    /// </list>
    /// 
    /// <para>
    /// <b>Permissions:</b>  
    /// - <c>attendance.punches.work</c> → required for work punches (check-in / check-out).  
    /// - <c>attendance.punches.break</c> → required for break punches (break-in / break-out).  
    /// - <c>attendance.punches.view</c> → required to view personal punch timeline.  
    /// </para>
    /// </summary>  
    [Authorize]
    [ApiController]
    [Route("api/attendance/punches")]
    public sealed class AttendancePunchesController : ControllerBase
    {
        private readonly IAttendancePunchService _svc;
        private readonly CurrentUserAccessor _me;

        /// <summary>  
        /// Initializes a new instance of the <see cref="AttendancePunchesController"/> class.  
        /// </summary>  
        /// <param name="svc">The attendance punch service.</param>  
        /// <param name="me">The current user accessor.</param>  
        public AttendancePunchesController(
            IAttendancePunchService svc,
            CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>  
        /// Submits a <b>Check-In Punch</b> for the current user.  
        /// </summary>  
        /// <param name="dto">The punch request DTO containing location, coordinates, IP, and notes.</param>  
        /// <param name="ct">Cancellation token.</param>  
        /// <returns>The created punch entry.</returns>  
        /// <response code="200">Punch recorded successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">If the user does not have <c>attendance.punches.work</c> permission.</response>
        [HttpPost("check-in")]
        public async Task<IActionResult> CheckIn([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            await _me.EnsureWebPunchAllowedAsync(ct);
            var uid = RequireUserId();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.PunchesWork, ct))
                throw new SecurityException("You do not have permission to check-in.");

            dto = NormalizeAndValidate(dto);
            AppLogger.Info($"[Punch] CheckIn requested | User={uid} Location={dto.LocationId}");
            return Ok(await _svc.CheckInAsync(uid, dto, ct));
        }

        /// <summary>  
        /// Submits a <b>Break-Out Punch</b> for the current user.  
        /// </summary>  
        [HttpPost("break-out")]
        public async Task<IActionResult> BreakOut([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            await _me.EnsureWebPunchAllowedAsync(ct);
            var uid = RequireUserId();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.PunchesBreak, ct))
                throw new SecurityException("You do not have permission to break-out.");

            dto = NormalizeAndValidate(dto);
            AppLogger.Info($"[Punch] BreakOut requested | User={uid} Location={dto.LocationId}");
            return Ok(await _svc.BreakOutAsync(uid, dto, ct));
        }

        /// <summary>  
        /// Submits a <b>Break-In Punch</b> for the current user.  
        /// </summary>  
        [HttpPost("break-in")]
        public async Task<IActionResult> BreakIn([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            await _me.EnsureWebPunchAllowedAsync(ct);
            var uid = RequireUserId();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.PunchesBreak, ct))
                throw new SecurityException("You do not have permission to break-in.");

            dto = NormalizeAndValidate(dto);
            AppLogger.Info($"[Punch] BreakIn requested | User={uid} Location={dto.LocationId}");
            return Ok(await _svc.BreakInAsync(uid, dto, ct));
        }

        /// <summary>  
        /// Submits a <b>Check-Out Punch</b> for the current user.  
        /// </summary>  
        [HttpPost("check-out")]
        public async Task<IActionResult> CheckOut([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            await _me.EnsureWebPunchAllowedAsync(ct);
            var uid = RequireUserId();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.PunchesWork, ct))
                throw new SecurityException("You do not have permission to check-out.");

            dto = NormalizeAndValidate(dto);
            AppLogger.Info($"[Punch] CheckOut requested | User={uid} Location={dto.LocationId}");
            return Ok(await _svc.CheckOutAsync(uid, dto, ct));
        }

        /// <summary>  
        /// Retrieves the <b>punch timeline</b> for the current user on a specific date.  
        /// </summary>  
        /// <param name="date">The date for which the timeline is requested (defaults to today if null).</param>  
        /// <param name="ct">Cancellation token.</param>  
        /// <returns>The list of punches for the given date.</returns>  
        /// <response code="200">Returns the punch timeline for the user.</response>
        /// <response code="403">If the user does not have <c>attendance.punches.view</c> permission.</response>
        [HttpGet("me/timeline")]
        public async Task<IActionResult> MyTimeline([FromQuery] DateOnly? date, CancellationToken ct)
        {
            var uid = RequireUserId();

            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.PunchesView, ct))
                throw new SecurityException("You do not have permission to view punch timeline.");

            var d = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
            AppLogger.Info($"[Punch] Timeline requested | User={uid} Date={d}");
            var res = await _svc.GetMyDayTimelineAsync(uid, d, ct);
            return Ok(res);
        }

        /// <summary>  
        /// Retrieves the <b>live work summary</b> for the current user on a specific date.  
        /// </summary>  
        /// <param name="date">The date for which the live summary is requested (defaults to today if null).</param>  
        /// <param name="ct">Cancellation token.</param>  
        /// <returns>The live work summary for the user on the given date.</returns>  
        /// <response code="200">Returns the live work summary for the user.</response>
        /// <response code="403">If the user does not have <c>attendance.punches.view</c> permission.</response>
        [HttpGet("me/live-summary")]
        public async Task<IActionResult> MyLiveWorkSummary(
            [FromQuery] DateOnly? date,
            CancellationToken ct)
        {
            var uid = RequireUserId();
            var d = date ?? DateOnly.FromDateTime(DateTime.Now);

            AppLogger.Info($"[LiveSummary] Requested | User={uid} Date={d}");

            var result = await _svc.GetMyLiveWorkSummaryAsync(uid, d, ct);
            return Ok(result);
        }


        // --- helpers ---  
        private int RequireUserId()
        {
            if (_me.User == null || string.IsNullOrWhiteSpace(_me.UserId))
                throw new UnauthorizedAccessException("Invalid or expired user token.");
            if (!int.TryParse(_me.UserId, out var uid) || uid <= 0)
                throw new UnauthorizedAccessException("Invalid user id in token.");
            return uid;
        }

        private PunchRequestDto NormalizeAndValidate(PunchRequestDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");

            if (dto.LocationId is not null && dto.LocationId <= 0)
                throw new ArgumentException("LocationId must be greater than zero when provided.");

            var latProvided = dto.Latitude is not null;
            var lonProvided = dto.Longitude is not null;
            if (latProvided ^ lonProvided)
                throw new ArgumentException("Provide both Latitude and Longitude together, or neither.");

            if (latProvided && (dto.Latitude < -90m || dto.Latitude > 90m))
                throw new ArgumentException("Latitude must be between -90 and 90.");

            if (lonProvided && (dto.Longitude < -180m || dto.Longitude > 180m))
                throw new ArgumentException("Longitude must be between -180 and 180.");

            if (!string.IsNullOrWhiteSpace(dto.IpAddress) && !IPAddress.TryParse(dto.IpAddress, out _))
                throw new ArgumentException("IpAddress is invalid.");

            if (!string.IsNullOrWhiteSpace(dto.Notes) && dto.Notes.Length > 500)
                throw new ArgumentException("Notes max length is 500.");

            var ip = dto.IpAddress;
            if (string.IsNullOrWhiteSpace(ip))
                ip = HttpContext?.Connection?.RemoteIpAddress?.ToString();

            return dto with { IpAddress = string.IsNullOrWhiteSpace(ip) ? null : ip };
        }
    }
}
