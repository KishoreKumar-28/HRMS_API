using HRMS_Application.Interfaces.AssignShift;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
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
        //[Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] AssignShiftDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                AppLogger.Warn($"[Controller] AddAssignShift failed: dto is null. User={_user.UserIdInt()}");
                return BadRequest("Request body is empty.");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn("[Controller] AddAssignShift unauthorized: invalid user in token.");
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                await _service.AddAssignShift(dto, userId, cancellationToken);

                AppLogger.Info($"[Controller] AssignShift approved and added for User={dto.UserId}, Shift={dto.ShiftId}, By HR Manager={userId}");

                return StatusCode(StatusCodes.Status201Created, new { message = "Shift assigned successfully." });
            }
            catch (ArgumentException ex)
            {
                AppLogger.Warn($"[Controller] AddAssignShift bad request: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                AppLogger.Warn($"[Controller] AddAssignShift conflict: {ex.Message}");
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] AddAssignShift error: {ex.Message}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while assigning shift.");
            }
        }

        [HttpPut]
        [Authorize(Roles = "HR Manager")]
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
            {
                AppLogger.Warn("[Controller] UpdateAssignShift unauthorized: invalid user in token.");
                return Unauthorized("Invalid user information in token.");
            }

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

                AppLogger.Info($"[Controller] AssignShift updated for User={userId}, Shift={shiftId}, By HR Manager={loggedInUserId}");

                return Ok(new { message = "Shift(s) updated successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                AppLogger.Warn($"[Controller] UpdateAssignShift not found: {ex.Message}");
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                AppLogger.Warn($"[Controller] UpdateAssignShift bad request: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] UpdateAssignShift error: {ex.Message}", ex);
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
                AppLogger.Warn($"[Controller] GetAssignShift returned no records. AssignShiftId={assignShiftId}");
                return Ok(new
                {
                    Success = true,
                    Message = "No records found.",
                    Data = new List<object>()
                });
            }

            AppLogger.Info($"[Controller] GetAssignShift retrieved {data.Count()} record(s). AssignShiftId={assignShiftId}");

            return Ok(new
            {
                Success = true,
                Message = "Records retrieved successfully.",
                Data = data
            });
        }

        [HttpDelete]
        [Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int assignShiftId, CancellationToken cancellationToken = default)
        {
            if (assignShiftId <= 0)
            {
                AppLogger.Warn("[Controller] DeleteAssignShift failed: invalid assignShiftId.");
                return BadRequest("Invalid AssignShiftId.");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn("[Controller] DeleteAssignShift unauthorized: invalid user in token.");
                return Unauthorized("Invalid user information in token.");
            }

            await _service.DeleteAssignShift(assignShiftId, userId, cancellationToken);

            AppLogger.Info($"[Controller] AssignShift {assignShiftId} deleted by HR Manager={userId}");

            return NoContent();
        }
    }
}
