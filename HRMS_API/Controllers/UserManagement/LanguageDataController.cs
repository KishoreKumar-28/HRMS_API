using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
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
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageDataController"/>.
        /// </summary>
        /// <param name="languageDataService">Service for language data operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Strongly-typed permission settings from configuration.</param>
        /// <param name="permissionValidator">Service to validate user permission roles such as super admin.</param>
        /// <param name="userManagementService">Service for user management operations (e.g., retrieving users).</param>
        public LanguageDataController(ILanguageDataService languageDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator, IUserManagementService userManagementService)
        {
            _languageDataService = languageDataService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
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
            if (dto == null)
                return BadRequest("Invalid language data.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (dto.UserId <= 0)
                    return BadRequest("Invalid user ID in language data.");
                if (dto.UserId != userId)
                    throw new ForbiddenException("You do not have permission to create language data of users.");

                return await CreateLanguageData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create language data of users for your own company.");

                return await CreateLanguageData(dto,userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");
                if (targetUser.UserId != userId)
                    throw new ForbiddenException("You can only create language data for your own profile.");

                return await CreateLanguageData(dto, userId, ct);
            }
            throw new ForbiddenException("You do not have permission to create language data of users.");

        }

        private async Task<IActionResult> CreateLanguageData(LanguageDatumInDto dto, int userId, CancellationToken ct = default)
        {
            var result = await _languageDataService.CreateLanguageDataAsync(dto, userId, ct);
            return result ? Ok("Language data created successfully.") : StatusCode(500, "Language data creation failed.");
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
            if (dto == null)
                return BadRequest("Invalid language data.");
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (dto.UserId <= 0)
                    return BadRequest("Invalid user ID in language data.");
                var targetData = await _languageDataService.GetLanguageDataListPagedAsync(null, null, dto.LanguageDataId, null, null, null, ct);
                var targetDto = targetData?.Items.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"language data {dto.LanguageDataId} not found.");

                if (dto.UserId != userId || targetDto.UserId != userId)
                    throw new ForbiddenException("You do not have permission to update other user language data of users.");
                return await UpdateLanguageData(dto, userId, ct);
            }

            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
            {
                var targetData = await _languageDataService.GetLanguageDataListPagedAsync(null,dto.UserId,dto.LanguageDataId,null,null,null,ct);
                var targetDto = targetData?.Items.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"language data {dto.LanguageDataId} not found.");

                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if (targetDto == null || targetDto.UserId != dto.UserId)
                    throw new ForbiddenException("Language data does not belong to the specified user.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update language data of users for your own company.");

                return await UpdateLanguageData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf, ct))
            {
                var targetData = await _languageDataService.GetLanguageDataListPagedAsync(null, null, dto.LanguageDataId, null, null, null, ct);
                var targetDto = targetData?.Items.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"language data {dto.LanguageDataId} not found.");

                if (dto.UserId != userId || targetDto.UserId!= userId)
                    throw new ForbiddenException("You can only update of your own language profile.");

                return await UpdateLanguageData(dto, userId, ct);
            }
            throw new ForbiddenException("You do not have permission to update language data of users.");

        }

        private async Task<IActionResult> UpdateLanguageData(LanguageDatumInDto dto, int userId, CancellationToken ct = default)
        {
            var result = await _languageDataService.UpdateLanguageDataAsync(dto, userId, ct);
            return result ? Ok("Language data updated successfully.") : StatusCode(500, "Language data update failed.");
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
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _languageDataService.GetLanguageDataListPagedAsync(null, null, languageDataId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Language data with ID {languageDataId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in language data.");
                if (targetDto.UserId != userId)
                    throw new ForbiddenException("Super admin no need to delete other user language data.");

                return await DeleteLanguageDataAsync(languageDataId, userId, reason, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct))
            {
                var targetData = await _languageDataService.GetLanguageDataListPagedAsync(null, null, languageDataId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Language data with ID {languageDataId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in language data.");
                var targetUser = await _userManagementService.GetUserByIdAsync(targetDto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {targetDto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete language data of users for your own company.");

                return await DeleteLanguageDataAsync(languageDataId, userId, reason, ct);
            }
            throw new ForbiddenException("You do not have permission to delete language data of users.");
        }

        private async Task<IActionResult> DeleteLanguageDataAsync(int languageDataId, int loggedInUserId, string reason, CancellationToken ct)
        {
            var result = await _languageDataService.DeleteLanguageDataAsync(languageDataId, loggedInUserId, reason, ct);
            return result ? Ok("Language data deleted successfully.") : StatusCode(500, "Failed to delete language data.");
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
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(loguserId, ct))
            {
                return await GetLanguageDataListPagedAsync(
               searchText,
               userId,
               languageDataId,
               isActive,
               pageNo,
               pageSize,
               ct);
            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                if (languageDataId.HasValue)
                {
                    var targetData = await _languageDataService.GetLanguageDataListPagedAsync(null, null, languageDataId, null, null, null, ct);
                    var targetDto = targetData?.Items?.FirstOrDefault();

                    if (targetDto == null)
                        return NotFound($"Language data {languageDataId} not found.");

                    var targetUser = await _userManagementService.GetUserByIdAsync(targetDto.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view language data of users in your own company.");

                            return await GetLanguageDataListPagedAsync(
                       searchText,
                       targetUser.UserId,
                       languageDataId,
                       isActive,
                       pageNo,
                       pageSize,
                       ct);
                }
                // Normal case — filter by company users
                var companyUsers = await _userManagementService.GetUserListAsync(loggedCompanyId, null, null, null, null, null, null, true, ct);
                var companyUserIds = companyUsers.Select(u => u.UserId).ToList();

                var result = await _languageDataService.GetLanguageDataListPagedAsync(
                searchText,
                userId,
                languageDataId,
                isActive,
                pageNo,
                pageSize,
                ct);

                // Filter backend results (only same-company users)
                var filteredItems = result.Items.Where(r => companyUserIds.Contains((int)r.UserId)).ToList();


                var filteredResult = new PagedResult<LanguageDataDto>
                {
                    Items = (IEnumerable<LanguageDataDto>)filteredItems,
                    TotalCount = filteredItems.Count,   // You can also keep result.TotalCount if you want original count
                    PageNo = result.PageNo,
                    PageSize = result.PageSize
                };

                return Ok(filteredResult);

            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId.HasValue && userId.Value != loguserId)
                    throw new ForbiddenException("You are only allowed to view your own language data.");
                return await GetLanguageDataListPagedAsync(
                    searchText,
                    loguserId,
                    languageDataId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

            }
            throw new ForbiddenException("You do not have permission to view language data of users.");

        }

        private async Task<IActionResult> GetLanguageDataListPagedAsync(
    string? searchText,
    int? userId,
    int? languageDataId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var result = await _languageDataService.GetLanguageDataListPagedAsync(
               searchText,
               userId,
               languageDataId,
               isActive,
               pageNo,
               pageSize,
               ct);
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


            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (targetUserId <= 0)
                    return BadRequest("Invalid user ID in for approval language data.");
                if (targetUserId != userId)
                    throw new ForbiddenException("You do not have permission to approve language data of  other users.");

                return await UpdateLanguageDataStatus(languageDataId, statusId, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
            {
                var targetData = await _languageDataService.GetLanguageDataListAsync(userId, null, languageDataId, null, null);
                var targetDto = targetData?.Items.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Language data {languageDataId} not found.");

                var targetUser = await _userManagementService.GetUserByIdAsync(targetDto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User not found.");


                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update language data of users for your own company.");

                return await UpdateLanguageDataStatus(languageDataId, statusId, userId, ct);
            }

            throw new ForbiddenException("You do not have permission to approve language data of  other users.");

        }

        private async Task<IActionResult> UpdateLanguageDataStatus(
    int languageDataId,
    int statusId,
    int userId,
    CancellationToken ct = default)
        {
            var result = await _languageDataService.UpdateLanguageDataStatus(languageDataId, statusId, userId, ct);

            return result
                ? Ok("LanguageData status updated successfully.")
                : StatusCode(500, "Failed to update language data status.");
        }


    }
}
