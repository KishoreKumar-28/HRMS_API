using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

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
                return Unauthorized("Invalid user.");

            dto.FromDate = dto.FromDate.ToUniversalTime().Date;
            dto.ToDate = dto.ToDate.ToUniversalTime().Date;

            if (dto.FromDate > dto.ToDate)
                return BadRequest("FromDate must be earlier than or equal to ToDate.");

            try
            {
                await _service.AddAssignShift(dto, userId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, new { message = "Shifts assigned successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                AppLogger.Error("[AssignShift/Add] Unexpected error", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "Error while assigning shift.");
            }
        }

        [HttpPut]
        [Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] UpdateAssignShiftDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            if (dto == null || dto.UserId <= 0 || dto.ShiftId <= 0 || dto.ShiftDate == default)
                return BadRequest("Invalid input.");

            try
            {
                dto.ShiftDate = dto.ShiftDate.ToUniversalTime();
                await _service.UpdateAssignShift(dto, userId, cancellationToken);
                return Ok(new { message = "Shift updated successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                AppLogger.Error("[AssignShift/Update] Unexpected error", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "Error updating shift.");
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? assignShiftId, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _service.GetAssignShifts(assignShiftId, cancellationToken);

                return Ok(new
                {
                    Success = true,
                    Message = data.Any() ? "Records retrieved successfully." : "No records found.",
                    Data = data
                });
            }
            catch (Exception ex)
            {
                AppLogger.Error("[AssignShift/Get] Unexpected error", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "Error fetching data.");
            }
        }

        [HttpDelete]
        [Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int assignShiftId, CancellationToken cancellationToken = default)
        {
            if (assignShiftId <= 0)
                return BadRequest("Invalid AssignShiftId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            try
            {
                await _service.DeleteAssignShift(assignShiftId, userId, cancellationToken);
                return NoContent();
            }
            catch (Exception ex)
            {
                AppLogger.Error("[AssignShift/Delete] Unexpected error", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting shift.");
            }
        }

        [HttpPost("upload-excel")]
        [Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UploadExcel([FromForm] UploadExcelDto uploadDto, CancellationToken cancellationToken = default)
        {
            if (uploadDto.File == null || uploadDto.File.Length == 0)
                return BadRequest("No file uploaded.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            try
            {
                await _service.BulkUploadAssignShiftsFromExcelFile(uploadDto, userId, cancellationToken);

                return Ok(new
                {
                    message = "Shifts imported successfully."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                AppLogger.Error("[Excel Upload] Unexpected error", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "Error processing Excel file.");
            }
        }

    }
}
