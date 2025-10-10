using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.Threading;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing marital data records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    /// 
    [Authorize]
    [Route("api/marital-data")]
    [ApiController]
    public class MaritalDataController : ControllerBase
    {
        private readonly IMaritalDataService _maritalDataService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        /// <summary>
        /// Initializes a new instance of the MaritalDataController.
        /// </summary>
        /// <param name="maritalDataService">Service for marital data operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public MaritalDataController(IMaritalDataService maritalDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _maritalDataService = maritalDataService;
            _user = user;
            _options = options.Value;
        }

        /// <summary>
        /// Create Marital Data (HR or Self)
        /// </summary>
        /// <param name="dto">Marital data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct)
        {
            AppLogger.Info($"Attempting to create marital data for user {dto?.UserId}");

            if (dto == null)
                return BadRequest("Invalid marital data input.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                await _maritalDataService.CreateMaritalDataAsync(dto, userId);
                AppLogger.Info($"HR user {userId} created marital data for user {dto.UserId}");
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId != userId)
                    return Forbid("You are not allowed to create marital data for another user.");

                await _maritalDataService.CreateMaritalDataAsync(dto, userId);
                AppLogger.Info($"User {userId} created own marital data.");
            }
            else
            {
                AppLogger.Warn($"User {userId} attempted to create marital data without sufficient permissions.");
                return Forbid("You do not have permission to create marital data.");
            }

            return StatusCode(StatusCodes.Status201Created, "Marital data created successfully.");
        }
        /// <summary>
        /// Updates an existing Marital Data (HR or Self)
        /// </summary>
        /// <param name="dto">Marital data transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct)
        {
            AppLogger.Info($"Attempting to update marital data for user {dto?.UserId}");

            if (dto == null)
                return BadRequest("Invalid marital data input.");

            if (dto.MaritalInfoId <= 0)
                return BadRequest("Valid MaritalInfoId is required.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                await _maritalDataService.UpdateMaritalDataAsync(dto, userId);
                AppLogger.Info($"HR user {userId} updated marital data for employee {dto.UserId}.");
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId != userId)
                    return Forbid("You can only update your own marital data.");

                await _maritalDataService.UpdateMaritalDataAsync(dto, userId);
                AppLogger.Info($"User {userId} updated own marital data.");
            }
            else
            {
                return Forbid("You do not have permission to update marital data.");
            }

            return Ok(new { Message = "Marital data updated successfully." });
        }
        /// <summary>
        /// Delete Marital Data (HR or Self)
        /// </summary>
        /// <param name="maritalInfoId">ID of the marital data record to delete. Must be greater than zero.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if maritalInfoId is invalid, 401 Unauthorized if user is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{maritalInfoId}")]
        public async Task<IActionResult> DeleteMaritalData(int maritalInfoId, CancellationToken ct)
        {
            if (maritalInfoId <= 0)
                return BadRequest("Invalid maritalInfoId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            {
                await _maritalDataService.DeleteMaritalDataAsync(maritalInfoId, userId);
                AppLogger.Info($"HR user {userId} deleted marital data (ID: {maritalInfoId}).");
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            {
                await _maritalDataService.DeleteMaritalDataAsync(maritalInfoId, userId);
                AppLogger.Info($"User {userId} deleted own marital data (ID: {maritalInfoId}).");
            }
            else
            {
                return Forbid("You do not have permission to delete marital data.");
            }

            return NoContent();
        }
        /// <summary>
        /// Gets a paged list of marital data with optional filters (userId, maritalId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="maritalId">Optional marital ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (e.g., user name, emp code, or email).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of marital data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-marital-data-list")]
        public async Task<IActionResult> GetMaritalDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? maritalId = null,
            bool? isActive = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null)
        {
            var loguserId = _user.UserIdInt();
            if (loguserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(loguserId, _options.UserManagement.ManageUsers))
            {
                throw new ForbiddenException("You do not have permission to view marital data.");
            }
            else if (await _user.HasPermissionAsync(loguserId, _options.UserManagement.ViewUsers))
            {
                if (userId != loguserId)
                {
                    throw new ForbiddenException("You are only allowed to view marital data for your own account.");
                }
            }
            
            var result = await _maritalDataService.GetMaritalDataListPagedAsync(
                searchText,
                userId,
                maritalId,
                isActive,
                pageNo,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
                return NotFound("No marital data found matching criteria.");

            return Ok(result);
        }

    }
}
