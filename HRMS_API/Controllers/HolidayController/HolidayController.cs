using HRMS_Application.Interfaces.HolidayService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Holidays;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.HolidayController
{
    /// <summary>
    /// API controller for managing holidays (create, update, list, upcoming and delete).
    /// All actions require an authenticated user and perform company/branch validation
    /// using the current token context via <see cref="CurrentUserAccessor"/>.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayController : ControllerBase
    {
        private readonly IHolidayService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;


        /// <summary>
        /// Initializes a new instance of the <see cref="HolidayController"/> class.
        /// </summary>
        /// <param name="service">Holiday service for business operations.</param>
        /// <param name="user">Accessor for current user/token context.</param>
        /// <param name="options">Permission settings injected from configuration.</param>

        public HolidayController(IHolidayService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }
       
        /// <summary>
        /// Adds a new holiday.
        /// Validates token user, company and branch, and checks required permission.
        /// </summary>
        /// <param name="dto">Holiday data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>201 Created on success, or appropriate error status.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] HolidaysDto dto, CancellationToken ct = default)
        {
            AppLogger.Info($"[HolidayController] Attempting to add holiday: {dto.HolidayName}");
            
            if (dto == null)
                return BadRequest("Invalid holiday data.");
            
            var userId = _user.UserIdInt();
            
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (dto.CompanyId == Guid.Empty)
                return BadRequest("CompanyId must be a valid GUID.");
            
            if (dto.BranchId <= 0)
                return BadRequest("BranchId must be greater than zero.");
            
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Holidays.HolidayCreate))
                return Forbid("You do not have permission to manage holiday master data.");
            
            await _service.AddHoliday(dto, userId, ct);
            
            AppLogger.Info($"[HolidayController] Holiday '{dto.HolidayName}' added successfully by User={userId}");
            return StatusCode(StatusCodes.Status201Created, new { message = "Holiday added successfully." });
        }
        
        
        /// <summary>
        /// Updates an existing holiday.
        /// Validates token user, company and branch, and checks required permission.
        /// </summary>
        /// <param name="dto">Holiday data transfer object with a valid HolidayId.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>200 OK on success, or appropriate error status.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] HolidaysDto dto, CancellationToken ct = default)
        {
            if (dto == null || dto.HolidayId is null or <= 0)
                return BadRequest("HolidayId and valid data are required.");
                
            var userId = _user.UserIdInt();
            
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            
            if (dto.CompanyId == Guid.Empty)
                return BadRequest("CompanyId must be a valid GUID.");
            
            if (dto.BranchId <= 0)
                return BadRequest("BranchId must be greater than zero.");
            
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Holidays.HolidayUpdate))
                return Forbid("You do not have permission to manage holiday master data.");
            
            await _service.UpdateHoliday(dto, userId, ct);
            
            AppLogger.Info($"[HolidayController] Holiday '{dto.HolidayId}' updated successfully by User={userId}");
            return Ok(new { message = "Holiday updated successfully." });
        }
        
        /// <summary>
        /// Retrieves a list of holidays based on the provided filters such as
        /// company, branch, holiday type, year, and date range.
        /// </summary>
        /// <remarks>
        /// This endpoint allows optional filtering using holiday type, year,
        /// and date range. The CompanyId and BranchId must be provided explicitly
        /// as query parameters.  
        /// Returns an empty list if no holidays match the criteria.
        /// </remarks>
        /// <param name="companyId">
        /// The unique identifier of the company. This value must be a valid non-empty GUID.
        /// </param>
        /// <param name="branchId">
        /// The branch identifier. This value must be greater than zero.
        /// </param>
        /// <param name="holidayTypeFilter">
        /// (Optional) Holiday type filter used to narrow down results
        /// (e.g., National, Festival, Optional).
        /// </param>
        /// <param name="year">
        /// (Optional) Year to filter the holiday list. If not provided, current year may be used implicitly.
        /// </param>
        /// <param name="fromDate">
        /// (Optional) Start date for filtering holidays. Expected in a string format
        /// supported by the service layer (e.g., yyyy-MM-dd).
        /// </param>
        /// <param name="toDate">
        /// (Optional) End date for filtering holidays. Expected in a string format
        /// supported by the service layer (e.g., yyyy-MM-dd).
        /// </param>
        /// <param name="cancellationToken">
        /// A token to cancel the operation if requested.
        /// </param>
        /// <returns>
        /// Returns:
        /// <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status200OK"/> — List of holidays matching the filter.</description></item>
        /// <item><description><see cref="StatusCodes.Status400BadRequest"/> — If CompanyId or BranchId is invalid.</description></item>
        /// <item><description><see cref="StatusCodes.Status401Unauthorized"/> — If the user is not authorized.</description></item>
        /// <item><description><see cref="StatusCodes.Status500InternalServerError"/> — On unexpected errors.</description></item>
        /// </list>
        /// </returns>
        [HttpGet]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetHolidayList([FromQuery] Guid companyId, [FromQuery] short branchId, [FromQuery] string? holidayTypeFilter = null, [FromQuery] int? year = null, [FromQuery] string? fromDate = null, [FromQuery] string? toDate = null, CancellationToken cancellationToken = default)
        {

            var userId = _user.UserIdInt();

            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Holidays.HolidayGet))
                return Forbid("You do not have permission to view holiday data.");

            if (companyId == Guid.Empty)
            {
                AppLogger.Warn("[HolidayController] Invalid company ID.");
                return BadRequest("CompanyId must be a valid GUID.");
            }
            if (branchId <= 0)
            {
                AppLogger.Warn("[HolidayController] Invalid or missing branch ID.");
                return BadRequest("BranchId must be greater than zero.");
            }
            
            var holidays = await _service.GetHolidays(companyId, branchId, holidayTypeFilter, year, fromDate, toDate, cancellationToken)
                ?? Enumerable.Empty<HolidaysGetDto>();
            
            var holidayList = holidays.ToList();
            
            AppLogger.Info($"Fetched {holidayList.Count} holidays for Company={companyId}, Branch={branchId}, Year={year ?? DateTime.UtcNow.Year}");
            return Ok(holidayList);
        }



        /// <summary>
        /// Retrieves the list of upcoming holidays for the specified company and branch.
        /// Allows optional filtering by year. If no year is provided, the current year is used.
        /// </summary>
        /// <param name="companyId">The company identifier for which holidays should be retrieved.</param>
        /// <param name="branchId">The branch identifier for filtering holidays.</param>
        /// <param name="year">Optional year used to filter upcoming holidays. Defaults to the current year.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// Returns <c>200 OK</c> with the list of upcoming holidays, or a relevant
        /// error status if validation fails or an unexpected error occurs.
        /// </returns>

        [HttpGet("upcoming")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUpcomingHolidays(
            [FromQuery] Guid companyId,
            [FromQuery] short branchId,
            [FromQuery] int? year = null,
            CancellationToken cancellationToken = default)
        {

            var userId = _user.UserIdInt();

            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Holidays.HolidayGet))
                return Forbid("You do not have permission to view holiday data.");

            if (companyId == Guid.Empty)
            {
                AppLogger.Warn("[HolidayController] Invalid company ID in token.");
                return BadRequest("CompanyId must be a valid GUID.");
            }
            
            if (branchId <= 0)
            {
                AppLogger.Warn("[HolidayController] Invalid or missing branch ID in token.");
                return BadRequest("Branch ID is missing or invalid.");
            }
            
            var holidays = await _service.GetUpcomingHolidaysAsync(companyId, branchId, year, cancellationToken)
                ?? Enumerable.Empty<HolidaysGetDto>();
            
            var holidayList = holidays.ToList();
            
            AppLogger.Info($"Fetched {holidayList.Count} upcoming holidays for Company={companyId}, Branch={branchId}, Year={year ?? DateTime.UtcNow.Year}");
            
            return Ok(holidayList);
        }



        /// <summary>
        /// Deletes a holiday record for the specified company and branch.
        /// Performs validation on the provided identifiers and checks whether
        /// the requesting user has permission to manage holiday master data.
        /// </summary>
        /// <param name="companyId">The company to which the holiday belongs.</param>
        /// <param name="branchId">The branch to which the holiday belongs.</param>
        /// <param name="holidayId">The unique identifier of the holiday to delete.</param>
        /// <param name="ct">Cancellation token to stop the operation.</param>
        /// <returns>
        /// Returns <c>204 No Content</c> when the deletion is successful,
        /// or an appropriate error response when validation or permission checks fail.
        /// </returns>
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] Guid companyId, [FromQuery] short branchId, [FromQuery] short holidayId, CancellationToken ct = default)
        {
            if (holidayId <= 0)
                return BadRequest("Invalid holidayId.");
            
            var userId = _user.UserIdInt();
            
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.Holidays.HolidayDelete))
                return Forbid("You do not have permission to delete holiday master data.");
            
            await _service.DeleteHolidays(holidayId, userId, companyId, branchId, ct);
            
            AppLogger.Warn($"[HolidayController] Holiday {holidayId} deleted by User={userId}");

            return Ok(new { message = "Holiday deleted successfully." });
        }        
    }
}
