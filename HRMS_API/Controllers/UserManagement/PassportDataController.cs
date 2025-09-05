using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassportDataController : ControllerBase
    {
        private readonly IPassportDataService _passportDataService;
        private readonly CurrentUserAccessor _user;

        public PassportDataController(IPassportDataService passportDataService, CurrentUserAccessor user)
        {
            _passportDataService = passportDataService;
            _user = user;
        }

        [HttpGet("GetAllPassportData")]
        public async Task<IActionResult> GetPassportDataList(CancellationToken ct, int? userId = null, int? passportId = null, bool? isActive = null)
        {
            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");
            if (passportId.HasValue && passportId <= 0)
                return BadRequest("passportId must be greater than zero.");

            var result = await _passportDataService.GetPassportDataListAsync(userId, passportId, isActive, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePassportDataAsync([FromBody] PassportDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid passport data input.");
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required.");

            try
            {
                var result = await _passportDataService.CreatePassportDataAsync(dto, ct);
                return result ? Ok("Passport data created successfully.") : StatusCode(500, "Passport data creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePassportDataAsync([FromBody] PassportDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid passport data input.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                return BadRequest("EditedBy is required.");

            try
            {
                var result = await _passportDataService.UpdatePassportDataAsync(dto, ct);
                return result ? Ok("Passport data updated successfully.") : StatusCode(500, "Passport data update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{passportId}")]
        public async Task<IActionResult> DeletePassportData(int passportId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (passportId <= 0 || deletedBy <= 0)
                return BadRequest("Invalid passportId or deletedBy.");

            try
            {
                var result = await _passportDataService.DeletePassportDataAsync(passportId, deletedBy, reason, ct);
                return result ? Ok("Passport data deleted successfully.") : StatusCode(500, "Failed to delete passport data.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
