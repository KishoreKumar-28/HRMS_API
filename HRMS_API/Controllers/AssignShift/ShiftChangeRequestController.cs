using HRMS_Application.Interfaces;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.AssignShift;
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
         [FromBody] ShiftChangeActionDto dto,
         CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            // Check if the user has HR permissions
            var isHR = await _user.HasPermissionAsync(managerId, _permissions.UserManagement.ManageHr, cancellationToken);

            // Check if the user is a reporting manager of the employee making the request
            var reportees = await _user.GetReportingTeamUserIdsAsync(managerId, cancellationToken);
            var isReportingManager = reportees.Contains(dto.UserId);  // Check if the manager is a reporting manager for the user requesting the shift change

            // Allow approval if the user is HR or the reporting manager of the employee making the request
            if (!isHR && !isReportingManager)
                return Forbid("You do not have permission to approve shift changes.");

            await _service.ApproveShiftChangeAsync(requestId, managerId, dto.Remarks, cancellationToken);
            return Ok("Shift change approved.");
        }


        /// <summary>
        /// Rejects a shift change request.
        /// </summary>
        /// <param name="requestId">The ID of the shift change request.</param>
        /// <param name="remarks">The remarks for the rejection.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A response indicating the result of the rejection.</returns>
        [HttpPost("reject/{requestId}")]
        public async Task<IActionResult> RejectShiftChange(
        int requestId,
        [FromBody] string remarks,
        CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            // Check if the user has HR permissions
            var isHR = await _user.HasPermissionAsync(managerId, _permissions.UserManagement.ManageHr, cancellationToken);

            // Check if the user is a reporting manager of the employee making the request
            var reportees = await _user.GetReportingTeamUserIdsAsync(managerId, cancellationToken);
            var isReportingManager = reportees.Contains(requestId);  // Check if the manager is a reporting manager for the user requesting the shift change

            // Allow rejection if the user is HR or the reporting manager of the employee making the request
            if (!isHR && !isReportingManager)
                return Forbid("You do not have permission to reject shift changes.");

            await _service.RejectShiftChangeAsync(requestId, managerId, remarks, cancellationToken);
            return Ok("Shift change rejected.");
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
        [HttpGet("GetPendingRequests")]
        public async Task<ActionResult<IEnumerable<ShiftChangeResponseDto>>> GetPendingRequests(CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            // Check for reportees
            var reportees = await _user.GetReportingTeamUserIdsAsync(managerId, cancellationToken);
            if (reportees == null || !reportees.Any())
                return Forbid("You do not have permission to view pending requests.");

            // Fetch pending requests for the manager
            var requests = await _service.GetManagerPendingRequestsAsync(managerId, cancellationToken);
            return Ok(requests);
        }
    }
}
