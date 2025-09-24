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
    /// <summary>
    /// API endpoints for managing driving data records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Route("api/driving-data")]
    [ApiController]
    public class DrivingDataController : ControllerBase
    {
        private readonly IDrivingDataService _drivingDataService;
        private readonly CurrentUserAccessor _user;
        /// <summary>
        /// Initializes a new instance of the DrivingDataController.
        /// </summary>
        /// <param name="drivingDataService">Service for driving data operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public DrivingDataController(IDrivingDataService drivingDataService, CurrentUserAccessor user)
        {
            _drivingDataService = drivingDataService;
            _user = user;
        }
        /// <summary>
        /// Gets a paged list of driving data with optional filters (dlId, isActive).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="dlId">Optional driving license ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <returns>
        /// 200 OK with paged driving data list, 401 Unauthorized if user is invalid.
        /// </returns>
        [HttpGet("get-all-driving-data")]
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

        /// <summary>
        /// Creates a new driving data record for the current user.
        /// </summary>
        /// <param name="dto">Driving data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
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
        /// <summary>
        /// Updates an existing driving data record for the current user.
        /// </summary>
        /// <param name="dto">Driving data transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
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
        /// <summary>
        /// Deletes (soft delete) a driving data record by ID for the current user.
        /// </summary>
        /// <param name="dlId">ID of the driving data record to delete. Must be greater than zero.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if dlId is invalid, 401 Unauthorized if user is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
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

        /// <summary>
        /// Gets a paged list of driving data with optional filters (userId, dlId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="dlId">Optional driving license ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (matches user name, emp code, or email).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of driving data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-driving-data-list-paged")]
        public async Task<IActionResult> GetDrivingDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? dlId = null,
            bool? isActive = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null)
        {
            var result = await _drivingDataService.GetDrivingDataListPagedAsync(
                searchText,
                userId,
                dlId,
                isActive,
                pageNo,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
                return NotFound("No driving data found matching criteria.");

            return Ok(result);
        }

    }
}
