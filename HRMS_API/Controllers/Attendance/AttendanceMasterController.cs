using System;
using System.Security;
using System.Text.RegularExpressions;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller for managing <b>Attendance Master Data</b>, including:
    /// <list type="bullet">
    ///   <item><description>Status</description></item>
    ///   <item><description>Punch Types</description></item>
    ///   <item><description>Punch Modes</description></item>
    ///   <item><description>Device Types</description></item>
    ///   <item><description>Regularization Types</description></item>
    ///   <item><description>Attendance Devices</description></item>
    /// </list>
    ///
    /// <para>
    /// <b>Permissions (from configuration):</b><br/>
    /// - <c>Attendance.ViewMasters</c> → View any master records.<br/>
    /// - <c>Attendance.ManageMasters</c> → Create, update, activate/deactivate, and delete any master record.
    /// </para>
    /// </summary>
    [ApiController]
    [Route("api/attendance/masters")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AttendanceMasterController : ControllerBase
    {
        private readonly IAttendanceStatusService _status;
        private readonly IPunchTypeService _ptype;
        private readonly IPunchModeService _pmode;
        private readonly IDeviceTypeService _dtype;
        private readonly IRegTypeService _rtype;
        private readonly IAttendanceDeviceService _adevice;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttendanceMasterController"/> class.
        /// </summary>
        /// <param name="status">Service for managing statuses.</param>
        /// <param name="ptype">Service for managing punch types.</param>
        /// <param name="pmode">Service for managing punch modes.</param>
        /// <param name="dtype">Service for managing device types.</param>
        /// <param name="rtype">Service for managing regularization types.</param>
        /// <param name="adevice">Service for managing attendance devices.</param>
        /// <param name="me">Accessor for current user context.</param>
        /// <param name="permissions">Permission configuration (bound from appsettings).</param>
        public AttendanceMasterController(
            IAttendanceStatusService status,
            IPunchTypeService ptype,
            IPunchModeService pmode,
            IDeviceTypeService dtype,
            IRegTypeService rtype,
            IAttendanceDeviceService adevice,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _status = status;
            _ptype = ptype;
            _pmode = pmode;
            _dtype = dtype;
            _rtype = rtype;
            _adevice = adevice;
            _me = me;
            _permissions = permissions.Value;
        }

        // =====================================================================
        // STATUS
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Status</b> by ID or lists all statuses with optional filters.
        /// </summary>
        /// <param name="id">Status ID to fetch. If omitted, returns a list.</param>
        /// <param name="isActive">Filter by active/inactive; if null, returns all.</param>
        /// <param name="q">Optional search string (name/code).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Either a single status or a list of statuses.</returns>
        /// <response code="200">Status record(s) returned successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Status not found for the specified ID.</response>
        [HttpGet("status")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> StatusGetOrList(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            AppLogger.Info($"[Master:Status] Get/List | User={uid}, Id={id}, Active={isActive}, Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _status.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Master:Status] NotFound | Id={id}");
                    return NotFound();
                }
                return Ok(dto);
            }

            return Ok(await _status.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        /// <summary>
        /// Creates a new <b>Status</b>.
        /// </summary>
        /// <param name="dto">Status creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created status.</returns>
        /// <response code="200">Status created successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("status")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> StatusCreate([FromBody] StatusCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            ValidateStatusCreate(dto);
            AppLogger.Info($"[Master:Status] Create | User={uid}, Code={dto.StatusCode}");

            return Ok(await _status.CreateAsync(dto, uid, "create status", ct));
        }

        /// <summary>
        /// Updates an existing <b>Status</b>.
        /// </summary>
        /// <param name="id">Status ID (must be &gt; 0).</param>
        /// <param name="dto">Status update data.</param>
        /// <param name="reason">Audit reason passed in <c>X-Reason</c> header (min 3 chars).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated status.</returns>
        /// <response code="200">Status updated successfully.</response>
        /// <response code="400">Invalid ID or request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Status not found.</response>
        [HttpPut("status/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> StatusUpdate(
            int id,
            [FromBody] StatusUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            ValidateStatusUpdate(dto);
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:Status] Update | User={uid}, Id={id}, Reason={r}");
            return Ok(await _status.UpdateAsync(id, dto, uid, r, ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Status</b>.
        /// </summary>
        /// <param name="id">Status ID.</param>
        /// <param name="active">True to activate; false to deactivate.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Status activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("status/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> StatusActivate(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:Status] Activate | User={uid}, Id={id}, Active={active}, Reason={r}");
            await _status.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes a <b>Status</b>.
        /// </summary>
        /// <param name="id">Status ID.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Status deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Status not found.</response>
        [HttpDelete("status/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> StatusDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Warn($"[Master:Status] Delete | User={uid}, Id={id}, Reason={r}");
            await _status.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // =====================================================================
        // PUNCH TYPE
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Punch Type</b> by ID or lists all with optional filters.
        /// </summary>
        /// <param name="id">Punch Type ID to fetch. If omitted, returns a list.</param>
        /// <param name="isActive">Filter by active/inactive; if null, returns all.</param>
        /// <param name="q">Optional search string (name/code).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Either a single punch type or a list of punch types.</returns>
        /// <response code="200">Punch type record(s) returned successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Punch type not found by ID.</response>
        [HttpGet("punch-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> PunchTypeGetOrList(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            AppLogger.Info($"[Master:PunchType] Get/List | User={uid}, Id={id}, Active={isActive}, Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _ptype.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Master:PunchType] NotFound | Id={id}");
                    return NotFound();
                }
                return Ok(dto);
            }

            return Ok(await _ptype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        /// <summary>
        /// Creates a new <b>Punch Type</b>.
        /// </summary>
        /// <param name="dto">Punch type creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created punch type.</returns>
        /// <response code="200">Punch type created successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("punch-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchTypeCreate([FromBody] PunchTypeCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            ValidateCode(dto.PunchTypeCode, 20, nameof(dto.PunchTypeCode));
            if (string.IsNullOrWhiteSpace(dto.PunchTypeName)) return BadRequest("PunchTypeName is required.");

            AppLogger.Info($"[Master:PunchType] Create | User={uid}, Code={dto.PunchTypeCode}");
            return Ok(await _ptype.CreateAsync(dto, uid, "create punch-type", ct));
        }

        /// <summary>
        /// Updates an existing <b>Punch Type</b>.
        /// </summary>
        /// <param name="id">Punch type ID (&gt; 0).</param>
        /// <param name="dto">Punch type update data.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated punch type.</returns>
        /// <response code="200">Punch type updated successfully.</response>
        /// <response code="400">Invalid ID or request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Punch type not found.</response>
        [HttpPut("punch-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchTypeUpdate(
            int id,
            [FromBody] PunchTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.PunchTypeName)) return BadRequest("PunchTypeName is required.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:PunchType] Update | User={uid}, Id={id}, Reason={r}");
            return Ok(await _ptype.UpdateAsync(id, dto, uid, r, ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Punch Type</b>.
        /// </summary>
        /// <param name="id">Punch type ID.</param>
        /// <param name="active">True to activate; false to deactivate.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Punch type activation state changed successfully.</response>
        /// <response code="400:">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("punch-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchTypeActivate(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:PunchType] Activate | User={uid}, Id={id}, Active={active}, Reason={r}");
            await _ptype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes a <b>Punch Type</b>.
        /// </summary>
        /// <param name="id">Punch type ID.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Punch type deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Punch type not found.</response>
        [HttpDelete("punch-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchTypeDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Warn($"[Master:PunchType] Delete | User={uid}, Id={id}, Reason={r}");
            await _ptype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // =====================================================================
        // PUNCH MODE
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Punch Mode</b> by ID or lists all with optional filters.
        /// </summary>
        /// <param name="id">Punch mode ID to fetch. If omitted, returns a list.</param>
        /// <param name="isActive">Filter by active/inactive; if null, returns all.</param>
        /// <param name="q">Optional search string (name/code).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Either a single punch mode or a list of punch modes.</returns>
        /// <response code="200">Punch mode record(s) returned successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Punch mode not found by ID.</response>
        [HttpGet("punch-modes")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> PunchModeGetOrList(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            AppLogger.Info($"[Master:PunchMode] Get/List | User={uid}, Id={id}, Active={isActive}, Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _pmode.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Master:PunchMode] NotFound | Id={id}");
                    return NotFound();
                }
                return Ok(dto);
            }

            return Ok(await _pmode.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        /// <summary>
        /// Creates a new <b>Punch Mode</b>.
        /// </summary>
        /// <param name="dto">Punch mode creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created punch mode.</returns>
        /// <response code="200">Punch mode created successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("punch-modes")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchModeCreate([FromBody] PunchModeCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            ValidateCode(dto.PunchModeCode, 30, nameof(dto.PunchModeCode));
            if (string.IsNullOrWhiteSpace(dto.PunchModeName)) return BadRequest("PunchModeName is required.");

            AppLogger.Info($"[Master:PunchMode] Create | User={uid}, Code={dto.PunchModeCode}");
            return Ok(await _pmode.CreateAsync(dto, uid, "create punch-mode", ct));
        }

        /// <summary>
        /// Updates an existing <b>Punch Mode</b>.
        /// </summary>
        /// <param name="id">Punch mode ID (&gt; 0).</param>
        /// <param name="dto">Punch mode update data.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated punch mode.</returns>
        /// <response code="200">Punch mode updated successfully.</response>
        /// <response code="400">Invalid ID or request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Punch mode not found.</response>
        [HttpPut("punch-modes/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> PunchModeUpdate(
            int id,
            [FromBody] PunchModeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.PunchModeName)) return BadRequest("PunchModeName is required.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:PunchMode] Update | User={uid}, Id={id}, Reason={r}");
            return Ok(await _pmode.UpdateAsync(id, dto, uid, r, ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Punch Mode</b>.
        /// </summary>
        /// <param name="id">Punch mode ID.</param>
        /// <param name="active">True to activate; false to deactivate.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Punch mode activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("punch-modes/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchModeActivate(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:PunchMode] Activate | User={uid}, Id={id}, Active={active}, Reason={r}");
            await _pmode.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes a <b>Punch Mode</b>.
        /// </summary>
        /// <param name="id">Punch mode ID.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Punch mode deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Punch mode not found.</response>
        [HttpDelete("punch-modes/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> PunchModeDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Warn($"[Master:PunchMode] Delete | User={uid}, Id={id}, Reason={r}");
            await _pmode.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // =====================================================================
        // DEVICE TYPE
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Device Type</b> by ID or lists all with optional filters.
        /// </summary>
        /// <param name="id">Device type ID to fetch. If omitted, returns a list.</param>
        /// <param name="isActive">Filter by active/inactive; if null, returns all.</param>
        /// <param name="q">Optional search string (name/code).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Either a single device type or a list of device types.</returns>
        /// <response code="200">Device type record(s) returned successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Device type not found by ID.</response>
        [HttpGet("device-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> DeviceTypeGetOrList(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            AppLogger.Info($"[Master:DeviceType] Get/List | User={uid}, Id={id}, Active={isActive}, Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _dtype.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Master:DeviceType] NotFound | Id={id}");
                    return NotFound();
                }
                return Ok(dto);
            }

            return Ok(await _dtype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        /// <summary>
        /// Creates a new <b>Device Type</b>.
        /// </summary>
        /// <param name="dto">Device type creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created device type.</returns>
        /// <response code="200">Device type created successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("device-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceTypeCreate([FromBody] DeviceTypeCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            ValidateCode(dto.DeviceTypeCode, 30, nameof(dto.DeviceTypeCode));
            if (string.IsNullOrWhiteSpace(dto.DeviceTypeName)) return BadRequest("DeviceTypeName is required.");

            AppLogger.Info($"[Master:DeviceType] Create | User={uid}, Code={dto.DeviceTypeCode}");
            return Ok(await _dtype.CreateAsync(dto, uid, "create device-type", ct));
        }

        /// <summary>
        /// Updates an existing <b>Device Type</b>.
        /// </summary>
        /// <param name="id">Device type ID (&gt; 0).</param>
        /// <param name="dto">Device type update data.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated device type.</returns>
        /// <response code="200">Device type updated successfully.</response>
        /// <response code="400">Invalid ID or request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Device type not found.</response>
        [HttpPut("device-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceTypeUpdate(
            int id,
            [FromBody] DeviceTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.DeviceTypeName)) return BadRequest("DeviceTypeName is required.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:DeviceType] Update | User={uid}, Id={id}, Reason={r}");
            return Ok(await _dtype.UpdateAsync(id, dto, uid, r, ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Device Type</b>.
        /// </summary>
        /// <param name="id">Device type ID.</param>
        /// <param name="active">True to activate; false to deactivate.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Device type activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("device-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceTypeActivate(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:DeviceType] Activate | User={uid}, Id={id}, Active={active}, Reason={r}");
            await _dtype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes a <b>Device Type</b>.
        /// </summary>
        /// <param name="id">Device type ID.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Device type deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Device type not found.</response>
        [HttpDelete("device-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceTypeDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Warn($"[Master:DeviceType] Delete | User={uid}, Id={id}, Reason={r}");
            await _dtype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // =====================================================================
        // REGULARIZATION TYPE
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Regularization Type</b> by ID or lists all with optional filters.
        /// </summary>
        /// <param name="id">Regularization type ID to fetch. If omitted, returns a list.</param>
        /// <param name="isActive">Filter by active/inactive; if null, returns all.</param>
        /// <param name="q">Optional search string (name/code).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Either a single regularization type or a list of regularization types.</returns>
        /// <response code="200">Regularization type record(s) returned successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Regularization type not found by ID.</response>
        [HttpGet("regularization-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> RegTypeGetOrList(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            AppLogger.Info($"[Master:RegType] Get/List | User={uid}, Id={id}, Active={isActive}, Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _rtype.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Master:RegType] NotFound | Id={id}");
                    return NotFound();
                }
                return Ok(dto);
            }

            return Ok(await _rtype.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        /// <summary>
        /// Creates a new <b>Regularization Type</b>.
        /// </summary>
        /// <param name="dto">Regularization type creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created regularization type.</returns>
        /// <response code="200">Regularization type created successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("regularization-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> RegTypeCreate([FromBody] RegTypeCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            ValidateCode(dto.RegularizationTypeCode, 40, nameof(dto.RegularizationTypeCode));
            if (string.IsNullOrWhiteSpace(dto.RegularizationTypeName)) return BadRequest("RegularizationTypeName is required.");

            AppLogger.Info($"[Master:RegType] Create | User={uid}, Code={dto.RegularizationTypeCode}");
            return Ok(await _rtype.CreateAsync(dto, uid, "create regularization-type", ct));
        }

        /// <summary>
        /// Updates an existing <b>Regularization Type</b>.
        /// </summary>
        /// <param name="id">Regularization type ID (&gt; 0).</param>
        /// <param name="dto">Regularization type update data.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated regularization type.</returns>
        /// <response code="200">Regularization type updated successfully.</response>
        /// <response code="400">Invalid ID or request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Regularization type not found.</response>
        [HttpPut("regularization-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> RegTypeUpdate(
            int id,
            [FromBody] RegTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(dto.RegularizationTypeName)) return BadRequest("RegularizationTypeName is required.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:RegType] Update | User={uid}, Id={id}, Reason={r}");
            return Ok(await _rtype.UpdateAsync(id, dto, uid, r, ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Regularization Type</b>.
        /// </summary>
        /// <param name="id">Regularization type ID.</param>
        /// <param name="active">True to activate; false to deactivate.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Regularization type activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("regularization-types/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> RegTypeActivate(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:RegType] Activate | User={uid}, Id={id}, Active={active}, Reason={r}");
            await _rtype.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes a <b>Regularization Type</b>.
        /// </summary>
        /// <param name="id">Regularization type ID.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Regularization type deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Regularization type not found.</response>
        [HttpDelete("regularization-types/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> RegTypeDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Warn($"[Master:RegType] Delete | User={uid}, Id={id}, Reason={r}");
            await _rtype.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // =====================================================================
        // ATTENDANCE DEVICE
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Attendance Device</b> by ID or lists all with optional filters.
        /// </summary>
        /// <param name="id">Device ID to fetch. If omitted, returns a list.</param>
        /// <param name="isActive">Filter by active/inactive; if null, returns all.</param>
        /// <param name="q">Optional search string (name/identifier/etc.).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Either a single attendance device or a list of devices.</returns>
        /// <response code="200">Device record(s) returned successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Device not found by ID.</response>
        [HttpGet("devices")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> DeviceGetOrList(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            AppLogger.Info($"[Master:Device] Get/List | User={uid}, Id={id}, Active={isActive}, Query={q}");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _adevice.GetAsync(id.Value, ct);
                if (dto is null)
                {
                    AppLogger.Warn($"[Master:Device] NotFound | Id={id}");
                    return NotFound();
                }
                return Ok(dto);
            }

            return Ok(await _adevice.ListAsync(isActive, string.IsNullOrWhiteSpace(q) ? null : q.Trim(), ct));
        }

        /// <summary>
        /// Creates a new <b>Attendance Device</b>.
        /// </summary>
        /// <param name="dto">Device creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created device.</returns>
        /// <response code="200">Device created successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("devices")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceCreate([FromBody] AttendanceDeviceCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            AppLogger.Info($"[Master:Device] Create | User={uid}");
            return Ok(await _adevice.CreateAsync(dto, uid, "create device", ct));
        }

        /// <summary>
        /// Updates an existing <b>Attendance Device</b>.
        /// </summary>
        /// <param name="id">Device ID (&gt; 0).</param>
        /// <param name="dto">Device update data.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated device.</returns>
        /// <response code="200">Device updated successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Device not found.</response>
        [HttpPut("devices/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceUpdate(
            int id,
            [FromBody] AttendanceDeviceUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:Device] Update | User={uid}, Id={id}, Reason={r}");
            return Ok(await _adevice.UpdateAsync(id, dto, uid, r, ct));
        }

        /// <summary>
        /// Activates or deactivates an <b>Attendance Device</b>.
        /// </summary>
        /// <param name="id">Device ID.</param>
        /// <param name="active">True to activate; false to deactivate.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Device activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("devices/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceActivate(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Info($"[Master:Device] Activate | User={uid}, Id={id}, Active={active}, Reason={r}");
            await _adevice.ActivateAsync(id, active, uid, r, ct);
            return NoContent();
        }

        /// <summary>
        /// Deletes an <b>Attendance Device</b>.
        /// </summary>
        /// <param name="id">Device ID.</param>
        /// <param name="reason">Audit reason (X-Reason header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Device deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Device not found.</response>
        [HttpDelete("devices/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceDelete(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0) return BadRequest("Id must be greater than zero.");
            var r = RequireReason(reason);

            AppLogger.Warn($"[Master:Device] Delete | User={uid}, Id={id}, Reason={r}");
            await _adevice.DeleteAsync(id, uid, r, ct);
            return NoContent();
        }

        // =====================================================================
        // HELPERS
        // =====================================================================

        /// <summary>
        /// Validates creation DTO for <b>Status</b>.
        /// </summary>
        private static void ValidateStatusCreate(StatusCreateDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            ValidateCode(dto.StatusCode, 30, nameof(dto.StatusCode));
            if (string.IsNullOrWhiteSpace(dto.StatusName)) throw new ArgumentException("StatusName is required.");
        }

        /// <summary>
        /// Validates update DTO for <b>Status</b>.
        /// </summary>
        private static void ValidateStatusUpdate(StatusUpdateDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "Body is required.");
            if (string.IsNullOrWhiteSpace(dto.StatusName)) throw new ArgumentException("StatusName is required.");
        }

        /// <summary>
        /// Validates a master code field (uppercase, digits, '_' or '-').
        /// </summary>
        /// <param name="code">Code to validate.</param>
        /// <param name="maxLen">Max allowed length.</param>
        /// <param name="field">Field name for error messages.</param>
        private static void ValidateCode(string? code, int maxLen, string field)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException($"{field} is required.");
            if (code.Length > maxLen) throw new ArgumentException($"{field} max length is {maxLen}.");
            if (!Regex.IsMatch(code, "^[A-Z0-9_-]+$"))
                throw new ArgumentException($"{field} must be UPPERCASE letters, digits, '_' or '-'.");
        }

        /// <summary>
        /// Ensures a non-empty <c>X-Reason</c> header (min 3 chars) and returns the trimmed value.
        /// </summary>
        private static string RequireReason(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                throw new ArgumentException("X-Reason header is required (min 3 chars).");
            return reason.Trim();
        }
    }
}
