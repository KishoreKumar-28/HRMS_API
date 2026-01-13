using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing passport data records.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 400 for bad requests, 404 for not found, and 500 for internal errors.
    /// </remarks>
    
    [Authorize]
    [Route("api/passport-data")]
    [ApiController]
    public class PassportDataController : ControllerBase
    {
        private readonly IPassportDataService _passportDataService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="PassportDataController"/> class.
        /// </summary>
        /// <param name="passportDataService">Service responsible for managing employee passport and visa-related data.</param>
        /// <param name="user">Provides access to the currently authenticated user's context and claims.</param>
        /// <param name="options">Provides access to configured permission settings.</param>
        /// <param name="permissionValidator">Validator for verifying user roles and permission access.</param>
        /// <param name="userManagementService">Service for retrieving user information and related management data.</param>
        public PassportDataController(IPassportDataService passportDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator, IUserManagementService userManagementService)
        {
            _passportDataService = passportDataService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }
        
        /// <summary>
        /// Creates a new passport data record.
        /// </summary>
        /// <param name="dto">Passport data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 201 Created on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> CreatePassportData([FromBody]PassportDatumInDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = _user.UserIdInt();
            if (userId <= 0)          
                return Unauthorized("Invalid user information in token.");
            if(dto == null)
                return BadRequest("Invalid passport data.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (dto.UserId <= 0)
                    return BadRequest("Invalid user ID in passport data.");
                if (dto.UserId != userId)
                    throw new ForbiddenException("You do not have permission to create passport data of users.");

                return await CreatePassportDataAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create passport data of users for your own company.");

                return await CreatePassportDataAsync(dto, ct);
            }
            else if(await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");
                if (targetUser.UserId != userId)
                    throw new ForbiddenException("You can only create passport data for your own profile.");

                return await CreatePassportDataAsync(dto, ct);
            }
                throw new ForbiddenException("You do not have permission to create passport data of users.");

        }

        private async Task<IActionResult> CreatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct)
        {
            var result = await _passportDataService.CreatePassportDataAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "Passport data created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Passport data creation failed.");
        }

        /// <summary>
        /// Updates an existing passport data record.
        /// </summary>
        /// <param name="dto">Passport data transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> UpdatePassportData([FromBody] PassportDatumInDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            if (dto == null)
                return BadRequest("Request payload is missing.");
            if (dto.UserId <= 0)
                return BadRequest("Invalid user ID in passport data.");
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _passportDataService.GetPassportDataListAsync(null, dto.PassportId, true, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Passport data {dto.PassportId} not active records found.");

                if (dto.UserId != userId || targetDto.UserId != userId)
                    throw new ForbiddenException("Super admin no need to update user passport data.");
                return await UpdatePassportDataAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
            {
                var targetData = await _passportDataService.GetPassportDataListAsync(null,dto.PassportId, null, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Passport data {dto.PassportId} not found.");

                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if(targetDto == null || targetDto.UserId != dto.UserId)
                    throw new ForbiddenException("Passport data does not belong to the specified user.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update passport data of users for your own company.");

                return await UpdatePassportDataAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf, ct))
            {
                //var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                //if (targetUser == null)
                //    return NotFound($"User {dto.UserId} not found.");
                // if (targetUser.UserId != userId)

                var targetData = await _passportDataService.GetPassportDataListAsync(null, dto.PassportId, true, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Passport data {dto.PassportId} not active records found.");

                if (dto.UserId != userId || targetDto.UserId!= userId)
                        throw new ForbiddenException("You can only update your own passport data.");

                return await UpdatePassportDataAsync(dto, ct);
            }
            throw new ForbiddenException("You do not have permission to update passport data of users.");

        }

        private async Task<IActionResult> UpdatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct)
        {
            var result = await _passportDataService.UpdatePassportDataAsync(dto, ct);
            return result
                ? Ok("Passport data updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Passport data update failed.");
        }

        /// <summary>
        /// Deletes (soft delete) a passport data record by ID.
        /// </summary>
        /// <param name="passportId">ID of the passport data record to delete.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{passportId}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeletePassportData(int passportId,[FromQuery] string reason, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetPassportData = await _passportDataService.GetPassportDataListAsync(null, passportId, true, ct);
                if (targetPassportData == null || !targetPassportData.Any())
                    return NotFound($"Passport data {passportId} not found.");
                var dto = targetPassportData.First();
                if (dto.UserId <= 0)
                    return BadRequest("Invalid user ID in passport data.");
                if (dto.UserId != userId)
                    throw new ForbiddenException("Super admin no need to delete user passport data.");
              
                return await DeletePassportDataAsync(passportId, userId, reason, ct);
              
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct))
            {
                var targetPassportData = await _passportDataService.GetPassportDataListAsync(null, passportId, true, ct);
                if (targetPassportData == null || !targetPassportData.Any())
                    return NotFound($"Passport data {passportId} not found.");
                var dto = targetPassportData.First();
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete passport data of users for your own company.");

                return await DeletePassportDataAsync(passportId, userId, reason, ct);
            }
            throw new ForbiddenException("You do not have permission to delete passport data of users.");
        }

        private async Task<IActionResult> DeletePassportDataAsync(int passportId, int deletedBy, string reason, CancellationToken ct)
        {
            var result = await _passportDataService.DeletePassportDataAsync(passportId, deletedBy, reason, ct);
            return result
                ? Ok("Passport data deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete passport data.");
        }

        /// <summary>
        /// Gets a paged list of passport data with optional filters (userId, passportId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="passportId">Optional passport ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">Optional search text filter (matches number, name, place of issue).</param>
        /// <param name="pageNo">Optional Page number</param>
        /// <param name="pageSize">Optional Page size </param>
        /// <returns>
        /// 200 OK with a paged result of passport data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-passport-data-list")]
        public async Task<IActionResult> GetPassportDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? passportId = null,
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
                return await GetPassportDataListPaged(
                    searchText,
                    userId,
                    passportId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);
            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                if (passportId.HasValue)
                {
                    var targetData = await _passportDataService.GetPassportDataListAsync(null, passportId, true, ct);
                    var dto = targetData?.FirstOrDefault();

                    if (dto == null)
                        return NotFound($"Passport data {passportId} not found.");

                    var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User {dto.UserId} not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view passport data of users in your own company.");
                    
                    return await GetPassportDataListPaged(
                    searchText,
                    targetUser.UserId,
                    passportId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

                }
                // Normal case — filter by company users
                var companyUsers = await _userManagementService.GetUserListAsync(loggedCompanyId, null, null, null, null, null, null, true, ct);
                var companyUserIds = companyUsers.Select(u => u.UserId).ToList();

                var result = await _passportDataService.GetPassportDataListPagedAsync(
                    searchText,
                    userId,
                    passportId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

                // Filter backend results (only same-company users)
               
                var filteredItems = result.Items.Where(r => companyUserIds.Contains(r.UserId)).ToList();
                var filteredResult = new PagedResult<PassportDataDto>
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
                    throw new ForbiddenException("You are only allowed to view your own passport data.");

                if (passportId.HasValue)
                {
                    var passportData = await _passportDataService.GetPassportDataListAsync(null, passportId, true, ct);
                    var dto = passportData?.FirstOrDefault();
                    if (dto == null)
                        throw new ForbiddenException($"Passport data {passportId} not found.");
                    if (dto.UserId != loguserId)
                        throw new ForbiddenException("You are only allowed to view your own passport data.");
                }

               return await GetPassportDataListPaged(
                    searchText,
                    loguserId,
                    passportId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

            }
            throw new ForbiddenException("You do not have permission to view passport data of users.");

        }

        private async Task<IActionResult> GetPassportDataListPaged(
    string? searchText,
    int? userId,
    int? passportId,
    bool? isActive,
   int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var result = await _passportDataService.GetPassportDataListPagedAsync(
                   searchText,
                   userId,
                   passportId,
                   isActive,
                   pageNo,
                   pageSize,
                   ct);

            return Ok(result);
        }
    }
}
