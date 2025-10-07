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
        public async Task<IActionResult> Add([FromBody] HolidaysDto dto, CancellationToken cancellationToken = default)
        {
            AppLogger.Info($"Attempting to add Holiday: {dto.HolidayName}");

            if (dto == null)
                return BadRequest("Invalid holiday data.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            if (!await _user.HasPermissionAsync(userId, _options.Holidays.HolidayHrManage))
            {
                AppLogger.Warn($"User {userId} attempted to add a holiday without permission.");
                return Forbid("You do not have permission to manage holiday master data.");
            }
            var companyId = _user.CompanyId();
            if(companyId == Guid.Empty)
            {
                return BadRequest("companyId not found.");
            }
            await _service.AddHoliday(dto, userId, companyId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]        
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] HolidaysDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            if (!await _user.HasPermissionAsync(userId, _options.Holidays.HolidayHrManage))
            {
                AppLogger.Warn($"User {userId} attempted to update a holiday without permission.");
                return Forbid("You do not have permission to manage holiday master data.");
            }
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found.");
            }
            await _service.UpdateHoliday(dto, userId, companyId, cancellationToken);
            return Ok();
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetHolidayList([FromQuery] string? holidayTypeFilter = null, [FromQuery] int? year = null, CancellationToken cancellationToken = default)
        {
            var holidays = await _service.GetHolidays(holidayTypeFilter, year, cancellationToken);
            if(holidays == null)
            {
                return NotFound("No holidays found.");
            }
            return Ok(holidays);
        }

        [HttpDelete]
        [Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] short holidayId, CancellationToken cancellationToken = default)
        {
            if (holidayId <= 0)
            {
                return BadRequest("Invalid holiday ID.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            if (!await _user.HasPermissionAsync(userId, _options.Holidays.HolidayHrManage))
            {
                AppLogger.Warn($"User {userId} attempted to delete a holiday without permission.");
                return Forbid("You do not have permission to delete holiday master data.");
            }

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found.");
            }
            await _service.DeleteHolidays(holidayId, userId, companyId, cancellationToken);
            return NoContent();
        }
    }
}
