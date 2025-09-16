using System;
using System.Net;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>  
    /// Controller for handling attendance punches such as check-in, check-out, break-in, and break-out.  
    /// </summary>  
    [ApiController]
    [Authorize]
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
        public AttendancePunchesController(IAttendancePunchService svc, CurrentUserAccessor me)
        {
            _svc = svc; _me = me;
        }

        /// <summary>  
        /// Handles the check-in punch request.  
        /// </summary>  
        /// <param name="dto">The punch request data transfer object.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>  
        [HttpPost("check-in")]
        public async Task<IActionResult> CheckIn([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            var uid = RequireUserId();
            dto = NormalizeAndValidate(dto);
            AppLogger.Info($"CheckIn requested | User={uid} Location={dto.LocationId}");
            return Ok(await _svc.CheckInAsync(uid, dto, ct));
        }

        /// <summary>  
        /// Handles the break-out punch request.  
        /// </summary>  
        /// <param name="dto">The punch request data transfer object.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>  
        [HttpPost("break-out")]
        public async Task<IActionResult> BreakOut([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            var uid = RequireUserId();
            dto = NormalizeAndValidate(dto);
            AppLogger.Info($"BreakOut requested | User={uid} Location={dto.LocationId}");
            return Ok(await _svc.BreakOutAsync(uid, dto, ct));
        }

        /// <summary>  
        /// Handles the break-in punch request.  
        /// </summary>  
        /// <param name="dto">The punch request data transfer object.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>  
        [HttpPost("break-in")]
        public async Task<IActionResult> BreakIn([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            var uid = RequireUserId();
            dto = NormalizeAndValidate(dto);
            AppLogger.Info($"BreakIn requested | User={uid} Location={dto.LocationId}");
            return Ok(await _svc.BreakInAsync(uid, dto, ct));
        }

        /// <summary>  
        /// Handles the check-out punch request.  
        /// </summary>  
        /// <param name="dto">The punch request data transfer object.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>  
        [HttpPost("check-out")]
        public async Task<IActionResult> CheckOut([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            var uid = RequireUserId();
            dto = NormalizeAndValidate(dto);
            AppLogger.Info($"CheckOut requested | User={uid} Location={dto.LocationId}");
            return Ok(await _svc.CheckOutAsync(uid, dto, ct));
        }

        /// <summary>  
        /// Retrieves the timeline of punches for the current user on a specific date.  
        /// </summary>  
        /// <param name="date">The date for which the timeline is requested.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> containing the timeline data.</returns>  
        [HttpGet("me/timeline")]
        public async Task<IActionResult> MyTimeline([FromQuery] DateOnly? date, CancellationToken ct)
        {
            var uid = RequireUserId();
            var d = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
            AppLogger.Info($"Timeline requested | User={uid} Date={d}");
            var res = await _svc.GetMyDayTimelineAsync(uid, d, ct);
            return Ok(res);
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
