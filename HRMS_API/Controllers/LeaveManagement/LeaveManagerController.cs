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
    public class LeaveManagerController : ControllerBase
    {
        private readonly ILeaveManagerService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the LeaveManagerController class.
        /// </summary>
        /// <param name="service">Service for managing leave.</param>
        /// <param name="user">API User.</param>
        public LeaveManagerController(ILeaveManagerService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Credits Employee leaves
        /// </summary>
        /// <returns>HTTP 200 with LeaveEntitlements.</returns>
        [HttpPost("credit")]
        public async Task<IActionResult> CreditEmployeeLeaves([FromBody] CreditLeaveRequest creditLeaveRequest)
        {
            if(creditLeaveRequest == null)
            {
                return BadRequest("CreditLeaveRequest cannot be null.");
            }

            if(creditLeaveRequest.CreatedBy <= 0)
            {
                creditLeaveRequest.CreatedBy = _user.UserIdInt();
            }

            var leaveEntitlements = await _service.CreditEmployeeLeave(creditLeaveRequest);
            return Ok(leaveEntitlements);
        }
    }
}
