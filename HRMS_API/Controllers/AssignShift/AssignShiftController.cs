using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using System.Security;

namespace HRMS_API.Controllers.AssignShiftController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AssignShiftController : ControllerBase
    {
        private readonly IAssignShiftService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public AssignShiftController(
            IAssignShiftService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AssignShiftDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Request body is empty.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to assign shifts.");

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
        public async Task<IActionResult> Update([FromBody] UpdateAssignShiftDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            if (dto == null || dto.UserId <= 0 || dto.ShiftId <= 0 || dto.ShiftDate == default)
                return BadRequest("Invalid input.");

            // Permission check
            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to update shifts.");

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
        public async Task<IActionResult> Get([FromQuery] int? assignShiftId, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            // Permission check (ViewUsers permission required)
            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ViewUsers, cancellationToken))
                throw new SecurityException("You do not have permission to view assigned shifts.");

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
        public async Task<IActionResult> Delete([FromQuery] int assignShiftId, CancellationToken cancellationToken = default)
        {
            if (assignShiftId <= 0)
                return BadRequest("Invalid AssignShiftId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            // Permission check
            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to delete shifts.");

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
        public async Task<IActionResult> UploadExcel([FromForm] UploadExcelDto uploadDto, CancellationToken cancellationToken = default)
        {
            if (uploadDto.File == null || uploadDto.File.Length == 0)
                return BadRequest("No file uploaded.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            // Permission check
            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to upload shifts.");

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
