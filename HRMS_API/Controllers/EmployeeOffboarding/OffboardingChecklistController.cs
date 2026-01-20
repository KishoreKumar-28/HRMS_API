using HRMS_Application.Interfaces.EmployeeOffboarding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// API controller for managing employee offboarding checklist items.
    /// </summary>
    /// <remarks>Requires authentication. All endpoints are prefixed with
    /// 'api/employee-offboarding/checklists'. Use this controller to retrieve checklist items associated with a
    /// specific employee clearance or offboarding process.</remarks>
    [Authorize]
    [ApiController]
    [Route("api/employee-offboarding/checklists")]
    public sealed class OffboardingChecklistController : ControllerBase
    {
        private readonly IEmployeeOffboardingChecklistService _service;

        /// <summary>
        /// Initializes a new instance of the OffboardingChecklistController class with the specified employee
        /// offboarding checklist service.
        /// </summary>
        /// <param name="service">The service used to manage employee offboarding checklists. Cannot be null.</param>
        public OffboardingChecklistController(IEmployeeOffboardingChecklistService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets employee offboarding checklist items by clearance id.
        /// </summary>
        [HttpGet("by-clearance/{employeeClearanceId:long}")]
        public async Task<IActionResult> GetByClearanceId(long employeeClearanceId, CancellationToken ct = default)
        {
            var result = await _service.GetByEmployeeClearanceIdAsync(employeeClearanceId);
            return Ok(result);
        }

        /// <summary>
        /// Gets employee offboarding checklist items by offboard id.
        /// </summary>
        [HttpGet("by-offboard/{offboardId:long}")]
        public async Task<IActionResult> GetByOffboardId(long offboardId, CancellationToken ct = default)
        {
            var result = await _service.GetByOffboardIdAsync(offboardId);
            return Ok(result);
        }
    }
}
