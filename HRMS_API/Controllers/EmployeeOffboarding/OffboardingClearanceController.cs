using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    [Authorize]
    [ApiController]
    [Route("api/employee-offboarding/clearances")]
    public sealed class OffboardingClearanceController : ControllerBase
    {
        private readonly IEmployeeOffboardingClearanceService _service;
        private readonly CurrentUserAccessor _user;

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
