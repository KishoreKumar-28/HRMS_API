using HRMS_Application.Interfaces.AppraisalCycle;
using HRMS_Domain.Models.DTOs.AppraisalCycle;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers
{
    /// <summary>
    /// Controller for managing the mapping between users and appraisal cycles.
    /// </summary>
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class UserAppraisalCycleController : ControllerBase
    {
        private readonly IUserAppraisalCycleService _service;
        private readonly CurrentUserAccessor _userAccessor;

        public UserAppraisalCycleController(
            IUserAppraisalCycleService service,
            CurrentUserAccessor userAccessor)
        {
            _service = service;
            _userAccessor = userAccessor;
        }

        /// <summary>
        /// Gets all employees eligible for appraisal cycle assignment (active employees with no current active cycle).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of eligible employees.</returns>
        [HttpGet("eligible-employees")]
        [ProducesResponseType(typeof(List<EligibleEmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetEligibleEmployees(CancellationToken ct)
        {
            Guid companyId = _userAccessor.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            var result = await _service.GetEligibleEmployeesAsync(companyId, ct);
            return Ok(result);
        }

        /// <summary>
        /// Assigns one or more employees to a specific appraisal cycle. 
        /// Automatically deactivates any existing active cycle mappings for the selected employees.
        /// </summary>
        /// <param name="dto">The cycle ID and list of user IDs to assign.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Success message.</returns>
        [HttpPost("assign")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignCycle(
            [FromBody] AssignAppraisalCycleDto dto,
            CancellationToken ct)
        {
            int hrUserId = _userAccessor.UserIdInt();
            if (hrUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            try
            {
                await _service.AssignCycleToEmployeesAsync(dto, hrUserId, ct);
                return Ok(new
                {
                    message = "Employees assigned to appraisal cycle successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Gets employees already assigned to a specific appraisal cycle with search and pagination.
        /// </summary>
        /// <param name="cycleId">The ID of the appraisal cycle.</param>
        /// <param name="search">Optional search string for name or employee code.</param>
        /// <param name="pageNo">The page number.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Paginated list of assigned employees.</returns>
        [HttpGet("assigned-employees")]
        [ProducesResponseType(typeof(AssignedUserPagedDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAssignedEmployees(
            [FromQuery] int cycleId,
            [FromQuery] string? search,
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            Guid companyId = _userAccessor.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            var result = await _service.GetAssignedUsersForCycleAsync(cycleId, companyId, search, pageNo, pageSize, ct);
            return Ok(result);
        }
    }
}
