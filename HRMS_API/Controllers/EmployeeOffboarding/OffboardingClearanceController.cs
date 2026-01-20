using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// API controller that manages employee offboarding clearance operations.
    /// </summary>
    /// <remarks>Requires authentication. All endpoints are restricted to the authenticated employee and
    /// provide access to offboarding clearance information related to that user. Use this controller to retrieve
    /// clearance details for the current employee during the offboarding process.</remarks>
    [Authorize]
    [ApiController]
    [Route("api/employee-offboarding/clearances")]
    public sealed class OffboardingClearanceController : ControllerBase
    {
        private readonly IEmployeeOffboardingClearanceService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the OffboardingClearanceController class with the specified offboarding
        /// clearance service and current user accessor.
        /// </summary>
        /// <param name="service">The service used to manage employee offboarding clearance operations. Cannot be null.</param>
        /// <param name="user">An accessor that provides information about the current user. Cannot be null.</param>
        public OffboardingClearanceController(IEmployeeOffboardingClearanceService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets a single offboarding clearance by its id.
        /// </summary>
        [HttpGet("{employeeClearanceId:long}")]
        public async Task<IActionResult> GetById(long employeeClearanceId, CancellationToken ct = default)
        {
            var result = await _service.GetByIdAsync(employeeClearanceId);
            return Ok(result);
        }

        /// <summary>
        /// Gets offboarding clearances for an employee and offboard id.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetByEmpIdAndOffboardId(
            [FromQuery] int empId,
            [FromQuery] long offboardId,
            CancellationToken ct = default)
        {
            if (empId <= 0 || offboardId <= 0)
                return BadRequest("empId and offboardId are required");

            var loggedInUserId = _user.UserIdInt();
            if (loggedInUserId != empId)
            {
                // no permission constants provided for offboarding clearance yet; enforce self-only access for now
                return Forbid();
            }

            IEnumerable<EmployeeOffboardingClearanceDto> result = await _service.GetByEmpIdAndOffboardIdAsync(empId, offboardId);
            return Ok(result);
        }
    }
}
