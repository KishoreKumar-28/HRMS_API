using System;
using System.Security;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>  
    /// Controller for managing <b>Attendance Locations</b>.  
    /// Provides endpoints for retrieving, creating, updating, activating, and deleting attendance locations.  
    /// Each endpoint validates that the current user has the required <b>permission</b>.  
    /// </summary> 
    [ApiController]
    [Route("api/attendance/locations")]
    //[EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AttendanceLocationsController : ControllerBase
    {
        private readonly IAttendanceLocationService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>  
        /// Initializes a new instance of the <see cref="AttendanceLocationsController"/> class.  
        /// </summary>  
        /// <param name="svc">The service for managing attendance locations.</param>  
        /// <param name="me">The accessor for the current user.</param>  
        /// <param name="permissions">The permissions configuration.</param>  
        public AttendanceLocationsController(
            IAttendanceLocationService svc,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>  
        /// Retrieves a specific attendance location by ID or lists all attendance locations based on filters.  
        /// </summary>  
        /// <param name="id">The ID of the attendance location to retrieve. If null, all locations are listed.</param>  
        /// <param name="isActive">Filter to include only active or inactive locations. If null, no filter is applied.</param>  
        /// <param name="q">A query string to filter locations by name or other criteria. If null or empty, no filter is applied.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>An <see cref="IActionResult"/> containing the requested location or a list of locations.</returns>  
        /// <response code="200">Returns the requested location or list of locations.</response>
        /// <response code="403">If the user does not have <c>attendance.masters.view</c> permission.</response>
        /// <response code="404">If a requested location by ID is not found.</response>
        [HttpGet]
        //[EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> GetOrList([FromQuery] int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view attendance locations.");

            AppLogger.Info($"[Controller] GetOrList called. Id={id}, IsActive={isActive}, Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _svc.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Controller] Location {id} not found.");
                    return NotFound();
                }
                return Ok(dto);
            }

            return Ok(await _svc.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        /// <summary>  
        /// Creates a new attendance location.  
        /// </summary>  
        /// <param name="dto">The data transfer object containing the details of the location to create.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>The newly created attendance location.</returns>  
        /// <response code="200">Location successfully created.</response>
        /// <response code="400">If the request body is invalid.</response>
        /// <response code="403">If the user does not have <c>attendance.masters.manage</c> permission.</response>
        [HttpPost]
        //[EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> Create([FromBody] LocationCreateDto dto, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to create attendance locations.");

            RequireUserId(out var uid);
            ValidateCreate(dto);
            var reason = "create location";

            AppLogger.Info($"[Controller] Creating location {dto.LocationName} by User={uid}");

            var result = await _svc.CreateAsync(dto, uid, reason, ct);
            return Ok(result);
        }

        /// <summary>  
        /// Updates an existing attendance location.  
        /// </summary>  
        /// <param name="id">The ID of the attendance location to update. Must be greater than zero.</param>  
        /// <param name="dto">The data transfer object containing the updated details of the location.</param>  
        /// <param name="reason">The reason for the update, provided in the "X-Reason" header.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>The updated attendance location.</returns>  
        /// <response code="200">Location successfully updated.</response>
        /// <response code="400">If the request body or ID is invalid.</response>
        /// <response code="403">If the user does not have <c>attendance.masters.manage</c> permission.</response>
        [HttpPut("{id:int}")]
        //[EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> Update(int id, [FromBody] LocationUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to update attendance locations.");

            if (id <= 0) return BadRequest("id must be greater than zero.");
            ValidateUpdate(dto);
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Updating location {id} by User={uid}, Reason={r}");

            return Ok(await _svc.UpdateAsync(id, dto, uid, r, ct));
        }

        /// <summary>  
        /// Activates or deactivates an attendance location.  
        /// </summary>  
        /// <param name="id">The ID of the attendance location to activate or deactivate. Must be greater than zero.</param>  
        /// <param name="active">A boolean indicating whether to activate (true) or deactivate (false) the location.</param>  
        /// <param name="reason">The reason for the change, provided in the "X-Reason" header.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>NoContent if successful.</returns>  
        /// <response code="204">Location successfully activated/deactivated.</response>
        /// <response code="400">If the request is invalid.</response>
        /// <response code="403">If the user does not have <c>attendance.masters.manage</c> permission.</response>
        [HttpPost("{id:int}/activate")]
        //[EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> Activate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to activate/deactivate attendance locations.");

            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Activating Location={id}, Active={active}, By User={uid}");

            await _svc.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>  
        /// Deletes an attendance location by its ID.  
        /// </summary>  
        /// <param name="id">The ID of the attendance location to delete. Must be greater than zero.</param>  
        /// <param name="reason">The reason for the deletion, provided in the "X-Reason" header.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>NoContent if successful.</returns>  
        /// <response code="204">Location successfully deleted.</response>
        /// <response code="400">If the request is invalid.</response>
        /// <response code="403">If the user does not have <c>attendance.masters.manage</c> permission.</response>
        [HttpDelete("{id:int}")]
        //[EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> Delete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(userId, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to delete attendance locations.");

            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting Location={id}, By User={uid}, Reason={r}");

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
