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
using System.Drawing;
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
    [Authorize]
    [Route("api/driving-data")]
    [ApiController]
    public class DrivingDataController : ControllerBase
    {
        private readonly IDrivingDataService _drivingDataService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the DrivingDataController.
        /// </summary>
        /// <param name="drivingDataService">Service for driving data operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission configuration settings.</param>
        /// <param name="permissionValidator">Validator used to check special user permissions (e.g. super admin).</param>
        /// <param name="userManagementService">Service for user management operations (used.</param>
        public DrivingDataController(IDrivingDataService drivingDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator, IUserManagementService userManagementService)
        {
            _drivingDataService = drivingDataService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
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
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = _user.UserIdInt();
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }
            if (dto == null)
                return BadRequest("Invalid driving data.");
            var loggedCompanyId = _user.CompanyId();
            if (dto.UserId==null || dto.UserId <= 0 )
                return BadRequest("Invalid user ID in driving data.");
            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
               
                if (dto.UserId != userId)
                    throw new InvalidOperationException("You do not have permission to create driving data of users.");

                return await CreateDrivingData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync((int)dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new InvalidOperationException("You can only create driving data of users for your own company.");

                return await CreateDrivingData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync((int)dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");
                if (targetUser.UserId != userId)
                    throw new InvalidOperationException("You can only create driving data for your own profile.");

                return await CreateDrivingData(dto, userId, ct);
            }
            throw new InvalidOperationException("You do not have permission to create driving data of users.");


        }
        private async Task<IActionResult> CreateDrivingData(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct)
        {
            
            var result = await _drivingDataService.CreateDrivingDataAsync(dto, loggedInUserId, ct);
            return result ? Ok("Driving data created successfully.") : StatusCode(500, "Driving data creation failed.");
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
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }
            var userId = _user.UserIdInt();
            if (dto == null)
                return BadRequest("Request payload is missing.");
            var loggedCompanyId = _user.CompanyId();
            if (dto.UserId==null || dto.UserId <= 0)
                return BadRequest("Invalid user ID in driving data.");
            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {

                var targetData = await _drivingDataService.GetDrivingDataListAsync(userId, null, dto.Dlid, true, null);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"driving data {dto.Dlid} not found.");

                if (dto.UserId != userId || targetDto.UserId != userId)
                    throw new InvalidOperationException("Super admin no need to update user driving data.");
                return await UpdateDrivingData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
            {
                var targetData = await _drivingDataService.GetDrivingDataListAsync(userId,null, dto.Dlid,true,null);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"driving data {dto.Dlid} not found.");

                var targetUser = await _userManagementService.GetUserByIdAsync(targetDto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if (targetDto == null || targetDto.UserId != dto.UserId)
                    throw new InvalidOperationException("driving data does not belong to the specified user.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new InvalidOperationException("You can only update driving data of users for your own company.");

                return await UpdateDrivingData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf, ct))
            {
                var targetData = await _drivingDataService.GetDrivingDataListAsync(userId, null, dto.Dlid, true, null);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"driving data {dto.Dlid} not found.");

                if (dto.UserId != userId || targetDto.UserId != userId)
                    throw new InvalidOperationException("You can only update of your own driving.");

                return await UpdateDrivingData(dto, userId, ct);
            }
            throw new InvalidOperationException("You do not have permission to update driving data of users.");

        }

        private async Task<IActionResult> UpdateDrivingData(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
           
            var result = await _drivingDataService.UpdateDrivingDataAsync(dto, loggedInUserId, ct);
            return result ? Ok("Driving data updated successfully.") : StatusCode(500, "Driving data update failed.");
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
            //if (!int.TryParse(_user.UserId, out int loggedInUserId))
            //{
            //    AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
            //    return Unauthorized("Invalid or missing User ID in token.");
            //}

            //if (dlId <= 0)
            //{
            //    AppLogger.Warn("[Controller] Invalid dlId received.");
            //    return BadRequest("Invalid driving license id.");
            //}


            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _drivingDataService.GetDrivingDataListAsync(userId, null, dlId, true, null);
                var targetDto = targetData?.Items?.FirstOrDefault();
                if (targetDto == null)
                    return NotFound($"Driving data {dlId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in driving data.");
                if (targetDto.UserId != userId)
                    throw new InvalidOperationException("Super admin no need to delete user driving data.");

                return await DeleteDrivingData(dlId, userId, reason, ct);

            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct))
            {
                var targetData = await _drivingDataService.GetDrivingDataListAsync(userId, null, dlId, true, null);
                var targetDto = targetData?.Items?.FirstOrDefault();
                if (targetDto == null)
                    return NotFound($"Driving data {dlId} not found.");
                var targetUser = await _userManagementService.GetUserByIdAsync(targetDto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new InvalidOperationException("You can only delete driving data of users for your own company.");

                return await DeleteDrivingData(dlId, userId, reason, ct);
            }
            throw new InvalidOperationException("You do not have permission to delete driving data of users.");

        }

        private async Task<IActionResult> DeleteDrivingData(int dlId, int loggedInUserId, string reason, CancellationToken ct = default)
        {
            var result = await _drivingDataService.DeleteDrivingDataAsync(dlId, loggedInUserId, reason, ct);
            return result ? Ok("Driving data deleted successfully.") : StatusCode(500, "Failed to delete driving data.");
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
        [HttpGet("get-driving-data-list")]
        public async Task<IActionResult> GetDrivingDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? dlId = null,
            bool? isActive = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null)
        {
            //var loguserId = _user.UserIdInt();
            //if (loguserId <= 0)
            //{
            //    return Unauthorized("Invalid user information in token.");
            //}

            //if (await _user.HasPermissionAsync(loguserId, _options.UserManagement.ViewOwn))
            //{
            //    if (userId != loguserId)
            //    {
            //        throw new ForbiddenException("You are only allowed to view driving data for your own account.");
            //    }
            //}
            //else if (!await _user.HasPermissionAsync(loguserId, _options.UserManagement.ManageHr))
            //{
            //    throw new ForbiddenException("You do not have permission to view driving data.");
            //}

            //var result = await _drivingDataService.GetDrivingDataListPagedAsync(
            //    searchText,
            //    userId,
            //    dlId,
            //    isActive,
            //    pageNo,
            //    pageSize,
            //    ct);

            //if (result == null || !result.Items.Any())
            //    return NotFound("No driving data found matching criteria.");

            //return Ok(result);

            var loguserId = _user.UserIdInt();
            if (loguserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(loguserId, ct))
            {
                return await GetDrivingDataList(
               searchText,
               userId,
               dlId,
               isActive,
               pageNo,
               pageSize,
               ct);
            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                if (dlId.HasValue)
                {
                    var targetData = await _drivingDataService.GetDrivingDataListAsync(loguserId, null, dlId, true, null);
                    var targetDto = targetData?.Items?.FirstOrDefault();

                    if (targetDto == null)
                        return NotFound($"driving data {dlId} not found.");

                    var targetUser = await _userManagementService.GetUserByIdAsync(targetDto.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new InvalidOperationException("You can only view driving data of users in your own company.");

                            return await GetDrivingDataList(
                       searchText,
                       targetUser.UserId,
                       dlId,
                       isActive,
                       pageNo,
                       pageSize,
                       ct);
                }
                // Normal case — filter by company users
                var companyUsers = await _userManagementService.GetUserListAsync(loggedCompanyId, null, null, null, null, null, null, true, ct);
                var companyUserIds = companyUsers.Select(u => u.UserId).ToList();

                var result = await _drivingDataService.GetDrivingDataListPagedAsync(
              searchText,
              userId,
              dlId,
              isActive,
              pageNo,
              pageSize,
              ct);

                // Filter backend results (only same-company users)
                var filteredItems = result.Items.Where(r => companyUserIds.Contains((int)r.UserId)).ToList();


                var filteredResult = new PagedResult<DrivingDataDto>
                {
                    Items = (IEnumerable<DrivingDataDto>)filteredItems,
                    TotalCount = filteredItems.Count,   // You can also keep result.TotalCount if you want original count
                    PageNo = result.PageNo,
                    PageSize = result.PageSize
                };

                return Ok(filteredResult);

            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId.HasValue && userId.Value != loguserId)
                    return Forbid("You are only allowed to view your own driving data.");

                if (dlId.HasValue)
                {
                    var drivingData = await _drivingDataService.GetDrivingDataListAsync(loguserId, null, dlId, true, null);
                    var dto = drivingData?.Items?.FirstOrDefault();
                    if (dto == null)
                        return NotFound($"Driving data {dlId} not found.");
                    if (dto.UserId != loguserId)
                        return Forbid("You are only allowed to view your own driving data.");
                }

                var result = await _drivingDataService.GetDrivingDataListPagedAsync(
                    searchText,
                    loguserId,
                    dlId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

                //return result == null || !result.Items.Any()
                //    ? NotFound("No driving data found for your account.")
                //    : Ok(result);
                return Ok(result);
            }
            throw new InvalidOperationException("You do not have permission to view driving data of users.");



        }

        private async Task<IActionResult> GetDrivingDataList(
   string? searchText = null,
   int? userId = null,
   int? dlId = null,
   bool? isActive = null,
   int? pageNo = 1,
   int? pageSize = 10,
   CancellationToken ct = default)
        {
            var result = await _drivingDataService.GetDrivingDataListPagedAsync(
               searchText,
               userId,
               dlId,
               isActive,
               pageNo,
               pageSize,
               ct);

            //if (result == null || !result.Items.Any())
            //    return NotFound("No driving data found matching criteria.");

            return Ok(result);
        }
    }
}
