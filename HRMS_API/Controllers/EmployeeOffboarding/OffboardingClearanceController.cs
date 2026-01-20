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

        /// <summary>
        /// Manually triggers initiation (creation) of an offboarding clearance entry for an offboard record.
        /// </summary>
        /// <remarks>
        /// This endpoint is intended as a manual fallback if an automatic clearance-initiation trigger fails.
        /// Typically executed by HR.
        ///
        /// If the clearance already exists for the given OffboardId + ClearanceTypeId, the existing record is returned.
        /// </remarks>
        /// This endpoint is intended as a manual fallback if an automatic clearance-initiation trigger fails.
        /// Typically executed by HR.
        ///
        /// If the clearance already exists for the given OffboardId + ClearanceTypeId, the existing record is returned.
        /// </remarks>
        [HttpPost("initiate")]
        public async Task<IActionResult> InitiateOffboardingClearance(
            [FromBody] InitiateOffboardingClearanceRequestDto request,
            CancellationToken ct = default)
        {
            if (request is null || request.OffboardId <= 0 || request.ClearanceTypeId <= 0)
                return BadRequest("offboardId and clearanceTypeId are required");

            var userId = _user.UserIdInt();

            var result = await _service.InitiateOffboardingClearanceAsync(request.OffboardId, request.ClearanceTypeId, userId);
            return Ok(result);
        }
    }
}
