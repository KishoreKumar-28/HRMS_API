using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrivingDataController : ControllerBase
    {
        private readonly IDrivingDataService _drivingDataService;
        private readonly CurrentUserAccessor _user;

        public DrivingDataController(IDrivingDataService drivingDataService, CurrentUserAccessor user)
        {
            _drivingDataService = drivingDataService;
            _user = user;
        }

        [HttpGet("GetAllDrivingData")]
        public async Task<IActionResult> GetDrivingDataList(CancellationToken ct, int? userId = null, int? dlId = null, bool? isActive = null)
        {
            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");
            if (dlId.HasValue && dlId <= 0)
                return BadRequest("dlId must be greater than zero.");

            var result = await _drivingDataService.GetDrivingDataListAsync(userId, dlId, isActive, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateDrivingDataAsync([FromBody] DrivingDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid driving data input.");
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required.");

            try
            {
                var result = await _drivingDataService.CreateDrivingDataAsync(dto, ct);
                return result ? Ok("Driving data created successfully.") : StatusCode(500, "Driving data creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateDrivingDataAsync([FromBody] DrivingDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid driving data input.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                return BadRequest("EditedBy is required.");

            try
            {
                var result = await _drivingDataService.UpdateDrivingDataAsync(dto, ct);
                return result ? Ok("Driving data updated successfully.") : StatusCode(500, "Driving data update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{dlId}")]
        public async Task<IActionResult> DeleteDrivingData(int dlId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (dlId <= 0 || deletedBy <= 0)
                return BadRequest("Invalid driving licence id or deletedBy.");

            try
            {
                var result = await _drivingDataService.DeleteDrivingDataAsync(dlId, deletedBy, reason, ct);
                return result ? Ok("Driving data deleted successfully.") : StatusCode(500, "Failed to delete driving data.");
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
