using HRMS_Application.Interfaces;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers
{
    /// <summary>
    /// Controller for handling shift change requests.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftChangeRequestController : ControllerBase
    {
        private readonly IShiftChangeRequestService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="ShiftChangeRequestController"/> class.
        /// </summary>
        /// <param name="service">The service for handling shift change requests.</param>
        /// <param name="user">The current user accessor.</param>
        /// <param name="permissionSettings">The permission settings for the application.</param>
        public ShiftChangeRequestController(
            IShiftChangeRequestService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissionSettings)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissionSettings?.Value ?? throw new ArgumentNullException(nameof(permissionSettings));
        }

        /// <summary>
        /// Creates a new shift change request.
        /// </summary>
        /// <param name="dto">The shift change request data.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A response with the shift change request result.</returns>
        [HttpPost("request")]
        public async Task<ActionResult<ShiftChangeResponseDto>> RequestShiftChange(
            [FromBody] ShiftChangeRequestDto dto,
            CancellationToken cancellationToken)
        {
            if (dto == null)
                return BadRequest("Request body is empty.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            var response = await _service.RequestShiftChangeAsync(dto, userId, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Approves a shift change request.
        /// </summary>
        /// <param name="requestId">The ID of the shift change request.</param>
        /// <param name="dto">The data for the approval action.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A response indicating the result of the approval.</returns>
        [HttpPost("approve/{requestId}")]
        public async Task<IActionResult> ApproveShiftChange(
     int requestId,
     CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            // Fetch request to determine applied user
            var request = await _service.GetShiftChangeRequestAsync(requestId, cancellationToken);
            if (request == null)
                return NotFound("Shift change request not found.");

            var appliedUserId = request.UserId;

            // Check HR permission
            var isHR = await _user.HasPermissionAsync(
                managerId,
                _permissions.UserManagement.ManageHr,
                cancellationToken);

            // Check reporting manager relationship
            var reportees = await _user.GetReportingTeamUserIdsAsync(managerId, cancellationToken);
            var isReportingManager = reportees.Contains(appliedUserId);

            if (!isHR && !isReportingManager)
                return Forbid("You do not have permission to approve shift changes.");

            await _service.ApproveShiftChangeAsync(
                requestId,
                managerId,
                cancellationToken);

            return Ok(new { message = "Shift change approved." });
        }



        /// <summary>
        /// Rejects a shift change request.
        /// </summary>
        /// <param name="requestId">The ID of the shift change request.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A response indicating the result of the rejection.</returns>
        [HttpPost("reject/{requestId}")]
        public async Task<IActionResult> RejectShiftChange(
            int requestId,
            CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            // Fetch shift change request
            var request = await _service.GetShiftChangeRequestAsync(requestId, cancellationToken);
            if (request == null)
                return NotFound("Shift change request not found.");

            var appliedUserId = request.UserId;

            // HR permission check
            var isHR = await _user.HasPermissionAsync(
                managerId,
                _permissions.UserManagement.ManageHr,
                cancellationToken);

            // Reporting manager check
            var reportees = await _user.GetReportingTeamUserIdsAsync(managerId, cancellationToken);
            var isReportingManager = reportees.Contains(appliedUserId);

            if (!isHR && !isReportingManager)
                return Forbid("You do not have permission to reject shift changes.");

            await _service.RejectShiftChangeAsync(
                requestId,
                managerId,
                cancellationToken);

            return Ok(new { message = "Shift change rejected." });
        }

        /// <summary>
        /// Retrieves all shift change requests made by the current user.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A list of the user's shift change requests.</returns>
        [HttpGet("myrequests")]
        public async Task<ActionResult<IEnumerable<ShiftChangeResponseDto>>> GetMyRequests(CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            var requests = await _service.GetUserRequestsAsync(userId, cancellationToken);
            return Ok(requests);
        }

        /// <summary>
        /// Retrieves all pending shift change requests that require manager approval.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A list of pending shift change requests.</returns>
        [HttpPost("GetPendingRequests")]
        public async Task<ActionResult<PagedResult<ShiftChangeResponseDto>>> GetPendingRequests(
            [FromBody] ShiftChangePendingFilterDto req,
            CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            var reportees = await _user.GetReportingTeamUserIdsAsync(managerId, cancellationToken);
            if (reportees == null || !reportees.Any())
                return Forbid("You do not have permission to view pending requests.");

            var result = await _service.GetManagerPendingRequestsPagedAsync(
                managerId,
                req,
                cancellationToken);

            return Ok(result);
        }

    }
}
