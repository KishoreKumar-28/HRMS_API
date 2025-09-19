using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave.
    /// Provides endpoints to manage leave for employees.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveManagerService _leaveManagerService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the LeaveController class.
        /// </summary>
        /// <param name="leaveManagerService">Service for managing leave.</param>
        /// <param name="user">API User.</param>
        public LeaveController(ILeaveManagerService leaveManagerService, CurrentUserAccessor user)
        {
            _leaveManagerService = leaveManagerService;
            _user = user;
        }

        /// <summary>
        /// Credits Employee leaves
        /// </summary>
        /// <returns>HTTP 200 with LeaveEntitlements.</returns>
        [HttpPost("credit")]
        public async Task<IActionResult> CreditEmployeeLeaves([FromBody] CreditLeaveRequest creditLeaveRequest)
        {
            if (creditLeaveRequest == null)
            {
                return BadRequest("CreditLeaveRequest cannot be null.");
            }

            if (creditLeaveRequest.CreatedBy <= 0)
            {
                creditLeaveRequest.CreatedBy = _user.UserIdInt();
            }

            var leaveEntitlements = await _leaveManagerService.CreditEmployeeLeave(creditLeaveRequest);
            return Ok(leaveEntitlements);
        }

        /// <summary>
        /// Apply leave for Employee
        /// </summary>
        /// <returns>HTTP 200</returns>
        [HttpPost("apply")]
        public async Task<IActionResult> ApplyLeave([FromBody] ApplyLeaveRequest applyLeaveRequest)
        {
            if (applyLeaveRequest == null)
            {
                return BadRequest("ApplyLeaveRequest cannot be null.");
            }

            if (applyLeaveRequest.CreatedBy <= 0)
            {
                applyLeaveRequest.CreatedBy = _user.UserIdInt();
            }

            await _leaveManagerService.ApplyLeave(applyLeaveRequest);
            return Ok();
        }

        /// <summary>
        /// Approve leave for Employee
        /// </summary>
        /// <returns>HTTP 200</returns>
        [HttpPost("approve")]
        public async Task<IActionResult> ApproveLeave([FromBody] ApplyLeaveRequest applyLeaveRequest)
        {
            if (applyLeaveRequest == null)
            {
                return BadRequest("ApplyLeaveRequest cannot be null.");
            }

            if (applyLeaveRequest.CreatedBy <= 0)
            {
                applyLeaveRequest.CreatedBy = _user.UserIdInt();
            }

            await _leaveManagerService.ApproveLeave(applyLeaveRequest);
            return Ok();
        }

        /// <summary>
        /// Reject leave for Employee
        /// </summary>
        /// <returns>HTTP 200</returns>
        [HttpPost("reject")]
        public async Task<IActionResult> RejectLeave([FromBody] ApplyLeaveRequest applyLeaveRequest)
        {
            if (applyLeaveRequest == null)
            {
                return BadRequest("ApplyLeaveRequest cannot be null.");
            }

            if (applyLeaveRequest.CreatedBy <= 0)
            {
                applyLeaveRequest.CreatedBy = _user.UserIdInt();
            }

            await _leaveManagerService.RejectLeave(applyLeaveRequest);
            return Ok();
        }

    }
}
