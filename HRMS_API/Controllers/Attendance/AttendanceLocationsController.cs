using System;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.RateLimiting; // PolicyNames
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HRMS_API.Controllers.Attendance
{
    [ApiController]
    [Authorize(Roles = "Super Admin,HR Manager")]
    [Route("api/attendance/locations")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AttendanceLocationsController : ControllerBase
    {
        private readonly IAttendanceLocationService _svc;
        private readonly CurrentUserAccessor _me;

        public AttendanceLocationsController(IAttendanceLocationService svc, CurrentUserAccessor me)
        { _svc = svc; _me = me; }

        [HttpGet]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> List([FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
            => Ok(await _svc.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));

        [HttpGet("{id:int}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> Get(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            var dto = await _svc.GetAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> Create(
            [FromBody] LocationCreateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCreate(dto);
            var r = RequireReason(reason);
            return Ok(await _svc.CreateAsync(dto, uid, r, ct));
        }

        [HttpPut("{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] LocationUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            ValidateUpdate(dto);
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            return Ok(await _svc.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> Activate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _svc.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> Delete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _svc.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // --- helpers ---
        private static string RequireReason(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                throw new ArgumentException("X-Reason header is required (min 3 chars).");
            return reason.Trim();
        }
        private void RequireUserId(out int userId)
        {
            if (_me.User == null || string.IsNullOrEmpty(_me.UserId))
                throw new UnauthorizedAccessException("Invalid or expired user token.");
            if (!int.TryParse(_me.UserId, out userId) || userId <= 0)
                throw new UnauthorizedAccessException("Invalid user id in token.");
        }

        private static void ValidateCreate(LocationCreateDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            if (string.IsNullOrWhiteSpace(dto.LocationName)) throw new ArgumentException("LocationName is required.");
            if (dto.LocationName.Length > 100) throw new ArgumentException("LocationName max length is 100.");

            if (dto.IsGeoFencingEnabled)
            {
                if (dto.Latitude is null || dto.Longitude is null)
                    throw new ArgumentException("Latitude/Longitude are required when geo-fencing is enabled.");

                var lat = dto.Latitude.Value;
                var lon = dto.Longitude.Value;

                if (lat < -90m || lat > 90m) throw new ArgumentException("Latitude must be between -90 and 90.");
                if (lon < -180m || lon > 180m) throw new ArgumentException("Longitude must be between -180 and 180.");
                if (dto.RadiusMeters <= 0) throw new ArgumentException("RadiusMeters must be greater than zero.");
            }
        }

        private static void ValidateUpdate(LocationUpdateDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            var createShape = new LocationCreateDto(
                dto.LocationName,
                dto.Latitude,
                dto.Longitude,
                dto.RadiusMeters,
                dto.IsGeoFencingEnabled,
                dto.IsActive
            );
            ValidateCreate(createShape);
        }
    }
}
