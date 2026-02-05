using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Printing;
using System.Security;
using System.Threading;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing personal data records.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 400 for bad requests, 404 for not found, and 500 for internal errors.
    /// </remarks>
   
    [Authorize]
    [Route("api/personal-data")]
    [ApiController]
    public class PersonalDataController : ControllerBase
    {
        private readonly IPersonalDataService _personalDataService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PersonalDataController"/> class.
        /// </summary>
        /// <param name="personalDataService">Service for managing personal data operations.</param>
        /// <param name="user">Accessor for retrieving the current logged-in user context.</param>
        /// <param name="options">Provides access to configured permission settings.</param>
        /// <param name="userPermissionValidator">Validator for checking user roles and permission access.</param>
        /// <param name="userManagementService">Service for fetching user management-related data.</param>
        public PersonalDataController(IPersonalDataService personalDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator userPermissionValidator, IUserManagementService userManagementService)
        {
            _personalDataService = personalDataService;
            _user = user;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
            _userManagementService= userManagementService;
        }

        
        /// <summary>
        /// Creates a new personal data record.
        /// </summary>
        /// <param name="dto">Personal data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 201 Created on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> CreatePersonalData([FromBody] PersonalDatumInDto dto, CancellationToken ct)
        {
            AppLogger.Info("User Personal data creation initiated.");
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            if(dto== null)
                return BadRequest("Invalid personal data.");
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if(dto.UserId <= 0)
                    return BadRequest("Invalid user ID in personal data.");
                //if(dto.UserId!=userId)
                //    throw new InvalidOperationException("Super admin cannot create or modify other users’ personal data.");
                return await CreatePersonalDataAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserCreate, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");
                
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create personal data of users for your own company.");

                return await CreatePersonalDataAsync(dto, ct);
            }
            throw new ForbiddenException("You do not have permission to create personal data of users.");
        }

        private async Task<IActionResult> CreatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct)
        {
            var result = await _personalDataService.CreatePersonalDataAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "User  personal data created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "User personal data creation failed.");
        }

        /// <summary>
        /// Updates an existing personal data record.
        /// </summary>
        /// <param name="dto">Personal data transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> UpdatePersonalData([FromBody] PersonalDatumInDto dto, CancellationToken ct)
        {
            AppLogger.Info("User Personal data update initiated.");
            var userId = _user.UserIdInt();
            if (userId <= 0)           
                return Unauthorized("Invalid user information in token.");
            if (dto == null)
                return BadRequest("Invalid personal data.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (dto.UserId <= 0)
                    return BadRequest("Invalid user ID in personal data.");
                //if (dto.UserId != userId)
                //    throw new ForbiddenException("Super admin cannot create or modify other users’ personal data.");
                return await UpdatePersonalDataAsync(dto, ct);
              
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserUpdate, ct))
            {
                var targetData = await _personalDataService.GetPersonalDataListAsync(null, dto.PersonalId, true, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Personal data {dto.PersonalId} not found.");
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");
                if (targetDto == null || targetDto.UserId != dto.UserId)
                    throw new ForbiddenException("personal data does not belong to the specified user.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update personal data of users for your own company.");

                return await UpdatePersonalDataAsync(dto, ct);
            }
            throw new ForbiddenException("You do not have permission to update personal data of users.");
        }

        private async Task<IActionResult> UpdatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct)
        {
            var result = await _personalDataService.UpdatePersonalDataAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "User personal data updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "User  personal data update failed.");
        }

        /// <summary>
        /// Deletes (soft delete) a personal data record by ID.
        /// </summary>
        /// <param name="personalId">ID of the personal data record to delete.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{personalId}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeletePersonalData(
    int personalId,
    [FromQuery] string reason,
    CancellationToken ct)
        {
            AppLogger.Info("User Personal data delete initiated.");
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetPersonalData = await _personalDataService.GetPersonalDataListAsync(null, personalId, true, ct);
                if (targetPersonalData == null || !targetPersonalData.Any())
                    return NotFound($"Personal data {personalId} not found.");
                var dto = targetPersonalData.First();
                if (dto.UserId <= 0)
                    return BadRequest("Invalid user ID in personal data.");
                if (dto.UserId != userId)
                    throw new ForbiddenException("Super admin cannot delete other users’ personal data.");
                return await DeletePersonalDataAsync(personalId, userId, reason, ct);
                
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserDelete, ct))
            {
                var targetPersonalData = await _personalDataService.GetPersonalDataListAsync(null,personalId,true, ct);
                if (targetPersonalData == null || !targetPersonalData.Any())
                    return NotFound($"Personal data {personalId} not found.");
                var dto = targetPersonalData.First();
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete personal data of users for your own company.");

                return await DeletePersonalDataAsync(personalId, userId, reason, ct);
            }
            throw new ForbiddenException("You do not have permission to delete personal data of users.");

        }

        private async Task<IActionResult> DeletePersonalDataAsync(int personalId,int deletedBy, string reason, CancellationToken ct)
        {
            var result = await _personalDataService.DeletePersonalDataAsync(personalId, deletedBy, reason, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "User created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "User creation failed.");
        }
        /// <summary>
        /// Gets a paged list of personal data with optional filters (userId, personalId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="personalId">Optional personal ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (matches name, short name, email, country of birth, place of birth, etc.).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of personal data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-personal-data-list")]
        public async Task<IActionResult> GetPersonalDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? personalId = null,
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
                return await GetPersonalDataListPagedAsync(
                    searchText,
                    userId,
                    personalId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);
            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                if (personalId.HasValue)
                {
                    var targetData = await _personalDataService.GetPersonalDataListAsync(null, personalId, true, ct);
                    var dto = targetData?.FirstOrDefault();

                    if (dto == null)
                        return NotFound($"Personal data {personalId} not found.");

                    var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User {dto.UserId} not found.");
                  
                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view personal data of users in your own company.");

                    return await GetPersonalDataListPagedAsync(
                   searchText,
                   dto.UserId,
                   personalId,
                   isActive,
                   pageNo,
                   pageSize,
                   ct);

                }
                // Normal case — filter by company users
                var companyUsers = await _userManagementService.GetUserListAsync(loggedCompanyId, null, null, null, null, null, null, true, ct);
                var companyUserIds = companyUsers.Select(u => u.UserId).ToList();

                var result = await _personalDataService.GetPersonalDataListPagedAsync(
                    searchText,
                    userId,
                    personalId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

                // Filter backend results (only same-company users)
                var filteredItems = result.Items.Where(r => companyUserIds.Contains(r.UserId)).ToList();
                var filteredResult = new PagedResult<PersonalDataDto>
                {
                    Items = filteredItems,
                    TotalCount = filteredItems.Count,   // You can also keep result.TotalCount if you want original count
                    PageNo = result.PageNo,
                    PageSize = result.PageSize
                };

             
                return Ok(filteredResult);

            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId.HasValue && userId.Value != loguserId)
                    throw new ForbiddenException("You are only allowed to view your own personal data.");

                if (personalId.HasValue)
                {
                    var personalData = await _personalDataService.GetPersonalDataListAsync(null, personalId, true, ct);
                    var dto = personalData?.FirstOrDefault();
                    if (dto == null)
                        return NotFound($"Personal data {personalId} not found.");
                    if (dto.UserId != loguserId)
                        throw new ForbiddenException("You are only allowed to view your own personal data.");
                }

               return await GetPersonalDataListPagedAsync(
                    searchText,
                    loguserId,
                    personalId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

                
            }
            throw new ForbiddenException("You do not have permission to view personal data of users.");

        }

        private async Task<IActionResult> GetPersonalDataListPagedAsync(string? searchText,
    int? userId,
    int? personalId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var result = await _personalDataService.GetPersonalDataListPagedAsync(
                    searchText,
                    userId,
                    personalId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);
            return Ok(result);
        }

    }
}
