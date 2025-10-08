using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;
namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave.
    /// Provides endpoints to manage leave for employees.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveManagerService _leaveManagerService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the LeaveController class.
        /// </summary>
        /// <param name="leaveManagerService">Service for managing leave.</param>
        /// <param name="user">API User.</param>
        /// <param name="permissions">Configured permission settings.</param>
        public LeaveController(ILeaveManagerService leaveManagerService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _leaveManagerService = leaveManagerService;
            _user = user;
            _permissions = permissions.Value;
        }

        /// <summary>
        /// Credits Employee leaves.
        /// </summary>
        /// <returns>HTTP 200 with LeaveEntitlements.</returns>
        [HttpPost("credit")]
        public async Task<IActionResult> CreditEmployeeLeaves([FromBody] CreditLeaveRequest creditLeaveRequest)
        {
            if (creditLeaveRequest == null)
            {
                return BadRequest("CreditLeaveRequest cannot be null.");
            }

            var userId = _user.UserIdInt();

            List<LeaveEntitlementDto>? leaveEntitlements = await _leaveManagerService.CreditEmployeeLeave(creditLeaveRequest, userId);

            return Ok(leaveEntitlements);
        }

        /// <summary>
        /// Apply leave for Employee.
        /// </summary>
        /// <returns>HTTP 200</returns>
        [HttpPost("apply")]
        public async Task<IActionResult> ApplyLeave([FromBody] ApplyLeaveRequest applyLeaveRequest, CancellationToken ct)
        {

            var userId = _user.UserIdInt();
            /*
            var canApply = await _user.HasPermissionAsync(userId, _permissions.LeaveManagement.ApplyLeave, ct);

            if (!canApply)
                return Forbid();
            */

            if (applyLeaveRequest == null)
            {
                return BadRequest("ApplyLeaveRequest cannot be null.");
            }

            var result = await _leaveManagerService.ApplyLeave(applyLeaveRequest, userId);

            return result.CanApply ? Ok("Leave applied successfully") : BadRequest($"Cannot apply leave. {result.FailureReason}");
        }

        /// <summary>
        /// Approve leave of Employee by Manager.
        /// </summary>
        /// <param name="id">Leave Transaction Id.</param>
        /// <returns>HTTP 200</returns>
        [HttpPost("{id}/approve")]
        public async Task<IActionResult> ApproveLeave(long id, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            /*
            var canApprove = await _user.HasPermissionAsync(userId, _permissions.LeaveManagement.ApproveLeave, ct);

            if (!canApprove)
                return Forbid();
            */

            var result = await _leaveManagerService.ApproveLeave(id, userId);
            return result ? Ok() : BadRequest();
        }

        /// <summary>
        /// Reject leave of Employee by Manager.
        /// </summary>
        /// <param name="id">Leave Transaction Id.</param>
        /// <returns>HTTP 200</returns>
        [HttpPost("{id}/reject")]
        public async Task<IActionResult> RejectLeave(long id)
        {
            int userId = _user.UserIdInt();

            var result = await _leaveManagerService.RejectLeave(id, userId);
            return result ? Ok() : BadRequest();
        }

        /// <summary>
        /// Withdraw leave for Employee if the leave is not approved.
        /// </summary>
        /// <param name="id">Leave Transaction Id.</param>
        /// <returns>HTTP 200</returns>
        [HttpPost("{id}/withdraw")]
        public async Task<IActionResult> WithdrawLeave(long id)
        {
            int userId = _user.UserIdInt();

            var result = await _leaveManagerService.WithdrawLeave(id, userId);
            return result ? Ok() : BadRequest();
        }

        /// <summary>
        /// Cancel leave for Employee if leave has been approved.
        /// </summary>
        /// <param name="id">Leave Transaction Id.</param>
        /// <returns>HTTP 200</returns>
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelLeave(long id)
        {
            int userId = _user.UserIdInt();

            var result = await _leaveManagerService.CancelLeave(id, userId);
            return result ? Ok() : BadRequest();
        }

        /// <summary>
        /// Get Leave History of the Employee.
        /// </summary>
        /// <param name="query">Leave History Query filter.</param>
        /// <returns>HTTP 200</returns>
        [HttpGet("history")]
        public async Task<IActionResult> GetLeaveHistory([FromQuery] LeaveHistoryQuery query)
        {
            var leaveHistory = await _leaveManagerService.GetLeaveHistory(query);
            return Ok(leaveHistory);
        }

        /// <summary>
        /// Get Leave Statuses.
        /// </summary>
        /// <returns>Leave Statuses with Id and Display Name</returns>
        [HttpGet("statuses")]
        public IActionResult GetLeaveStatuses()
        {
            var statuses = new[]
            {
                new { Id = LeaveStatusConstants.Pending, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Pending) },
                new { Id = LeaveStatusConstants.Approved, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Approved) },
                new { Id = LeaveStatusConstants.Rejected, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Rejected) },
                new { Id = LeaveStatusConstants.Cancelled, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Cancelled) },
                new { Id = LeaveStatusConstants.Withdrawn, Name = LeaveStatusConstants.ToDisplayText(LeaveStatusConstants.Withdrawn) }
            };

            return Ok(statuses);
        }

        /// <summary>
        /// Get Leave Day Part.
        /// </summary>
        /// <returns>Leave Day Part</returns>
        [HttpGet("leavedaypart")]
        public IActionResult GetLeaveDayParts()
        {
            var leaveDayParts = new[]
            {
                new { Id = LeaveDayPartConstants.FirstHalf, Name = "FirstHalf", Value = LeaveDayPartConstants.GetLeaveValue(LeaveDayPartConstants.FirstHalf) },
                new { Id = LeaveDayPartConstants.SecondHalf, Name = "SecondHalf", Value = LeaveDayPartConstants.GetLeaveValue(LeaveDayPartConstants.SecondHalf) },
                new { Id = LeaveDayPartConstants.FullDay, Name = "FullDay", Value = LeaveDayPartConstants.GetLeaveValue(LeaveDayPartConstants.FullDay) }
            };

            return Ok(leaveDayParts);
        }

    }
}
