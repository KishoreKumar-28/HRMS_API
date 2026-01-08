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
using Newtonsoft.Json;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller for managing <b>Attendance Regularization Requests</b>.  
    /// 
    /// <para>
    /// <b>Permissions:</b>  
    /// - <c>attendance.regularization.view</c> → Managers / HR can view requests by team/department.  
    /// - <c>attendance.regularization.view.own</c> → Employees can view their own regularization-eligible records.  
    /// - <c>attendance.regularization.apply</c> → Employees can apply for regularization.  
    /// - <c>attendance.regularization.review</c> → Reviewers/Managers/HR can approve/reject requests.  
    /// </para>
    /// </summary>
    [ApiController]
    [Route("api/attendance/regularizations")]
    //[EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AttendanceRegularizationController : ControllerBase
    {
        private readonly IAttendanceRegularizationService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttendanceRegularizationController"/> class.
        /// </summary>
        /// <param name="svc">Service for attendance regularization operations.</param>
        /// <param name="me">Accessor for current user context.</param>
        /// <param name="permissions">Injected permission configuration.</param>
        public AttendanceRegularizationController(
            IAttendanceRegularizationService svc,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Retrieves attendance regularization requests dynamically.  
        /// - Employees: their own records.  
        /// - Managers: team records.  
        /// - HR: department/designation-based.  
        /// </summary>
        /// <param name="req">Filter and paging request parameters.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Paged list of regularization requests.</returns>
        /// <response code="200">List of regularization requests returned successfully.</response>
        /// <response code="403">If the user does not have <c>attendance.regularization.view</c> permission.</response>
        [HttpGet]
        public async Task<ActionResult<PagedResult<RegularizationListItemDto>>> GetRegularizations(
            [FromQuery] RegularizationListRequestDto req,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationView, ct);
            var canViewTeam = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationViewTeam, ct);
            var canViewOwn = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationViewOwn, ct);

            if (!canViewAll && !canViewTeam && !canViewOwn)
                throw new ForbiddenException("You do not have permission to view the regularization attendances.");

            if (req.RegularizationId.HasValue)
            {
                var record = await _svc.GetByIdAsync(
                    (int)req.RegularizationId, uid,
                    canViewAll, canViewTeam, canViewOwn, ct
                );
                if (record == null)
                    return Ok(new PagedResult<RegularizationListItemDto>(req.Page, req.PageSize, 0, new List<RegularizationListItemDto>()));

                return Ok(new PagedResult<RegularizationListItemDto>(
                    req.Page, req.PageSize, 1, new List<RegularizationListItemDto> { record }
                ));
            }

            if (uid > 0)
            {
                if (canViewOwn && !canViewAll && !canViewTeam && req.UserId != uid)
                    throw new ForbiddenException("You do not have permission to view others regularization attendances.");

                var list = await _svc.ListAsync(req,_me, ct);
                return Ok(list);
            }

            var all = await _svc.ListAsync(req, _me, ct);
            return Ok(all);
        }

        /// <summary>
        /// Retrieves the logged-in employee’s attendance records  
        /// that are eligible for regularization.  
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of pending attendances for regularization.</returns>
        /// <response code="200">Pending attendance records returned successfully.</response>
        /// <response code="403">If the user does not have <c>attendance.regularization.view.own</c> permission.</response>
        [HttpGet("my/pending-attendances")]
        public async Task<ActionResult<IReadOnlyList<PendingRegularizationDto>>> GetPendingAttendances(
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationViewOwn, ct))
                throw new SecurityException("You do not have permission to view your pending attendances.");

            AppLogger.Info($"[Regularization] Get pending attendances | User={uid}");

            var list = await _svc.ListPendingAttendancesAsync(_me, ct, from, to);
            return Ok(list);
        }
        /// <summary>
        /// Employee applies for a new regularization request.  
        /// </summary>
        /// <param name="dto">DTO containing application details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created regularization request.</returns>
        /// <response code="200">Request applied successfully.</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="403">If the user does not have <c>attendance.regularization.apply</c> permission.</response>
        [HttpPost("apply")]
        public async Task<ActionResult<AttendanceRegularizationDto>> Apply([FromBody] AttendanceRegularizationCreateDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationApply, ct))
                throw new SecurityException("You do not have permission to apply for regularization.");

            AppLogger.Info($"[Regularization] Apply request | User={uid} AttendnceId={dto.AttendanceId}");

            var result = await _svc.ApplyAsync(dto, uid, ct);
            return Ok(result);
        }

        /// <summary>
        /// Reviewer (Manager/HR) approves or rejects a regularization request.  
        /// </summary>
        /// <param name="dto">DTO containing review decision (approve/reject).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The updated regularization request with status.</returns>
        /// <response code="200">Review submitted successfully.</response>
        /// <response code="403">If the user does not have <c>attendance.regularization.review</c> permission.</response>
        [HttpPost("review")]
        public async Task<ActionResult<AttendanceRegularizationDto>> Review(
            [FromBody] AttendanceRegularizationReviewDto dto,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var canReviewAll = await _me.HasPermissionAsync(
                uid,
                _permissions.Attendance.RegularizationReview,
                ct);

            var canReviewTeam = await _me.HasPermissionAsync(
                uid,
                _permissions.Attendance.RegularizationReviewTeam,
                ct);

            if (!canReviewAll && !canReviewTeam)
                throw new SecurityException("You do not have permission to review regularization requests.");

            // Restrict ONLY if user does NOT have global permission
            var restrictToTeam = !canReviewAll;

            var result = await _svc.ReviewAsync(dto, uid, ct, restrictToTeam);
            return Ok(result);
        }

        /// <summary>
        /// Reviewer bulk approves/rejects multiple regularization requests in one operation.  
        /// </summary>
        /// <param name="dto">DTO containing a list of regularization IDs and decisions.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The number of records updated.</returns>
        /// <response code="200">Bulk review completed successfully.</response>
        /// <response code="403">If the user does not have <c>attendance.regularization.review</c> permission.</response>
        [HttpPost("review/bulk")]
        public async Task<ActionResult<string>> ReviewBulk(
                  [FromBody] AttendanceRegularizationBulkReviewDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var canReviewAll = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationReview, ct);
            var canReviewTeam = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationReviewTeam, ct);

            if (!canReviewAll && !canReviewTeam)
                throw new SecurityException("You do not have permission to bulk review regularization requests.");

            AppLogger.Info($"[Regularization] Bulk review | User={uid}, Count={dto.RegularizationIds.Count}");
            var restrictToTeam = !canReviewAll;
            var count = await _svc.ReviewBulkAsync(dto, uid, ct, restrictToTeam);
            return Ok(new { message = count });
        }

        /// <summary>
        /// Retrieves detailed attendance and regularization information
        /// based on either AttendanceId or RegularizationId.
        /// </summary>
        /// <param name="regularizationId">The RegularizationId (optional).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Detailed attendance and regularization data.</returns>
        [HttpGet("details")]
        public async Task<IActionResult> GetAttendanceRegularizationDetails(
            long regularizationId,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (uid <= 0)
               throw new UnauthorizedAccessException("Invalid or expired token.");
            AppLogger.Info($"[Regularization] Fetch details | UID={uid} | RegularizationId={regularizationId}");

            var canViewAll = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationView, ct);
            var canViewTeam = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationViewTeam, ct);
            var canViewOwn = await _me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationViewOwn, ct);

            if (!canViewAll && !canViewTeam && !canViewOwn)
                throw new ForbiddenException("You do not have permission to view regularization details.");

            var dto = await _svc.GetAttendanceRegularizationDetailsAsync( regularizationId, uid, canViewAll, canViewTeam, canViewOwn, ct);

            if (dto == null)
                throw new BadRequestException("No record found for the given parameters.");
            return Ok(dto);
        }
        /// <summary>
        /// Retrieves detailed attendance information by AttendanceId.
        /// Used when user clicks an entry from pending attendance list.
        /// </summary>
        /// <param name="attendanceId">The attendance record ID (0 if missing record).</param>
        /// <param name="attendanceDate">Optional date when AttendanceId is 0 (for missing record).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Detailed attendance info suitable for applying regularization.</returns>
        [HttpGet("attendance-details")]
        public async Task<IActionResult> GetAttendanceDetails(
            [FromQuery] long attendanceId,
            [FromQuery] DateOnly attendanceDate,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (uid <= 0)
                throw new UnauthorizedAccessException("Invalid or expired token.");

            AppLogger.Info($"[Regularization] Fetch attendance details | UID={uid} | AttendanceId={attendanceId} | Date={attendanceDate}");
            var dto = await _svc.GetAttendanceDetailsByIdAsync(uid, attendanceId, attendanceDate, ct);

            if (dto == null)
                throw new NotFoundException("No attendance record found.");

            return Ok(dto);
        }

    }
}
