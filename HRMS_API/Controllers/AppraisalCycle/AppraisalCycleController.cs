using HRMS_Application.Interfaces.AppraisalCycle;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.AppraisalCycle;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.AppraisalCycle
{
    /// <summary>
    /// Controller for managing appraisal cycles and their associated quarters.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AppraisalCycleController : ControllerBase
    {
        private readonly IAppraisalCycleService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppraisalCycleController"/> class.
        /// </summary>
        /// <param name="service">The appraisal cycle service.</param>
        /// <param name="user">The current user accessor.</param>
        public AppraisalCycleController(IAppraisalCycleService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Creates a new appraisal cycle and automatically generates four quarters based on the cycle dates.
        /// </summary>
        /// <param name="dto">The appraisal cycle creation data containing cycle name, start date, and end date.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message indicating the cycle and quarters were created.</returns>
        /// <response code="200">Appraisal cycle and quarters created successfully.</response>
        /// <response code="401">Unauthorized - user is not authenticated.</response>
        /// <response code="400">Bad request - validation failed or invalid date range.</response>       
        [HttpPost("appraisal-cycles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateCycle(
            [FromBody] AppraisalCycleCreateDto dto,
            CancellationToken ct)
        {
            int adminId = _user.UserIdInt();
            if (adminId <= 0)
                return Unauthorized();

            await _service.CreateAppraisalCycleAsync(
                dto,
                adminId,
                dto.CompanyId,
                ct);

            return Ok(new
            {
                message = "Appraisal cycle and quarters created successfully."
            });
        }

        /// <summary>
        /// Retrieves appraisal cycles for a specified company. 
        /// If cycleId is provided, returns a specific cycle; otherwise returns all cycles.
        /// </summary>
        /// <param name="companyId">The ID of the company to retrieve cycles for.</param>
        /// <param name="cycleId">Optional. The ID of a specific appraisal cycle to retrieve.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A list of appraisal cycles with their quarters.</returns>
        [HttpGet("appraisal-cycles")]
        [ProducesResponseType(typeof(PagedResult<AppraisalCycleGetDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCycles(
            [FromQuery] int? cycleId,
            [FromQuery] string? search,
            [FromQuery] int? year,
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            Guid companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company.");

            var result = await _service.GetCyclesAsync(
                cycleId,
                search,
                year,
                pageNo,
                pageSize,
                companyId,
                ct);

            return Ok(result);
        }

        /// <summary>
        /// Updates an existing appraisal cycle.
        /// </summary>
        /// <param name="dto">The update data including CompanyId and CycleId.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message indicating the cycle was updated.</returns>
        [HttpPut("appraisal-cycles/name")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateCycleName(
            [FromBody] AppraisalCycleUpdateDto dto,
            CancellationToken ct)
        {
            int adminId = _user.UserIdInt();
            if (adminId <= 0)
                return Unauthorized();            

            await _service.UpdateCycleNameAsync(dto, adminId, ct);

            return Ok(new
            {
                message = "Appraisal cycle updated successfully."
            });
        }

    }
}
