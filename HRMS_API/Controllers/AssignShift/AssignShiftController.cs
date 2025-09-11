using HRMS_Application.Interfaces.AssignShift;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.AssignShiftController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AssignShiftController : ControllerBase
    {
        private readonly IAssignShiftService _service;
        private readonly CurrentUserAccessor _user;

        public AssignShiftController(IAssignShiftService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] AssignShiftDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Request body is empty.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            try
            {
                await _service.AddAssignShift(dto, userId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, new { message = "Shift assigned successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while assigning shift.");
            }
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
     [FromQuery] int userId,
     [FromQuery] short shiftId,
     [FromQuery] DateTime effectiveFrom,
     [FromQuery] DateTime effectiveTo,
     CancellationToken cancellationToken = default)
        {
            var loggedInUserId = _user.UserIdInt();
            if (loggedInUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (userId <= 0)
                return BadRequest("Query parameter 'userId' must be greater than 0.");

            if (shiftId <= 0)
                return BadRequest("Query parameter 'shiftId' must be greater than 0.");

            if (effectiveFrom > effectiveTo)
                return BadRequest("'effectiveFrom' date cannot be later than 'effectiveTo' date.");

            var dto = new UpdateAssignShiftDto
            {
                UserId = userId,
                ShiftId = shiftId,
                EffectiveFrom = effectiveFrom,
                EffectiveTo = effectiveTo
            };

            try
            {
                await _service.UpdateAssignShift(dto, loggedInUserId, cancellationToken);
                return Ok(new { message = "Shift(s) updated successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while updating the shift(s)." });
            }
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? assignShiftId, CancellationToken cancellationToken = default)
        {


            var data = await _service.GetAssignShifts(assignShiftId, cancellationToken);

            if (data == null || !data.Any())
            {
                return Ok(new
                {
                    Success = true,
                    Message = "No records found.",
                    Data = new List<object>()
                });
            }

            return Ok(new
            {
                Success = true,
                Message = "Records retrieved successfully.",
                Data = data
            });
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int assignShiftId, CancellationToken cancellationToken = default)
        {
            if (assignShiftId <= 0)
                return BadRequest("Invalid AssignShiftId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            await _service.DeleteAssignShift(assignShiftId, userId, cancellationToken);
            return NoContent();
        }
    }
}
