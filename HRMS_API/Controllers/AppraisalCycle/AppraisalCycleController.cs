using HRMS_Application.Interfaces.AppraisalCycle;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.AppraisalCycle;
using HRMS_Domain.Utilities.JWT;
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
            AppraisalCycleCreateDto dto,
            CancellationToken ct)
        {
            int adminId = _user.UserIdInt();
            if (adminId <= 0)
                return Unauthorized();

            await _service.CreateAppraisalCycleAsync(
                dto,
                adminId,
                _user.CompanyId(),
                ct);

            return Ok(new
            {
                message = "Appraisal cycle and quarters created successfully."
            });
        }

        /// <summary>
        /// Retrieves appraisal cycles for the current company. 
        /// If cycleId is provided, returns a specific cycle; otherwise returns all cycles.
        /// </summary>
        /// <param name="cycleId">Optional. The ID of a specific appraisal cycle to retrieve. If omitted, returns all cycles.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A list of appraisal cycles with their quarters. List contains one item if cycleId is specified, or all cycles if not.</returns>
        /// <response code="200">Returns the list of appraisal cycles (can be empty if cycleId not found).</response>
        /// <remarks>
        /// Sample requests:
        /// 
        ///     GET /api/AppraisalCycle/appraisal-cycles
        ///     (Returns all cycles for the company)
        ///     
        ///     GET /api/AppraisalCycle/appraisal-cycles?cycleId=1
        ///     (Returns only cycle with ID 1)
        ///     
        /// UserId is extracted from the JWT token for future admin-based filtering.
        /// </remarks>
        [HttpGet("appraisal-cycles")]
        [ProducesResponseType(typeof(List<AppraisalCycleGetDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCycles([FromQuery] int? cycleId, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            var result = await _service.GetCyclesAsync(cycleId, userId, companyId, ct);

            return Ok(result);
        }

        /// <summary>
        /// Updates an existing appraisal cycle. Supports partial updates - only provided fields will be updated.
        /// </summary>
        /// <param name="dto">The update data. CycleName, CycleStartDate, and CycleEndDate are all optional.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message indicating the cycle was updated.</returns>
        /// <response code="200">Appraisal cycle updated successfully.</response>
        /// <response code="401">Unauthorized - user is not authenticated.</response>
        /// <response code="404">Not found - appraisal cycle with the specified ID does not exist.</response>
        /// <response code="400">Bad request - validation failed or invalid date range.</response>
        /// <remarks>
        /// Sample request:
        /// 
        ///     PUT /appraisal-cycles/name
        ///     {
        ///        "cycleId": 1,
        ///        "cycleName": "Updated Cycle Name 2024"
        ///     }
        ///     
        /// To update only the cycle name, pass only the cycleId and cycleName. 
        /// Other fields (CycleStartDate, CycleEndDate) can be omitted or set to null.
        /// </remarks>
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
