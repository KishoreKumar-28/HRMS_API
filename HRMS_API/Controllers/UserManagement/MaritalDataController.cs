using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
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
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaritalDataController"/> class.
        /// </summary>
        /// <param name="maritalDataService">
        /// Service responsible for performing all <c>MaritalData</c> domain operations,
        /// such as create, update, and duplicate validation.
        /// </param>
        /// <param name="user">
        /// Accessor for retrieving information about the currently logged-in user,
        /// including UserId, Role, and Company context.
        /// </param>
        /// <param name="options">
        /// Application-level permission settings injected through configuration
        /// using <see cref="IOptions{TOptions}"/>.
        /// </param>
        /// <param name="userPermissionValidator">
        /// Service for validating role-based and permission-based access control
        /// across endpoints.
        /// </param>
        /// <param name="userManagementService">
        /// Provides access to user-related data, such as employee hierarchy
        /// and organizational mapping.
        /// </param>
        public MaritalDataController(IMaritalDataService maritalDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator userPermissionValidator, IUserManagementService userManagementService)
        {
            _maritalDataService = maritalDataService;
            _user = user;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
            _userManagementService = userManagementService;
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

            //if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr))
            //{
            //    await _maritalDataService.CreateMaritalDataAsync(dto, userId);
            //    AppLogger.Info($"HR user {userId} created marital data for user {dto.UserId}");
            //}
            //else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn))
            //{
            //    if (dto.UserId != userId)
            //        return Forbid("You are not allowed to create marital data for another user.");

            //    await _maritalDataService.CreateMaritalDataAsync(dto, userId);
            //    AppLogger.Info($"User {userId} created own marital data.");
            //}
            //else
            //{
            //    AppLogger.Warn($"User {userId} attempted to create marital data without sufficient permissions.");
            //    return Forbid("You do not have permission to create marital data.");
            //}

            //return StatusCode(StatusCodes.Status201Created, "Marital data created successfully.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (dto.UserId != userId)
                    throw new ForbiddenException("Super admin cannot create marital data for other users.");

                return await CreateMaritalData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync((int)dto.UserId, ct)
                    ?? throw new KeyNotFoundException($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create marital data for users within your own company.");
                AppLogger.Info($"HR user {userId} created marital data for user {dto.UserId}");
                return await CreateMaritalData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf, ct))
            {
                if (dto.UserId != userId)
                    throw new ForbiddenException("You can only create marital data for your own profile.");

                return await CreateMaritalData(dto, userId, ct);
            }

            throw new ForbiddenException("You do not have permission to create marital data.");
        }

        private async Task<IActionResult> CreateMaritalData(MaritalDatumInDto dto, int userId, CancellationToken ct)
        {
            var result = await _maritalDataService.CreateMaritalDataAsync(dto, userId,ct);
            return result ? StatusCode(StatusCodes.Status201Created, "Marital data created successfully.") : StatusCode(500, "Marital data creation failed.");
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
            var loggedCompanyId = _user.CompanyId();
            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _maritalDataService.GetMaritalDataListAsync(null, dto.MaritalInfoId, true, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Marital data {dto.MaritalInfoId} not found.");

                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in marital data.");

                if (dto.UserId != userId || targetDto.UserId!=userId)
                    throw new ForbiddenException("Super admin cannot update marital data of other users.");

                return await UpdateMaritalData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate,ct))
            {
                var targetData = await _maritalDataService.GetMaritalDataListAsync(null, dto.MaritalInfoId, true, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Marital data {dto.MaritalInfoId} not found.");

                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in marital data.");

                var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct)
                    ?? throw new KeyNotFoundException($"User {dto.UserId} not found.");

                if (targetDto == null || targetDto.UserId != dto.UserId)
                    throw new ForbiddenException("Marital data does not belong to the specified user.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update marital data for your own company users.");
               
                return await UpdateMaritalData(dto, userId, ct);
                
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf,ct))
            {
                var targetData = await _maritalDataService.GetMaritalDataListAsync(null, dto.MaritalInfoId, true, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Marital data {dto.MaritalInfoId} not found.");

                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in marital data.");

                if (dto.UserId != userId || targetDto.UserId != userId)
                    return Forbid("You can only update your own marital data.");
                return await UpdateMaritalData(dto, userId, ct);
            }
            throw new ForbiddenException("You do not have permission to update marital data.");

        }

        private async Task<IActionResult> UpdateMaritalData(MaritalDatumInDto dto, int userId, CancellationToken ct)
        {
            var result=await _maritalDataService.UpdateMaritalDataAsync(dto, userId);
            AppLogger.Info($"HR user {userId} updated marital data for employee {dto.UserId}.");
            return result ? Ok(new { Message = "Marital data updated successfully." }) : StatusCode(500, "Marital data update failed.");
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

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _maritalDataService.GetMaritalDataListAsync(null, maritalInfoId, true, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Marital data with ID {maritalInfoId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in marital data.");
                if (targetDto.UserId != userId)
                    throw new ForbiddenException("Super admin no need to delete other user marital data.");

                return await DeleteMaritalDataAsync(maritalInfoId, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct))
            {
                var targetData = await _maritalDataService.GetMaritalDataListAsync(null, maritalInfoId, true, ct);
                var targetDto = targetData?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Marital data with ID {maritalInfoId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in marital data.");
                var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {targetDto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete marital data of users for your own company.");

                return await DeleteMaritalDataAsync(maritalInfoId, userId, ct);
            }
            throw new ForbiddenException("You do not have permission to delete marital data of users.");

        }

        private async Task<IActionResult> DeleteMaritalDataAsync(int maritalInfoId, int userId, CancellationToken ct)
        {
            var result = await _maritalDataService.DeleteMaritalDataAsync(maritalInfoId, userId, ct);
            return result ? Ok("Marital data deleted successfully.") : StatusCode(500, "Failed to delete marital data.");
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
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(loguserId, ct))
            {
                return await GetMaritalDataListPagedAsync(
               searchText,
               userId,
               maritalId,
               isActive,
               pageNo,
               pageSize,
               ct);
            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                if (maritalId.HasValue)
                {
                    var targetData = await _maritalDataService.GetMaritalDataListAsync(null, maritalId, true, ct);
                    var targetDto = targetData?.FirstOrDefault();
                
                    if (targetDto == null)
                        return NotFound($"Marital data {maritalId} not found.");

                    var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view marital data of users in your own company.");

                    return await GetMaritalDataListPagedAsync(
               searchText,
               targetUser.UserId,
               maritalId,
               isActive,
               pageNo,
               pageSize,
               ct);
                }
                // Normal case — filter by company users
                var companyUsers = await _userManagementService.GetUserListAsync(loggedCompanyId, null, null, null, null, null, null, true, ct);
                var companyUserIds = companyUsers.Select(u => u.UserId).ToList();

                var result = await _maritalDataService.GetMaritalDataListPagedAsync(
                searchText,
                userId,
                maritalId,
                isActive,
                pageNo,
                pageSize,
                ct);

                // Filter backend results (only same-company users)
                var filteredItems = result.Items.Where(r => companyUserIds.Contains((int)r.UserId)).ToList();


                var filteredResult = new PagedResult<MaritalDataDto>
                {
                    Items = (IEnumerable<MaritalDataDto>)filteredItems,
                    TotalCount = filteredItems.Count,   // You can also keep result.TotalCount if you want original count
                    PageNo = result.PageNo,
                    PageSize = result.PageSize
                };

                return Ok(filteredResult);

            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId.HasValue && userId.Value != loguserId)
                    throw new ForbiddenException("You are only allowed to view your own marital data.");

                if (maritalId.HasValue)
                {
                    var maritalData = await _maritalDataService.GetMaritalDataListAsync(null, maritalId, true, ct);
                    var dto = maritalData?.FirstOrDefault();
                    if (dto == null)
                        return NotFound($"Marital data {maritalId} not found.");
                    if (dto.UserId != loguserId)
                        throw new ForbiddenException("You are only allowed to view your own marital data.");
                }

             return await GetMaritalDataListPagedAsync(
                    searchText,
                    loguserId,
                    maritalId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

            }
            throw new ForbiddenException("You do not have permission to view marital data of users.");

        }
        private async Task<IActionResult> GetMaritalDataListPagedAsync(
    string? searchText,
    int? userId,
    int? maritalId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var result = await _maritalDataService.GetMaritalDataListPagedAsync(
               searchText,
               userId,
               maritalId,
               isActive,
               pageNo,
               pageSize,
               ct);

            return Ok(result);
        }
    }
}

