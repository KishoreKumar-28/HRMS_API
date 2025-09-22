using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller for managing attendance regularization requests
    /// using dynamic permission-based authorization.
    /// </summary>
    [ApiController]
    [Route("api/attendance/regularizations")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AttendanceRegularizationController : ControllerBase
    {
        private readonly IAttendanceRegularizationService _svc;
        private readonly CurrentUserAccessor _me;

        public AttendanceRegularizationController(IAttendanceRegularizationService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>
        /// Get attendance regularizations dynamically:
        /// - Employee → own records
        /// - Manager → team records
        /// - HR → by department/designation
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "attendance.view")]
        public async Task<ActionResult<PagedResult<RegularizationListItemDto>>> GetRegularizations(
            [FromQuery] RegularizationListRequestDto req, CancellationToken ct)
        {
            var result = await _svc.ListAsync(req, _me, ct);
            return Ok(result);
        }

        /// <summary>
        /// Get the logged-in employee’s attendance records
        /// that are eligible for regularization.
        /// </summary>
        [HttpGet("my/pending-attendances")]
        [Authorize(Policy = "attendance.view.own")]
        public async Task<ActionResult<IReadOnlyList<PendingRegularizationDto>>> GetPendingAttendances(CancellationToken ct)
        {
            var list = await _svc.ListPendingAttendancesAsync(_me, ct);
            return Ok(list);
        }

        /// <summary>
        /// Employee applies for a regularization request.
        /// </summary>
        [HttpPost("apply")]
        [Authorize(Policy = "attendance.apply")]
        public async Task<ActionResult<AttendanceRegularizationDto>> Apply([FromBody] AttendanceRegularizationCreateDto dto, CancellationToken ct)
        {
            var result = await _svc.ApplyAsync(dto, _me.UserIdInt(), ct);
            return Ok(result);
        }

        /// <summary>
        /// Reviewer approves or rejects a regularization.
        /// </summary>
        [HttpPost("review")]
        [Authorize(Policy = "attendance.review")]
        public async Task<ActionResult<AttendanceRegularizationDto>> Review([FromBody] AttendanceRegularizationReviewDto dto, CancellationToken ct)
        {
            var result = await _svc.ReviewAsync(dto, _me.UserIdInt(), ct);
            return Ok(result);
        }

        /// <summary>
        /// Reviewer bulk approves/rejects regularizations.
        /// </summary>
        [HttpPost("review/bulk")]
        [Authorize(Policy = "attendance.review")]
        public async Task<ActionResult<int>> ReviewBulk([FromBody] AttendanceRegularizationBulkReviewDto dto, CancellationToken ct)
        {
            var count = await _svc.ReviewBulkAsync(dto, _me.UserIdInt(), ct);
            return Ok(count);
        }
    }
}
