using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing language data records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/language-data")]
    [ApiController]
    public class LanguageDataController : ControllerBase
    {
        private readonly ILanguageDataService _languageDataService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        /// <summary>
        /// Initializes a new instance of the LanguageDataController.
        /// </summary>
        /// <param name="languageDataService">Service for language data operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public LanguageDataController(ILanguageDataService languageDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator)
        {
            _languageDataService = languageDataService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
        }
       

        /// <summary>
        /// Creates a new language data record for the current user.
        /// </summary>
        /// <param name="dto">Language data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateLanguageDataAsync([FromBody] LanguageDatumInDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            await _permissionValidator.ValidatePermissionAsync(userId, dto.UserId, "language data", "create", ct);
            dto.CreatedBy = userId;

            try
            {
                var result = await _languageDataService.CreateLanguageDataAsync(dto, userId, ct);
                return result ? Ok("Language data created successfully.") : StatusCode(500, "Language data creation failed.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error creating language data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Updates an existing language data record for the current user.
        /// </summary>
        /// <param name="dto">Language data transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateLanguageDataAsync([FromBody] LanguageDatumInDto dto, CancellationToken ct)
        {
           
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            await _permissionValidator.ValidatePermissionAsync(userId, dto.UserId, "language data", "update", ct);

            dto.EditedBy = userId;

            try
            {
                var result = await _languageDataService.UpdateLanguageDataAsync(dto, userId, ct);
                return result ? Ok("Language data updated successfully.") : StatusCode(500, "Language data update failed.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error updating language data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Deletes (soft delete) a language data record by ID for the current user.
        /// </summary>
        /// <param name="languageDataId">ID of the language data record to delete. Must be greater than zero.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if languageDataId is invalid, 401 Unauthorized if user is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{languageDataId}")]
        public async Task<IActionResult> DeleteLanguageData(
            int languageDataId,
            [FromQuery] string reason,
            CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            if (languageDataId <= 0)
            {
                AppLogger.Warn("[Controller] Invalid languageDataId received.");
                return BadRequest("Invalid languageDataId.");
            }

            try
            {
                var result = await _languageDataService.DeleteLanguageDataAsync(languageDataId, loggedInUserId, reason, ct);
                return result ? Ok("Language data deleted successfully.") : StatusCode(500, "Failed to delete language data.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error deleting language data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Gets a paged list of language data with optional filters (userId, languageDataId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="languageDataId">Optional language data ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (matches user name, emp code, or email).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of language data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-language-data-list")]
        public async Task<IActionResult> GetLanguageDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? languageDataId = null,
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
            if (userId.HasValue)
                await _permissionValidator.ValidatePermissionAsync(loguserId, userId??0, "language data", "view", ct);        
           else
                await _permissionValidator.ValidateUserManagementAdmin(loguserId, ct);

            var result = await _languageDataService.GetLanguageDataListPagedAsync(
                searchText,
                userId,
                languageDataId,
                isActive,
                pageNo,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
                return NotFound("No language data found matching criteria.");

            return Ok(result);
        }
        /// <summary>
        /// Updates the status of a language data record.
        /// </summary>
        /// <param name="languageDataId">The unique ID of the language data to update.</param>
        /// <param name="statusId">The new status ID to assign.</param>
        /// <param name="ct">Cancellation token for request cancellation.</param>
        /// <returns>Returns 200 OK if updated, 404 if not found, or 400 for invalid input.</returns>
        [HttpPut("update-status/{languageDataId}/{statusId}")]
        public async Task<IActionResult> UpdateLanguageDataStatus(int languageDataId, int statusId, CancellationToken ct)
        {
            if (languageDataId <= 0 || statusId <= 0)
                return BadRequest("Invalid languageDataId or statusId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

          
            var languageData = await _languageDataService.GetLanguageDataListAsync(userId,null, languageDataId, null, null);
            var targetUserId = languageData.Items.ToList().FirstOrDefault()?.UserId ?? 0;

        
            await _permissionValidator.ValidatePermissionAsync(
                userId,
                targetUserId,
                "language data",
                "Approve",
                ct);

            try
            {
                var result = await _languageDataService.UpdateLanguageDataStatus(languageDataId, statusId, userId, ct);

                return result
                    ? Ok("LanguageData status updated successfully.")
                    : StatusCode(500, "Failed to update language data status.");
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
