using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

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
        public async Task<IActionResult> GetDrivingDataList(
     CancellationToken ct,
     int? dlId = null,
     bool? isActive = null,
     int? userId = null,
     string? searchText = null,  
     int pageNo = 1,
     int pageSize = 10)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var result = await _drivingDataService.GetDrivingDataListAsync(
                loggedInUserId,          
                userId,
                dlId,
                isActive,
                searchText,               
                pageNo,
                pageSize,
                ct);

            AppLogger.Info($"[Controller] UserId={loggedInUserId} fetched driving data. " +
                           $"Count={result.Items.Count()} / Total={result.TotalCount}, " +
                           $"PageNo={pageNo}, PageSize={pageSize}");

            return Ok(result);
        }



        [HttpPost("create")]
        public async Task<IActionResult> CreateDrivingDataAsync([FromBody] DrivingDatumInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            dto.CreatedBy = loggedInUserId;
            dto.UserId = loggedInUserId;

            try
            {
                var result = await _drivingDataService.CreateDrivingDataAsync(dto, loggedInUserId, ct);
                return result ? Ok("Driving data created successfully.") : StatusCode(500, "Driving data creation failed.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error creating driving data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateDrivingDataAsync([FromBody] DrivingDatumInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            dto.EditedBy = loggedInUserId;

            try
            {
                var result = await _drivingDataService.UpdateDrivingDataAsync(dto, loggedInUserId, ct);
                return result ? Ok("Driving data updated successfully.") : StatusCode(500, "Driving data update failed.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error updating driving data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{dlId}")]
        public async Task<IActionResult> DeleteDrivingData(int dlId, [FromQuery] string reason, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            if (dlId <= 0)
            {
                AppLogger.Warn("[Controller] Invalid dlId received.");
                return BadRequest("Invalid driving license id.");
            }

            try
            {
                var result = await _drivingDataService.DeleteDrivingDataAsync(dlId, loggedInUserId, reason, ct);
                return result ? Ok("Driving data deleted successfully.") : StatusCode(500, "Failed to delete driving data.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error deleting driving data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }
    }
}
