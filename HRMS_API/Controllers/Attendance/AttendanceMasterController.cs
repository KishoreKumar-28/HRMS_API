using System.Text.RegularExpressions;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller for managing attendance-related master data such as status, punch types, punch modes, device types, and regularization types.
    /// </summary>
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
        private readonly IAttendanceDeviceService _adevice;
        private readonly CurrentUserAccessor _me;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttendanceMasterController"/> class.
        /// </summary>
        /// <param name="status">Service for managing status data.</param>
        /// <param name="ptype">Service for managing punch type data.</param>
        /// <param name="pmode">Service for managing punch mode data.</param>
        /// <param name="dtype">Service for managing device type data.</param>
        /// <param name="rtype">Service for managing regularization type data.</param>
        /// <param name="me">Accessor for the current user.</param>
        public AttendanceMasterController(
            IStatusService status,
            IPunchTypeService ptype,
            IPunchModeService pmode,
            IDeviceTypeService dtype,
            IRegTypeService rtype,
            IAttendanceDeviceService adevice,
            CurrentUserAccessor me)
        {
            _status = status; _ptype = ptype; _pmode = pmode; _dtype = dtype; _rtype = rtype; _adevice = adevice; _me = me;
        }

        // ---------------- STATUS ----------------
        [AllowAnonymous]
        [HttpGet("status")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> StatusGetOrList(int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            AppLogger.Info($"[Controller] StatusGetOrList called | Id={id} IsActive={isActive} Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _status.GetAsync(id.Value, ct);
                if (dto is null) AppLogger.Warn($"[Controller] Status {id} not found.");
                return dto is null ? NotFound() : Ok(dto);
            }

            return Ok(await _status.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        [HttpPost("status")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> StatusCreate([FromBody] StatusCreateDto dto, CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateStatusCreate(dto);
            var reason = "create status";

            AppLogger.Info($"[Controller] Creating Status {dto.StatusCode} by User={uid}");

            return Ok(await _status.CreateAsync(dto, uid, reason, ct));
        }

        [HttpPut("status/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> StatusUpdate(int id, [FromBody] StatusUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            ValidateStatusUpdate(dto);
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Updating Status {id} by User={uid}, Reason={r}");

            return Ok(await _status.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("status/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> StatusActivate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Activating Status {id}, Active={active}, User={uid}");

            await _status.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("status/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> StatusDelete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting Status {id}, User={uid}, Reason={r}");

            await _status.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ---------------- PUNCH TYPES ----------------
        [AllowAnonymous]
        [HttpGet("punch-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> PunchTypeGetOrList(int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            AppLogger.Info($"[Controller] PunchTypeGetOrList called | Id={id}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _ptype.GetAsync(id.Value, ct);
                if (dto is null) AppLogger.Warn($"[Controller] PunchType {id} not found.");
                return dto is null ? NotFound() : Ok(dto);
            }
            return Ok(await _ptype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        [HttpPost("punch-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchTypeCreate([FromBody] PunchTypeCreateDto dto, CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCode(dto.PunchTypeCode, 20, nameof(dto.PunchTypeCode));
            if (string.IsNullOrWhiteSpace(dto.PunchTypeName)) return BadRequest("PunchTypeName is required.");
            var reason = "create punch-type";

            AppLogger.Info($"[Controller] Creating PunchType {dto.PunchTypeCode} by User={uid}");

            return Ok(await _ptype.CreateAsync(dto, uid, reason, ct));
        }

        [HttpPut("punch-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchTypeUpdate(int id, [FromBody] PunchTypeUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.PunchTypeName)) return BadRequest("PunchTypeName is required.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Updating PunchType {id} by User={uid}, Reason={r}");

            return Ok(await _ptype.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("punch-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchTypeActivate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Activating PunchType {id}, Active={active}, User={uid}");

            await _ptype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("punch-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchTypeDelete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting PunchType {id}, User={uid}, Reason={r}");

            await _ptype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ---------------- PUNCH MODES ----------------
        [AllowAnonymous]
        [HttpGet("punch-modes")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> PunchModeGetOrList(int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            AppLogger.Info($"[Controller] PunchModeGetOrList called | Id={id}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _pmode.GetAsync(id.Value, ct);
                if (dto is null) AppLogger.Warn($"[Controller] PunchMode {id} not found.");
                return dto is null ? NotFound() : Ok(dto);
            }
            return Ok(await _pmode.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        [HttpPost("punch-modes")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchModeCreate([FromBody] PunchModeCreateDto dto, CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCode(dto.PunchModeCode, 30, nameof(dto.PunchModeCode));
            if (string.IsNullOrWhiteSpace(dto.PunchModeName)) return BadRequest("PunchModeName is required.");
            var reason = "create punch-mode";

            AppLogger.Info($"[Controller] Creating PunchMode {dto.PunchModeCode} by User={uid}");

            return Ok(await _pmode.CreateAsync(dto, uid, reason, ct));
        }

        [HttpPut("punch-modes/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchModeUpdate(int id, [FromBody] PunchModeUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.PunchModeName)) return BadRequest("PunchModeName is required.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Updating PunchMode {id} by User={uid}, Reason={r}");

            return Ok(await _pmode.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("punch-modes/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchModeActivate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Activating PunchMode {id}, Active={active}, User={uid}");

            await _pmode.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("punch-modes/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchModeDelete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting PunchMode {id}, User={uid}, Reason={r}");

            await _pmode.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ---------------- DEVICE TYPES ----------------
        [AllowAnonymous]
        [HttpGet("device-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> DeviceTypeGetOrList(int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            AppLogger.Info($"[Controller] DeviceTypeGetOrList called | Id={id}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _dtype.GetAsync(id.Value, ct);
                if (dto is null) AppLogger.Warn($"[Controller] DeviceType {id} not found.");
                return dto is null ? NotFound() : Ok(dto);
            }
            return Ok(await _dtype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        [HttpPost("device-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceTypeCreate([FromBody] DeviceTypeCreateDto dto, CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCode(dto.DeviceTypeCode, 30, nameof(dto.DeviceTypeCode));
            if (string.IsNullOrWhiteSpace(dto.DeviceTypeName)) return BadRequest("DeviceTypeName is required.");
            var reason = "create device-type";

            AppLogger.Info($"[Controller] Creating DeviceType {dto.DeviceTypeCode} by User={uid}");

            return Ok(await _dtype.CreateAsync(dto, uid, reason, ct));
        }

        [HttpPut("device-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceTypeUpdate(int id, [FromBody] DeviceTypeUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.DeviceTypeName)) return BadRequest("DeviceTypeName is required.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Updating DeviceType {id} by User={uid}, Reason={r}");

            return Ok(await _dtype.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("device-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceTypeActivate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Activating DeviceType {id}, Active={active}, User={uid}");

            await _dtype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("device-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceTypeDelete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting DeviceType {id}, User={uid}, Reason={r}");

            await _dtype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ---------------- REGULARIZATION TYPES ----------------
        [AllowAnonymous]
        [HttpGet("regularization-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> RegTypeGetOrList(int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            AppLogger.Info($"[Controller] RegTypeGetOrList called | Id={id}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _rtype.GetAsync(id.Value, ct);
                if (dto is null) AppLogger.Warn($"[Controller] RegType {id} not found.");
                return dto is null ? NotFound() : Ok(dto);
            }
            return Ok(await _rtype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        [HttpPost("regularization-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> RegTypeCreate([FromBody] RegTypeCreateDto dto, CancellationToken ct)
        {
            RequireUserId(out var uid);
            ValidateCode(dto.RegularizationTypeCode, 40, nameof(dto.RegularizationTypeCode));
            if (string.IsNullOrWhiteSpace(dto.RegularizationTypeName)) return BadRequest("RegularizationTypeName is required.");
            var reason = "create regularization-type";

            AppLogger.Info($"[Controller] Creating RegType {dto.RegularizationTypeCode} by User={uid}");

            return Ok(await _rtype.CreateAsync(dto, uid, reason, ct));
        }

        [HttpPut("regularization-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> RegTypeUpdate(int id, [FromBody] RegTypeUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.RegularizationTypeName)) return BadRequest("RegularizationTypeName is required.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Updating RegType {id} by User={uid}, Reason={r}");

            return Ok(await _rtype.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("regularization-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> RegTypeActivate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Info($"[Controller] Activating RegType {id}, Active={active}, User={uid}");

            await _rtype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("regularization-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> RegTypeDelete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting RegType {id}, User={uid}, Reason={r}");

            await _rtype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // ---------------- ATTENDANCE DEVICES ----------------
        [AllowAnonymous]
        [HttpGet("devices")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> DeviceGetOrList(int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
        {
            if (id.HasValue && id.Value > 0)
            {
                var dto = await _adevice.GetAsync(id.Value, ct);
                return dto is null ? NotFound() : Ok(dto);
            }
            return Ok(await _adevice.ListAsync(isActive, q, ct));
        }

        [HttpPost("devices")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceCreate([FromBody] AttendanceDeviceCreateDto dto, CancellationToken ct)
        {
            RequireUserId(out var uid);
            var reason = "create device";
            return Ok(await _adevice.CreateAsync(dto, uid, reason, ct));
        }

        [HttpPut("devices/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceUpdate(int id, [FromBody] AttendanceDeviceUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            return Ok(await _adevice.UpdateAsync(id, dto, uid, r, ct));
        }

        [HttpPost("devices/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceActivate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _adevice.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        [HttpDelete("devices/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceDelete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            RequireUserId(out var uid);
            var r = RequireReason(reason);
            await _adevice.DeleteAsync(id, uid, r, ct);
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
