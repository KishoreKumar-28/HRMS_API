using HRMS_Application.Interfaces.HolidayService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Holidays;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.HolidayController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayController : ControllerBase
    {
        private readonly IHolidayService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public HolidayController(IHolidayService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        [HttpPost]        
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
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

            var tokenCompanyId = _user.CompanyId();
            var tokenBranchId = (short)_user.BranchId();
            var userId = _user.UserIdInt();

            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (dto.CompayId == Guid.Empty || dto.CompayId != tokenCompanyId)
                return Unauthorized("Company mismatch between token and request.");

            if (dto.BranchId <= 0 || dto.BranchId != tokenBranchId)
                return Unauthorized("Branch mismatch between token and request.");
            
            if (!await _user.HasPermissionAsync(userId, _options.Holidays.HolidayHrManage))
                return Forbid("You do not have permission to manage holiday master data.");

            await _service.AddHoliday(dto, userId, ct);

            AppLogger.Info($"[HolidayController] Holiday '{dto.HolidayName}' added successfully by User={userId}");
            return StatusCode(StatusCodes.Status201Created, "Holiday added successfully.");
        }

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

            var tokenCompanyId = _user.CompanyId();
            var tokenBranchId = (short)_user.BranchId();
            var userId = _user.UserIdInt();

            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (dto.CompayId == Guid.Empty || dto.CompayId != tokenCompanyId)
                return Unauthorized("Company mismatch between token and request.");

            if (dto.BranchId <= 0 || dto.BranchId != tokenBranchId)
                return Unauthorized("Branch mismatch between token and request.");

            if (!await _user.HasPermissionAsync(userId, _options.Holidays.HolidayHrManage))
                return Forbid("You do not have permission to manage holiday master data.");

            await _service.UpdateHoliday(dto, userId, ct);

            AppLogger.Info($"[HolidayController] Holiday '{dto.HolidayId}' updated successfully by User={userId}");
            return Ok("Holiday updated successfully.");
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetHolidayList(
            [FromQuery] string? holidayTypeFilter = null,
            [FromQuery] int? year = null,
            [FromQuery] string? fromDate = null,
            [FromQuery] string? toDate = null,
            CancellationToken cancellationToken = default)
        {
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (companyId == Guid.Empty)
            {
                AppLogger.Warn("[HolidayController] Invalid company ID in token.");
                return Unauthorized("Invalid company information in token.");
            }

            if (branchId <= 0)
            {
                AppLogger.Warn("[HolidayController] Invalid or missing branch ID in token.");
                return BadRequest("Branch ID is missing or invalid.");
            }

            var holidays = await _service.GetHolidays(companyId, branchId, holidayTypeFilter, year, fromDate, toDate, cancellationToken)
                            ?? Enumerable.Empty<HolidaysGetDto>();

            var holidayList = holidays.ToList();

            AppLogger.Info($"Fetched {holidayList.Count} holidays for Company={companyId}, Branch={branchId}, Year={year ?? DateTime.UtcNow.Year}");
            
            return Ok(holidayList);
        }



        [HttpGet("upcoming")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUpcomingHolidays(
            [FromQuery] int? year = null,
            CancellationToken cancellationToken = default)
        {
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (companyId == Guid.Empty)
            {
                AppLogger.Warn("[HolidayController] Invalid company ID in token.");
                return Unauthorized("Invalid company information in token.");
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



        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(short holidayId, CancellationToken ct = default)
        {
            if (holidayId <= 0)
                return BadRequest("Invalid holidayId.");

            var tokenCompanyId = _user.CompanyId();
            var tokenBranchId = (short)_user.BranchId();
            var userId = _user.UserIdInt();

            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (!await _user.HasPermissionAsync(userId, _options.Holidays.HolidayHrManage))
                return Forbid("You do not have permission to delete holiday master data.");

            await _service.DeleteHolidays(holidayId, userId, tokenCompanyId, tokenBranchId, ct);

            AppLogger.Warn($"[HolidayController] Holiday {holidayId} deleted by User={userId}");
            return NoContent();
        }
    }
}
