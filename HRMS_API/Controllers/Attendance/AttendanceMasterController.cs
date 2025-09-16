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

        /// <summary>
        /// Retrieves a specific status by ID or lists all statuses based on optional filters.
        /// </summary>
        /// <param name="id">The ID of the status to retrieve. If null, all statuses are listed.</param>
        /// <param name="isActive">Optional filter to list only active or inactive statuses.</param>
        /// <param name="q">Optional query string to filter statuses by name or code.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>An IActionResult containing the requested status or a list of statuses.</returns>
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


        /// <summary>
        /// Creates a new status entry in the system.
        /// </summary>
        /// <param name="dto">The data transfer object containing the details of the status to create.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the creation operation.</returns>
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

        /// <summary>
        /// Updates an existing status entry in the system.
        /// </summary>
        /// <param name="id">The ID of the status to update. Must be greater than zero.</param>
        /// <param name="dto">The data transfer object containing the updated details of the status.</param>
        /// <param name="reason">The reason for updating the status, provided in the "X-Reason" header. Must be at least 3 characters long.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the update operation.</returns>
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

        /// <summary>
        /// Activates or deactivates a status entry in the system.
        /// </summary>
        /// <param name="id">The ID of the status to activate or deactivate. Must be greater than zero.</param>
        /// <param name="active">A boolean indicating whether to activate (true) or deactivate (false) the status.</param>
        /// <param name="reason">The reason for activating or deactivating the status, provided in the "X-Reason" header. Must be at least 3 characters long.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>An IActionResult indicating the result of the activation or deactivation operation.</returns>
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

        /// <summary>  
        /// Deletes a specific status entry from the system.  
        /// </summary>  
        /// <param name="id">The ID of the status to delete. Must be greater than zero.</param>  
        /// <param name="reason">The reason for deleting the status, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the delete operation.</returns>  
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

        /// <summary>
        /// Retrieves a specific punch type by ID or lists all punch types based on optional filters.
        /// </summary>
        /// <param name="id">The ID of the punch type to retrieve. If null, all punch types are listed.</param>
        /// <param name="isActive">Optional filter to list only active or inactive punch types.</param>
        /// <param name="q">Optional query string to filter punch types by name or code.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>An IActionResult containing the requested punch type or a list of punch types.</returns>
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

        /// <summary>  
        /// Creates a new punch type entry in the system.  
        /// </summary>  
        /// <param name="dto">The data transfer object containing the details of the punch type to create.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the creation operation.</returns>  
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

        /// <summary>  
        /// Updates an existing punch type entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the punch type to update. Must be greater than zero.</param>  
        /// <param name="dto">The data transfer object containing the updated details of the punch type.</param>  
        /// <param name="reason">The reason for updating the punch type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the update operation.</returns>  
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

        /// <summary>  
        /// Activates or deactivates a punch type entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the punch type to activate or deactivate. Must be greater than zero.</param>  
        /// <param name="active">A boolean indicating whether to activate (true) or deactivate (false) the punch type.</param>  
        /// <param name="reason">The reason for activating or deactivating the punch type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the activation or deactivation operation.</returns>  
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

        /// <summary>  
        /// Deletes a specific punch type entry from the system.  
        /// </summary>  
        /// <param name="id">The ID of the punch type to delete. Must be greater than zero.</param>  
        /// <param name="reason">The reason for deleting the punch type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the delete operation.</returns>  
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

        /// <summary>  
        /// Retrieves a specific punch mode by ID or lists all punch modes based on optional filters.  
        /// </summary>  
        /// <param name="id">The ID of the punch mode to retrieve. If null, all punch modes are listed.</param>  
        /// <param name="isActive">Optional filter to list only active or inactive punch modes.</param>  
        /// <param name="q">Optional query string to filter punch modes by name or code.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the requested punch mode or a list of punch modes.</returns>  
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

        /// <summary>  
        /// Creates a new punch mode entry in the system.  
        /// </summary>  
        /// <param name="dto">The data transfer object containing the details of the punch mode to create.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the creation operation.</returns>  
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

        /// <summary>  
        /// Updates an existing punch mode entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the punch mode to update. Must be greater than zero.</param>  
        /// <param name="dto">The data transfer object containing the updated details of the punch mode.</param>  
        /// <param name="reason">The reason for updating the punch mode, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the update operation.</returns>  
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

        /// <summary>  
        /// Activates or deactivates a punch mode entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the punch mode to activate or deactivate. Must be greater than zero.</param>  
        /// <param name="active">A boolean indicating whether to activate (true) or deactivate (false) the punch mode.</param>  
        /// <param name="reason">The reason for activating or deactivating the punch mode, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the activation or deactivation operation.</returns>  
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

        /// <summary>  
        /// Deletes a specific punch mode entry from the system.  
        /// </summary>  
        /// <param name="id">The ID of the punch mode to delete. Must be greater than zero.</param>  
        /// <param name="reason">The reason for deleting the punch mode, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the delete operation.</returns>  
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

        /// <summary>  
        /// Retrieves a specific device type by ID or lists all device types based on optional filters.  
        /// </summary>  
        /// <param name="id">The ID of the device type to retrieve. If null, all device types are listed.</param>  
        /// <param name="isActive">Optional filter to list only active or inactive device types.</param>  
        /// <param name="q">Optional query string to filter device types by name or code.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the requested device type or a list of device types.</returns>  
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

        /// <summary>  
        /// Creates a new device type entry in the system.  
        /// </summary>  
        /// <param name="dto">The data transfer object containing the details of the device type to create.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the creation operation.</returns>  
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

        /// <summary>  
        /// Updates an existing device type entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the device type to update. Must be greater than zero.</param>  
        /// <param name="dto">The data transfer object containing the updated details of the device type.</param>  
        /// <param name="reason">The reason for updating the device type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the update operation.</returns>  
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

        /// <summary>  
        /// Activates or deactivates a specific device type entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the device type to activate or deactivate. Must be greater than zero.</param>  
        /// <param name="active">A boolean indicating whether to activate (true) or deactivate (false) the device type.</param>  
        /// <param name="reason">The reason for activating or deactivating the device type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the activation or deactivation operation.</returns>  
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

        /// <summary>  
        /// Deletes a specific device type entry from the system.  
        /// </summary>  
        /// <param name="id">The ID of the device type to delete. Must be greater than zero.</param>  
        /// <param name="reason">The reason for deleting the device type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the delete operation.</returns>  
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

        /// <summary>  
        /// Retrieves a specific regularization type by ID or lists all regularization types based on optional filters.  
        /// </summary>  
        /// <param name="id">The ID of the regularization type to retrieve. If null, all regularization types are listed.</param>  
        /// <param name="isActive">Optional filter to list only active or inactive regularization types.</param>  
        /// <param name="q">Optional query string to filter regularization types by name or code.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the requested regularization type or a list of regularization types.</returns>  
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


        /// <summary>  
        /// Creates a new regularization type entry in the system.  
        /// </summary>  
        /// <param name="dto">The data transfer object containing the details of the regularization type to create.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the creation operation.</returns>  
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

        /// <summary>  
        /// Updates an existing regularization type entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the regularization type to update. Must be greater than zero.</param>  
        /// <param name="dto">The data transfer object containing the updated details of the regularization type.</param>  
        /// <param name="reason">The reason for updating the regularization type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the update operation.</returns>  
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

        /// <summary>  
        /// Activates or deactivates a specific regularization type entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the regularization type to activate or deactivate. Must be greater than zero.</param>  
        /// <param name="active">A boolean indicating whether to activate (true) or deactivate (false) the regularization type.</param>  
        /// <param name="reason">The reason for activating or deactivating the regularization type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the activation or deactivation operation.</returns>  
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

        /// <summary>  
        /// Deletes a specific regularization type entry from the system.  
        /// </summary>  
        /// <param name="id">The ID of the regularization type to delete. Must be greater than zero.</param>  
        /// <param name="reason">The reason for deleting the regularization type, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the delete operation.</returns>  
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

        /// <summary>  
        /// Retrieves a specific device type by ID or lists all device types based on optional filters.  
        /// </summary>  
        /// <param name="id">The ID of the device type to retrieve. If null, all device types are listed.</param>  
        /// <param name="isActive">Optional filter to list only active or inactive device types.</param>  
        /// <param name="q">Optional query string to filter device types by name or code.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the requested device type or a list of device types.</returns>  
        [AllowAnonymous]
        [HttpGet("devices")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> DeviceGetOrList(int? id, [FromQuery] bool? isActive, [FromQuery] string? q, CancellationToken ct)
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


        /// <summary>  
        /// Creates a new attendance device entry in the system.  
        /// </summary>  
        /// <param name="dto">The data transfer object containing the details of the attendance device to create.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the creation operation.</returns>  
        [HttpPost("devices")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceCreate([FromBody] AttendanceDeviceCreateDto dto, CancellationToken ct)
        {
            RequireUserId(out var uid);
            var reason = "create device";
            return Ok(await _adevice.CreateAsync(dto, uid, reason, ct));
        }

        /// <summary>  
        /// Updates an existing attendance device entry in the system.  
        /// </summary>  
        /// <param name="id">The ID of the device to update. Must be greater than zero.</param>  
        /// <param name="dto">The data transfer object containing the updated details of the device.</param>  
        /// <param name="reason">The reason for updating the device, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult containing the result of the update operation.</returns>  
        [HttpPut("devices/{id:int}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeviceUpdate(int id, [FromBody] AttendanceDeviceUpdateDto dto, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {

            RequireUserId(out var uid);

            var r = RequireReason(reason);

            return Ok(await _adevice.UpdateAsync(id, dto, uid, r, ct));

        }

        /// <summary>  
        /// Activates or deactivates a specific attendance device.  
        /// </summary>  
        /// <param name="id">The ID of the device to activate or deactivate. Must be greater than zero.</param>  
        /// <param name="active">A boolean indicating whether to activate (true) or deactivate (false) the device.</param>  
        /// <param name="reason">The reason for activating or deactivating the device, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the activation or deactivation operation.</returns>  
        [HttpPost("devices/{id:int}/activate")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceActivate(int id, [FromQuery] bool active, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {

            RequireUserId(out var uid);

            var r = RequireReason(reason);

            await _adevice.ActivateAsync(id, active, uid, r, ct);

            return NoContent();

        }

        /// <summary>  
        /// Deletes a specific attendance device entry from the system.  
        /// </summary>  
        /// <param name="id">The ID of the device to delete. Must be greater than zero.</param>  
        /// <param name="reason">The reason for deleting the device, provided in the "X-Reason" header. Must be at least 3 characters long.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>An IActionResult indicating the result of the delete operation.</returns>  
        [HttpDelete("devices/{id:int}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> DeviceDelete(int id, [FromHeader(Name = "X-Reason")] string? reason, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("id must be greater than zero.");
            RequireUserId(out var uid);
            var r = RequireReason(reason);

            AppLogger.Warn($"[Controller] Deleting Device {id}, User={uid}, Reason={r}");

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
