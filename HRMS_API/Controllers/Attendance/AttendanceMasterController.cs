using System.Text.RegularExpressions;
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
    [Route("api/attendance/masters")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public class AttendanceMasterController : ControllerBase
    {
        private readonly IStatusService _status;
        private readonly IPunchTypeService _ptype;
        private readonly IPunchModeService _pmode;
        private readonly IDeviceTypeService _dtype;
        private readonly IRegTypeService _rtype;
        private readonly CurrentUserAccessor _me;

        public AttendanceMasterController(
            IStatusService status,
            IPunchTypeService ptype,
            IPunchModeService pmode,
            IDeviceTypeService dtype,
            IRegTypeService rtype,
            CurrentUserAccessor me)
        {
            _status = status; _ptype = ptype; _pmode = pmode; _dtype = dtype; _rtype = rtype; _me = me;
        }

        // ===== Status =====
        [HttpGet("status")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> StatusList([FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
            => Ok(await _status.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));

        [HttpGet("status/{id:int}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> StatusGet(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            var dto = await _status.GetAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost("status")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> StatusCreate(
            [FromBody] StatusCreateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateStatusCreate(dto);
            var r = RequireReason(reason);
            return Ok(await _status.CreateAsync(dto, uid, r, ct));
        }

        [HttpPut("status/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> StatusUpdate(
            int id,
            [FromBody] StatusUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            ValidateStatusUpdate(dto);
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            return Ok(await _status.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("status/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> StatusActivate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _status.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("status/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> StatusDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _status.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ===== PunchType =====
        [HttpGet("punch-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> PunchTypeList([FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
            => Ok(await _ptype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));

        [HttpGet("punch-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> PunchTypeGet(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            var dto = await _ptype.GetAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost("punch-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchTypeCreate(
            [FromBody] PunchTypeCreateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCode(dto.PunchTypeCode, 20, nameof(dto.PunchTypeCode));
            if (string.IsNullOrWhiteSpace(dto.PunchTypeName)) return BadRequest("PunchTypeName is required.");
            var r = RequireReason(reason);
            return Ok(await _ptype.CreateAsync(dto, uid, r, ct));
        }

        [HttpPut("punch-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchTypeUpdate(
            int id,
            [FromBody] PunchTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.PunchTypeName)) return BadRequest("PunchTypeName is required.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            return Ok(await _ptype.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("punch-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchTypeActivate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _ptype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("punch-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchTypeDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _ptype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ===== PunchMode =====
        [HttpGet("punch-modes")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> PunchModeList([FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
            => Ok(await _pmode.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));

        [HttpGet("punch-modes/{id:int}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> PunchModeGet(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            var dto = await _pmode.GetAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost("punch-modes")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchModeCreate(
            [FromBody] PunchModeCreateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCode(dto.PunchModeCode, 30, nameof(dto.PunchModeCode));
            if (string.IsNullOrWhiteSpace(dto.PunchModeName)) return BadRequest("PunchModeName is required.");
            var r = RequireReason(reason);
            return Ok(await _pmode.CreateAsync(dto, uid, r, ct));
        }

        [HttpPut("punch-modes/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchModeUpdate(
            int id,
            [FromBody] PunchModeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.PunchModeName)) return BadRequest("PunchModeName is required.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            return Ok(await _pmode.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("punch-modes/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchModeActivate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _pmode.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("punch-modes/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchModeDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _pmode.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ===== DeviceType =====
        [HttpGet("device-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> DeviceTypeList([FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
            => Ok(await _dtype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));

        [HttpGet("device-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> DeviceTypeGet(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            var dto = await _dtype.GetAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost("device-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceTypeCreate(
            [FromBody] DeviceTypeCreateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCode(dto.DeviceTypeCode, 30, nameof(dto.DeviceTypeCode));
            if (string.IsNullOrWhiteSpace(dto.DeviceTypeName)) return BadRequest("DeviceTypeName is required.");
            var r = RequireReason(reason);
            return Ok(await _dtype.CreateAsync(dto, uid, r, ct));
        }

        [HttpPut("device-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceTypeUpdate(
            int id,
            [FromBody] DeviceTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.DeviceTypeName)) return BadRequest("DeviceTypeName is required.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            return Ok(await _dtype.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("device-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceTypeActivate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _dtype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("device-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceTypeDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _dtype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ===== RegularizationType =====
        [HttpGet("regularization-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> RegTypeList([FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
            => Ok(await _rtype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));

        [HttpGet("regularization-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> RegTypeGet(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            var dto = await _rtype.GetAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost("regularization-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> RegTypeCreate(
            [FromBody] RegTypeCreateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCode(dto.RegularizationTypeCode, 40, nameof(dto.RegularizationTypeCode));
            if (string.IsNullOrWhiteSpace(dto.RegularizationTypeName)) return BadRequest("RegularizationTypeName is required.");
            var r = RequireReason(reason);
            return Ok(await _rtype.CreateAsync(dto, uid, r, ct));
        }

        [HttpPut("regularization-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> RegTypeUpdate(
            int id,
            [FromBody] RegTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.RegularizationTypeName)) return BadRequest("RegularizationTypeName is required.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            return Ok(await _rtype.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("regularization-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> RegTypeActivate(
            int id, [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _rtype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("regularization-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> RegTypeDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _rtype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // --- helpers ---
        private static void ValidateStatusCreate(StatusCreateDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            ValidateCode(dto.StatusCode, 30, nameof(dto.StatusCode));
            if (string.IsNullOrWhiteSpace(dto.StatusName)) throw new ArgumentException("StatusName is required.");
        }
        private static void ValidateStatusUpdate(StatusUpdateDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            if (string.IsNullOrWhiteSpace(dto.StatusName)) throw new ArgumentException("StatusName is required.");
        }
        private static void ValidateCode(string? code, int maxLen, string field)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException($"{field} is required.");
            if (code.Length > maxLen) throw new ArgumentException($"{field} max length is {maxLen}.");
            if (!Regex.IsMatch(code, "^[A-Z0-9_-]+$"))
                throw new ArgumentException($"{field} must be UPPERCASE letters, digits, '_' or '-'.");
        }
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
    }
}
