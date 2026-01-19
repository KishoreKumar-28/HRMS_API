using System;
using System.Security;
using System.Text.RegularExpressions;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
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
    //[EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AttendanceMasterController : ControllerBase
    {
        private readonly IAttendanceStatusService _status;
        private readonly IPunchTypeService _ptype;
        private readonly IPunchModeService _pmode;
        private readonly IDeviceTypeService _dtype;
        private readonly IRegTypeService _rtype;
        private readonly IAttendanceDeviceService _adevice;
        private readonly CurrentUserAccessor _me;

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
        public AttendanceMasterController(
            IAttendanceStatusService status,
            IPunchTypeService ptype,
            IPunchModeService pmode,
            IDeviceTypeService dtype,
            IRegTypeService rtype,
            IAttendanceDeviceService adevice,
            CurrentUserAccessor me)
        {
            _status = status;
            _ptype = ptype;
            _pmode = pmode;
            _dtype = dtype;
            _rtype = rtype;
            _adevice = adevice;
            _me = me;
        }

        // =====================================================================
        // STATUS MASTER
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Status</b> record by its ID or lists all available statuses
        /// with optional filters for activity and search query.
        /// </summary>
        /// <param name="id">Optional Status ID. If specified, fetches only that record.</param>
        /// <param name="isActive">Optional active/inactive filter. If null, returns all.</param>
        /// <param name="q">Optional search text to match against name or code.</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// <para>
        /// Returns a single <see cref="StatusOutDto"/> if <paramref name="id"/> is specified,
        /// or a list of statuses if not.
        /// </para>
        /// </returns>
        /// <response code="200">Status record(s) retrieved successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">No record found for the provided ID.</response>
        [HttpGet("status")]
        public async Task<IActionResult> GetStatus(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] bool? isHalfDayApplicable,
            [FromQuery] string? q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _status.GetAsync(id.Value, ct);
                return dto is null ? NotFound() : Ok(dto);
            }

            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page number and page size must be positive integers.");

            var result = await _status.ListAsync(isActive, isHalfDayApplicable, q, page, pageSize, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new <b>Status</b> entry for attendance processing.
        /// </summary>
        /// <param name="dto">The data transfer object containing status name and configuration fields.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The created <see cref="StatusOutDto"/> instance.</returns>
        /// <response code="200">Status created successfully.</response>
        /// <response code="400">Invalid or missing request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("status")]
        public async Task<IActionResult> CreateStatus([FromBody] StatusCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.StatusName))
                return BadRequest("StatusName is required.");

            AppLogger.Info($"[Master:Status] Create | User={uid}, Name={dto.StatusName}");
            return Ok(await _status.CreateAsync(dto, uid, "create status", ct));
        }

        /// <summary>
        /// Updates an existing <b>Status</b> record by ID.
        /// </summary>
        /// <param name="id">The unique identifier of the status record to update.</param>
        /// <param name="dto">The updated details for the status record.</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The updated <see cref="StatusOutDto"/> record.</returns>
        /// <response code="200">Status updated successfully.</response>
        /// <response code="400">Invalid ID or missing fields in request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Status record not found.</response>
        [HttpPut("status/{id:int}")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] StatusUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.StatusName))
                return BadRequest("StatusName is required.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:Status] Update | User={uid}, Id={id}, Reason={reason}");
            return Ok(await _status.UpdateAsync(id, dto, uid, reason.Trim(), ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Status</b> record.
        /// </summary>
        /// <param name="id">The unique ID of the status record to update.</param>
        /// <param name="active">True to activate, false to deactivate.</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Status activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("status/{id:int}/activate")]
        public async Task<IActionResult> ActivateStatus(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:Status] Activate | User={uid}, Id={id}, Active={active}, Reason={reason}");
            await _status.ActivateAsync(id, active, uid, reason.Trim(), ct);
            return NoContent();
        }

        /// <summary>
        /// Permanently deletes a <b>Status</b> record from the system.
        /// </summary>
        /// <param name="id">The ID of the status record to delete.</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Status deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Status not found.</response>
        [HttpDelete("status/{id:int}")]
        public async Task<IActionResult> DeleteStatus(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Warn($"[Master:Status] Delete | User={uid}, Id={id}, Reason={reason}");
            await _status.ActivateAsync(id, false,uid, reason.Trim(), ct);
            return NoContent();
        }


        // =====================================================================
        // PUNCH TYPE MASTER
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Punch Type</b> by its unique ID,
        /// or lists all existing Punch Types with optional filters.
        /// </summary>
        /// <param name="id">Optional Punch Type ID. If specified, fetches only that record.</param>
        /// <param name="isActive">Optional active/inactive filter. If null, returns all.</param>
        /// <param name="q">Optional search query (matches name or code).</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns a single <see cref="PunchTypeOutDto"/> if <paramref name="id"/> is provided,
        /// or a list of all punch types if not.
        /// </returns>
        /// <response code="200">Punch type record(s) retrieved successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Punch type not found for the specified ID.</response>
        [HttpGet("punch-types")]
        public async Task<IActionResult> GetPunchType(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _ptype.GetAsync(id.Value, ct);
                return dto is null ? NotFound() : Ok(dto);
            }

            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page number and page size must be positive integers.");

            var result = await _ptype.ListAsync(isActive, q, page, pageSize, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new <b>Punch Type</b> used for defining attendance punch actions
        /// such as IN, OUT, or BREAK-IN/OUT.
        /// </summary>
        /// <param name="dto">Punch Type creation data transfer object.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The created <see cref="PunchTypeOutDto"/> record.</returns>
        /// <response code="200">Punch Type created successfully.</response>
        /// <response code="400">Invalid request data.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("punch-types")]
        public async Task<IActionResult> CreatePunchType([FromBody] PunchTypeCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.PunchTypeName))
                return BadRequest("PunchTypeName is required.");

            AppLogger.Info($"[Master:PunchType] Create | User={uid}, Name={dto.PunchTypeName}");
            return Ok(await _ptype.CreateAsync(dto, uid, "create punch type", ct));
        }

        /// <summary>
        /// Updates an existing <b>Punch Type</b> record.
        /// </summary>
        /// <param name="id">Unique ID of the Punch Type record to update.</param>
        /// <param name="dto">The updated Punch Type data transfer object.</param>
        /// <param name="reason">Mandatory audit reason, provided via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The updated <see cref="PunchTypeOutDto"/> record.</returns>
        /// <response code="200">Punch Type updated successfully.</response>
        /// <response code="400">Invalid ID, missing fields, or audit reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Punch Type record not found.</response>
        [HttpPut("punch-types/{id:int}")]
        public async Task<IActionResult> UpdatePunchType(
            int id,
            [FromBody] PunchTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.PunchTypeName))
                return BadRequest("PunchTypeName is required.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:PunchType] Update | User={uid}, Id={id}, Reason={reason}");
            return Ok(await _ptype.UpdateAsync(id, dto, uid, reason.Trim(), ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Punch Type</b> record.
        /// </summary>
        /// <param name="id">The unique ID of the Punch Type to activate or deactivate.</param>
        /// <param name="active">Boolean flag indicating active state (true = active, false = inactive).</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Punch Type activation state updated successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("punch-types/{id:int}/activate")]
        public async Task<IActionResult> ActivatePunchType(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:PunchType] Activate | User={uid}, Id={id}, Active={active}, Reason={reason}");
            await _ptype.ActivateAsync(id, active, uid, reason.Trim(), ct);
            return NoContent();
        }

        /// <summary>
        /// Permanently deletes a <b>Punch Type</b> record.
        /// </summary>
        /// <param name="id">The unique ID of the Punch Type record to delete.</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Punch Type deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Punch Type not found.</response>
        [HttpDelete("punch-types/{id:int}")]
        public async Task<IActionResult> DeletePunchType(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Warn($"[Master:PunchType] Delete | User={uid}, Id={id}, Reason={reason}");
            await _ptype.ActivateAsync(id, false, uid, reason.Trim(), ct);
            return NoContent();
        }

        // =====================================================================
        // PUNCH MODE MASTER
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Punch Mode</b> by ID or lists all available Punch Modes
        /// with optional filters for active state and search query.
        /// </summary>
        /// <param name="id">Optional Punch Mode ID. If provided, fetches only that record.</param>
        /// <param name="isActive">Optional filter for active/inactive status. If null, returns all.</param>
        /// <param name="q">Optional search text to match against mode name.</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns a single <see cref="PunchModeOutDto"/> if <paramref name="id"/> is specified,
        /// or a list of all punch modes if omitted.
        /// </returns>
        /// <response code="200">Punch mode record(s) retrieved successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Punch mode not found for the given ID.</response>
        [HttpGet("punch-modes")]
        public async Task<IActionResult> GetPunchMode(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _pmode.GetAsync(id.Value, ct);
                return dto is null ? NotFound() : Ok(dto);
            }

            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page number and page size must be positive integers.");

            var result = await _pmode.ListAsync(isActive, q, page, pageSize, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new <b>Punch Mode</b> for attendance configuration.
        /// </summary>
        /// <param name="dto">Punch Mode creation data transfer object.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The newly created <see cref="PunchModeOutDto"/> record.</returns>
        /// <response code="200">Punch Mode created successfully.</response>
        /// <response code="400">Invalid or missing request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("punch-modes")]
        public async Task<IActionResult> CreatePunchMode([FromBody] PunchModeCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.PunchModeName))
                return BadRequest("PunchModeName is required.");

            AppLogger.Info($"[Master:PunchMode] Create | User={uid}, Name={dto.PunchModeName}");
            return Ok(await _pmode.CreateAsync(dto, uid, "create punch mode", ct));
        }

        /// <summary>
        /// Updates an existing <b>Punch Mode</b> record.
        /// </summary>
        /// <param name="id">Unique ID of the Punch Mode record to update.</param>
        /// <param name="dto">Updated Punch Mode data transfer object.</param>
        /// <param name="reason">Mandatory audit reason, provided in the <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The updated <see cref="PunchModeOutDto"/> record.</returns>
        /// <response code="200">Punch Mode updated successfully.</response>
        /// <response code="400">Invalid ID or missing data.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Punch Mode not found.</response>
        [HttpPut("punch-modes/{id:int}")]
        public async Task<IActionResult> UpdatePunchMode(
            int id,
            [FromBody] PunchModeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.PunchModeName))
                return BadRequest("PunchModeName is required.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:PunchMode] Update | User={uid}, Id={id}, Reason={reason}");
            return Ok(await _pmode.UpdateAsync(id, dto, uid, reason.Trim(), ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Punch Mode</b> record.
        /// </summary>
        /// <param name="id">Unique ID of the Punch Mode record to update.</param>
        /// <param name="active">True to activate, false to deactivate.</param>
        /// <param name="reason">Mandatory audit reason, provided via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Punch Mode activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("punch-modes/{id:int}/activate")]
        public async Task<IActionResult> ActivatePunchMode(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:PunchMode] Activate | User={uid}, Id={id}, Active={active}, Reason={reason}");
            await _pmode.ActivateAsync(id, active, uid, reason.Trim(), ct);
            return NoContent();
        }

        /// <summary>
        /// Permanently deletes a <b>Punch Mode</b> record from the system.
        /// </summary>
        /// <param name="id">The unique ID of the Punch Mode record to delete.</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Punch Mode deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Punch Mode record not found.</response>
        [HttpDelete("punch-modes/{id:int}")]
        public async Task<IActionResult> DeletePunchMode(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Warn($"[Master:PunchMode] Delete | User={uid}, Id={id}, Reason={reason}");
            await _pmode.ActivateAsync(id, false, uid, reason.Trim(), ct);
            return NoContent();
        }

        // =====================================================================
        // DEVICE TYPE MASTER
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Device Type</b> by its ID or lists all Device Types
        /// with optional filters for active state and search query.
        /// </summary>
        /// <param name="id">Optional Device Type ID. If provided, fetches only that record.</param>
        /// <param name="isActive">Optional filter to show only active/inactive items. If null, returns all.</param>
        /// <param name="q">Optional search text to match against name.</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns a single <see cref="DeviceTypeOutDto"/> if <paramref name="id"/> is specified,
        /// or a list of all device types if omitted.
        /// </returns>
        /// <response code="200">Device Type record(s) retrieved successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Device Type not found for the given ID.</response>
        [HttpGet("device-types")]
        public async Task<IActionResult> GetDeviceType(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _dtype.GetAsync(id.Value, ct);
                return dto is null ? NotFound() : Ok(dto);
            }

            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page number and page size must be positive integers.");

            var result = await _dtype.ListAsync(isActive, q, page, pageSize, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new <b>Device Type</b> used to categorize attendance devices.
        /// </summary>
        /// <param name="dto">Device Type creation data transfer object.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The newly created <see cref="DeviceTypeOutDto"/> record.</returns>
        /// <response code="200">Device Type created successfully.</response>
        /// <response code="400">Invalid or missing request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("device-types")]
        public async Task<IActionResult> CreateDeviceType([FromBody] DeviceTypeCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.DeviceTypeName))
                return BadRequest("DeviceTypeName is required.");

            AppLogger.Info($"[Master:DeviceType] Create | User={uid}, Name={dto.DeviceTypeName}");
            return Ok(await _dtype.CreateAsync(dto, uid, "create device type", ct));
        }

        /// <summary>
        /// Updates an existing <b>Device Type</b> record.
        /// </summary>
        /// <param name="id">Unique ID of the Device Type record to update.</param>
        /// <param name="dto">Updated Device Type data transfer object.</param>
        /// <param name="reason">Mandatory audit reason, provided via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The updated <see cref="DeviceTypeOutDto"/> record.</returns>
        /// <response code="200">Device Type updated successfully.</response>
        /// <response code="400">Invalid ID or missing data.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Device Type not found.</response>
        [HttpPut("device-types/{id:int}")]
        public async Task<IActionResult> UpdateDeviceType(
            int id,
            [FromBody] DeviceTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.DeviceTypeName))
                return BadRequest("DeviceTypeName is required.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:DeviceType] Update | User={uid}, Id={id}, Reason={reason}");
            return Ok(await _dtype.UpdateAsync(id, dto, uid, reason.Trim(), ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Device Type</b> record.
        /// </summary>
        /// <param name="id">The unique ID of the Device Type to activate or deactivate.</param>
        /// <param name="active">True to activate, false to deactivate.</param>
        /// <param name="reason">Mandatory audit reason, provided via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Device Type activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("device-types/{id:int}/activate")]
        public async Task<IActionResult> ActivateDeviceType(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:DeviceType] Activate | User={uid}, Id={id}, Active={active}, Reason={reason}");
            await _dtype.ActivateAsync(id, active, uid, reason.Trim(), ct);
            return NoContent();
        }

        /// <summary>
        /// Permanently deletes a <b>Device Type</b> record from the system.
        /// </summary>
        /// <param name="id">The unique ID of the Device Type record to delete.</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Device Type deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Device Type record not found.</response>
        [HttpDelete("device-types/{id:int}")]
        public async Task<IActionResult> DeleteDeviceType(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Warn($"[Master:DeviceType] Delete | User={uid}, Id={id}, Reason={reason}");
            await _dtype.ActivateAsync(id, false, uid, reason.Trim(), ct);
            return NoContent();
        }

        // =====================================================================
        // REGULARIZATION TYPE MASTER
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Regularization Type</b> by ID or lists all Regularization Types
        /// with optional filters for active state and search query.
        /// </summary>
        /// <param name="id">Optional Regularization Type ID. If provided, fetches only that record.</param>
        /// <param name="isActive">Optional filter to show only active/inactive items. If null, returns all.</param>
        /// <param name="q">Optional search text to match against name.</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns a single <see cref="RegTypeOutDto"/> if <paramref name="id"/> is specified,
        /// or a list of all Regularization Types if omitted.
        /// </returns>
        /// <response code="200">Regularization Type record(s) retrieved successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Regularization Type not found for the given ID.</response>
        [HttpGet("regularization-types")]
        public async Task<IActionResult> GetRegularizationType(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _rtype.GetAsync(id.Value, ct);
                return dto is null ? NotFound() : Ok(dto);
            }

            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page number and page size must be positive integers.");

            var result = await _rtype.ListAsync(isActive, q, page, pageSize, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new <b>Regularization Type</b> used for managing attendance corrections
        /// such as "Missed Punch", "On Duty", or "Permission".
        /// </summary>
        /// <param name="dto">Regularization Type creation data transfer object.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The newly created <see cref="RegTypeOutDto"/> record.</returns>
        /// <response code="200">Regularization Type created successfully.</response>
        /// <response code="400">Invalid or missing request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("regularization-types")]
        public async Task<IActionResult> CreateRegularizationType([FromBody] RegTypeCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.RegularizationTypeName))
                return BadRequest("RegularizationTypeName is required.");

            AppLogger.Info($"[Master:RegularizationType] Create | User={uid}, Name={dto.RegularizationTypeName}");
            return Ok(await _rtype.CreateAsync(dto, uid, "create regularization type", ct));
        }

        /// <summary>
        /// Updates an existing <b>Regularization Type</b> record.
        /// </summary>
        /// <param name="id">Unique ID of the Regularization Type record to update.</param>
        /// <param name="dto">Updated Regularization Type data transfer object.</param>
        /// <param name="reason">Mandatory audit reason, provided via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The updated <see cref="RegTypeOutDto"/> record.</returns>
        /// <response code="200">Regularization Type updated successfully.</response>
        /// <response code="400">Invalid ID or missing data.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Regularization Type not found.</response>
        [HttpPut("regularization-types/{id:int}")]
        public async Task<IActionResult> UpdateRegularizationType(
            int id,
            [FromBody] RegTypeUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.RegularizationTypeName))
                return BadRequest("RegularizationTypeName is required.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:RegularizationType] Update | User={uid}, Id={id}, Reason={reason}");
            return Ok(await _rtype.UpdateAsync(id, dto, uid, reason.Trim(), ct));
        }

        /// <summary>
        /// Activates or deactivates a <b>Regularization Type</b> record.
        /// </summary>
        /// <param name="id">The unique ID of the Regularization Type to activate or deactivate.</param>
        /// <param name="active">True to activate, false to deactivate.</param>
        /// <param name="reason">Mandatory audit reason, provided via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Regularization Type activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("regularization-types/{id:int}/activate")]
        public async Task<IActionResult> ActivateRegularizationType(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:RegularizationType] Activate | User={uid}, Id={id}, Active={active}, Reason={reason}");
            await _rtype.ActivateAsync(id, active, uid, reason.Trim(), ct);
            return NoContent();
        }

        /// <summary>
        /// Permanently deletes a <b>Regularization Type</b> record from the system.
        /// </summary>
        /// <param name="id">The unique ID of the Regularization Type record to delete.</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Regularization Type deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Regularization Type record not found.</response>
        [HttpDelete("regularization-types/{id:int}")]
        public async Task<IActionResult> DeleteRegularizationType(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Warn($"[Master:RegularizationType] Delete | User={uid}, Id={id}, Reason={reason}");
            await _rtype.ActivateAsync(id, false, uid, reason.Trim(), ct);
            return NoContent();
        }

        // =====================================================================
        // ATTENDANCE DEVICE MASTER
        // =====================================================================

        /// <summary>
        /// Retrieves a specific <b>Attendance Device</b> by ID or lists all registered
        /// devices with optional filters for active state and search keyword.
        /// </summary>
        /// <param name="id">Optional Device ID. If provided, fetches only that record.</param>
        /// <param name="isActive">Optional filter to show only active/inactive devices. If null, returns all.</param>
        /// <param name="q">Optional search text to match against device name, code, or location.</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns a single <see cref="AttendanceDeviceOutDto"/> if <paramref name="id"/> is provided,
        /// or a list of all Attendance Devices if omitted.
        /// </returns>
        /// <response code="200">Device record(s) retrieved successfully.</response>
        /// <response code="403">Missing permission: <c>Attendance.ViewMasters</c>.</response>
        /// <response code="404">Device not found for the specified ID.</response>
        [HttpGet("devices")]
        public async Task<IActionResult> GetAttendanceDevice(
            [FromQuery] int? id,
            [FromQuery] bool? isActive,
            [FromQuery] string? q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ViewMasters, ct))
                throw new SecurityException("You do not have permission to view master data.");

            if (id.HasValue && id.Value > 0)
            {
                var dto = await _adevice.GetAsync(id.Value, ct);
                return dto is null ? NotFound() : Ok(dto);
            }

            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page number and page size must be positive integers.");

            var result = await _adevice.ListAsync(isActive, q, page, pageSize, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new <b>Attendance Device</b> used for recording employee punch data.
        /// </summary>
        /// <param name="dto">Device creation data transfer object.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The newly created <see cref="AttendanceDeviceOutDto"/> record.</returns>
        /// <response code="200">Attendance Device created successfully.</response>
        /// <response code="400">Invalid or missing request body.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("devices")]
        public async Task<IActionResult> CreateAttendanceDevice([FromBody] AttendanceDeviceCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.DeviceName))
                return BadRequest("DeviceName is required.");
            if (dto.DeviceTypeId <= 0)
                return BadRequest("DeviceTypeId must be valid.");

            AppLogger.Info($"[Master:AttendanceDevice] Create | User={uid}, Name={dto.DeviceName}");
            return Ok(await _adevice.CreateAsync(dto, uid, "create attendance device", ct));
        }

        /// <summary>
        /// Updates an existing <b>Attendance Device</b> record.
        /// </summary>
        /// <param name="id">Unique ID of the Attendance Device record to update.</param>
        /// <param name="dto">Updated Attendance Device data transfer object.</param>
        /// <param name="reason">Mandatory audit reason, provided via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>The updated <see cref="AttendanceDeviceOutDto"/> record.</returns>
        /// <response code="200">Attendance Device updated successfully.</response>
        /// <response code="400">Invalid ID or missing data.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Attendance Device not found.</response>
        [HttpPut("devices/{id:int}")]
        public async Task<IActionResult> UpdateAttendanceDevice(
            int id,
            [FromBody] AttendanceDeviceUpdateDto dto,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (dto is null)
                return BadRequest("Request body cannot be null.");
            if (string.IsNullOrWhiteSpace(dto.DeviceName))
                return BadRequest("DeviceName is required.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:AttendanceDevice] Update | User={uid}, Id={id}, Reason={reason}");
            return Ok(await _adevice.UpdateAsync(id, dto, uid, reason.Trim(), ct));
        }

        /// <summary>
        /// Activates or deactivates an <b>Attendance Device</b> record.
        /// </summary>
        /// <param name="id">The unique ID of the Attendance Device to activate or deactivate.</param>
        /// <param name="active">True to activate, false to deactivate.</param>
        /// <param name="reason">Mandatory audit reason, provided via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Attendance Device activation state changed successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        [HttpPost("devices/{id:int}/activate")]
        public async Task<IActionResult> ActivateAttendanceDevice(
            int id,
            [FromQuery] bool active,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Info($"[Master:AttendanceDevice] Activate | User={uid}, Id={id}, Active={active}, Reason={reason}");
            await _adevice.ActivateAsync(id, active, uid, reason.Trim(), ct);
            return NoContent();
        }

        /// <summary>
        /// Permanently deletes an <b>Attendance Device</b> record from the system.
        /// </summary>
        /// <param name="id">The unique ID of the Attendance Device record to delete.</param>
        /// <param name="reason">Mandatory audit reason, supplied via <c>X-Reason</c> header.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <response code="204">Attendance Device deleted successfully.</response>
        /// <response code="400">Invalid ID or missing reason.</response>
        /// <response code="403">Missing permission: <c>Attendance.ManageMasters</c>.</response>
        /// <response code="404">Attendance Device record not found.</response>
        [HttpDelete("devices/{id:int}")]
        public async Task<IActionResult> DeleteAttendanceDevice(
            int id,
            [FromHeader(Name = "X-Reason")] string? reason,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Attendance.ManageMasters, ct))
                throw new SecurityException("You do not have permission to manage master data.");

            if (id <= 0)
                return BadRequest("Id must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                return BadRequest("X-Reason header is required (min 3 chars).");

            AppLogger.Warn($"[Master:AttendanceDevice] Delete | User={uid}, Id={id}, Reason={reason}");
            await _adevice.ActivateAsync(id, false, uid, reason.Trim(), ct);
            return NoContent();
        }
    }
}
