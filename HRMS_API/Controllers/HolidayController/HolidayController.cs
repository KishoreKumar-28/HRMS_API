using HRMS_Application.Interfaces.HolidayService;
using HRMS_Domain.Models.DTOs.Holidays;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.HolidayController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayController : ControllerBase
    {
        private readonly IHolidayService _service;
        private readonly CurrentUserAccessor _user;

        public HolidayController(IHolidayService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost]
        [Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] HolidaysDto dto, CancellationToken cancellationToken = default)
        {           
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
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
        [Authorize(Roles = "HR Manager")]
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
