using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing user medical data.
    /// </summary>
    /// <remarks>
    /// Each endpoint uses CurrentUserAccessor to resolve the calling user from the request token.
    /// Endpoints return standard HTTP status codes: 200 for success, 400 for bad requests, 401 for invalid token,
    /// 404 when a resource is not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/medical-data")]
    [ApiController]
    public class MedicalDataController : ControllerBase
    {
        private readonly IMedicalDataService _medicalDataService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="MedicalDataController"/> class.
        /// </summary>
        /// <param name="medicalDataService">Service containing business logic for medical data operations.</param>
        /// <param name="user">Accessor for retrieving information about the current authenticated user.</param>
        /// <param name="options">Configuration settings for permissions.</param>
        /// <param name="userPermissionValidator">Validator for user permissions.</param>
        /// <param name="userManagementService">Service for managing user information.</param>
        public MedicalDataController(IMedicalDataService medicalDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator userPermissionValidator, IUserManagementService userManagementService)
        {
            _medicalDataService = medicalDataService;
            _user = user;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
            _userManagementService = userManagementService;
        }

        /// <summary>
        /// Creates a new medical data record for the current user. Eye power must be a valid fraction like '6/6' or '2000/6'.
        /// </summary>
        /// <param name="dto">Medical data payload to create. Must not be null.</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>true
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateMedicalDataAsync([FromBody] MedicalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid medical data input.");
           
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (dto.UserId != userId)
                    throw new ForbiddenException("Super admin cannot create medical data for other users.");

                return await CreateMedicalData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync((int)dto.UserId, ct)
                    ?? throw new KeyNotFoundException($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create medical data for users within your own company.");

                return await CreateMedicalData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf, ct))
            {
                if (dto.UserId != userId)
                    throw new ForbiddenException("You can only create medical data for your own profile.");

                return await CreateMedicalData(dto, userId, ct);
            }

            throw new ForbiddenException("You do not have permission to create medical data.");
        }
        private async Task<IActionResult> CreateMedicalData(MedicalDatumInDto dto,int userId,CancellationToken ct)
        {
            var result = await _medicalDataService.CreateMedicalDataAsync(dto, userId, ct);
            return result ? Ok("Medical data created successfully.") : StatusCode(500, "Medical data creation failed.");
        }

        /// <summary>
        /// Updates an existing medical data record for the current user.
        /// </summary>
        /// <param name="dto">Medical data payload containing updates. Must not be null and should include MedicalId for the record to update.</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>
        /// 200 OK when update succeeds.
        /// 400 BadRequest when the input dto is null.
        /// 401 Unauthorized when user information in token is invalid.
        /// 500 InternalServerError when update fails or an exception occurs.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateMedicalDataAsync([FromBody] MedicalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid medical data input.");            

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _medicalDataService.GetMedicalDataListPagedAsync(null, null, dto.MedicalId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Medical data {dto.MedicalId} not found.");
                if (targetDto == null)
                    return NotFound($"Medical data {dto.MedicalId} not found.");

                if (dto.UserId != userId || targetDto.UserId != userId)
                    throw new ForbiddenException("Super admin cannot update medical data of other users.");

                return await UpdateMedicalData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
            {
                var targetData = await _medicalDataService.GetMedicalDataListPagedAsync(null, null, dto.MedicalId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Medical data {dto.MedicalId} not found.");

                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in medical data.");

                var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct)
                    ?? throw new KeyNotFoundException($"User {dto.UserId} not found.");

                if (targetDto == null || targetDto.UserId != dto.UserId)
                    throw new ForbiddenException("Medical data does not belong to the specified user.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update medical data for your own company users.");

                return await UpdateMedicalData(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf, ct))
            {
                var targetData = await _medicalDataService.GetMedicalDataListPagedAsync(null, null, dto.MedicalId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Medical data {dto.MedicalId} not found.");
                if (targetDto == null)
                    return NotFound($"Medical data {dto.MedicalId} not found.");

                if (dto.UserId != userId || targetDto.UserId != userId)
                    throw new ForbiddenException("You can only update your own medical data.");

                return await UpdateMedicalData(dto, userId, ct);
            }

            throw new ForbiddenException("You do not have permission to update medical data.");
        }
        private async Task<IActionResult> UpdateMedicalData(MedicalDatumInDto dto, int userId, CancellationToken ct)
        {
            var result = await _medicalDataService.UpdateMedicalDataAsync(dto, userId, ct);
            return result ? Ok("Medical data updated successfully.") : StatusCode(500, "Medical data update failed.");
        }
            /// <summary>
            /// Deletes a medical data record by id for the current user.
            /// </summary>
            /// <param name="medicalId">Id of the medical record to delete. Must be greater than zero.</param>
            /// <param name="ct">Cancellation token to cancel the request.</param>
            /// <returns>
            /// 200 OK when deletion succeeds.
            /// 400 BadRequest when medicalId is invalid.
            /// 401 Unauthorized when user information in token is invalid.
            /// 404 NotFound when the record to delete does not exist.
            /// 500 InternalServerError for other failures.
            /// </returns>
            [HttpDelete("delete/{medicalId}")]
        public async Task<IActionResult> DeleteMedicalData(int medicalId, CancellationToken ct)
        {
            if (medicalId <= 0)
                return BadRequest("Invalid medicalId");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _medicalDataService.GetMedicalDataListPagedAsync(null, null, medicalId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Medical data with ID {medicalId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in medical data.");
                if (targetDto.UserId != userId)
                    throw new ForbiddenException("Super admin no need to delete other user medical data.");

                return await DeleteMedicalData(medicalId, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct))
            {
                var targetData = await _medicalDataService.GetMedicalDataListPagedAsync(null, null, medicalId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Medical data with ID {medicalId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in medical data.");
                var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {targetDto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete medical data of users for your own company.");

                return await DeleteMedicalData(medicalId, userId, ct);
            }
            throw new ForbiddenException("You do not have permission to delete medical data of users.");
        }
        private async Task<IActionResult> DeleteMedicalData(int medicalId, int userId, CancellationToken ct)
        {
            var result = await _medicalDataService.DeleteMedicalDataAsync(medicalId, userId, ct);
            return result ? Ok("Medical data deleted successfully.") : StatusCode(500, "Failed to delete medical data.");
        }
        /// <summary>
        /// Gets a paged list of medical data with optional filters (userId, medicalId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="medicalId">Optional medical ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (matches user name, emp code, or email).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of medical data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-medical-data-list")]
        public async Task<IActionResult> GetMedicalDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? medicalId = null,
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
                return await GetMedicalDataListPaged(
               searchText,
               userId,
               medicalId,
               isActive,
               pageNo,
               pageSize,
               ct);
            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                if (medicalId.HasValue)
                {
                    var targetData = await _medicalDataService.GetMedicalDataListPagedAsync(null, null, medicalId, null, null, null, ct);
                    var targetDto = targetData?.Items?.FirstOrDefault();

                    if (targetDto == null)
                        return NotFound($"Medical data {medicalId} not found.");

                    var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view medical data of users in your own company.");

                    return await GetMedicalDataListPaged(
              searchText,
              targetUser.UserId,
              medicalId,
              isActive,
              pageNo,
              pageSize,
              ct);
                }
                // Normal case — filter by company users
                var companyUsers = await _userManagementService.GetUserListAsync(loggedCompanyId, null, null, null, null, null, null, true, ct);
                var companyUserIds = companyUsers.Select(u => u.UserId).ToList();

                var result = await _medicalDataService.GetMedicalDataListPagedAsync(
                searchText,
                userId,
                medicalId,
                isActive,
                pageNo,
                pageSize,
                ct);

                // Filter backend results (only same-company users)
                var filteredItems = result.Items.Where(r => companyUserIds.Contains((int)r.UserId)).ToList();


                var filteredResult = new PagedResult<MedicalDataDto>
                {
                    Items = (IEnumerable<MedicalDataDto>)filteredItems,
                    TotalCount = filteredItems.Count,   // You can also keep result.TotalCount if you want original count
                    PageNo = result.PageNo,
                    PageSize = result.PageSize
                };

                return Ok(filteredResult);

            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId.HasValue && userId.Value != loguserId)
                    throw new ForbiddenException("You are only allowed to view your own medical data.");

                if (medicalId.HasValue)
                {
                    var membershipData = await _medicalDataService.GetMedicalDataListPagedAsync(null, null, medicalId, null, null, null, ct);
                    var dto = membershipData?.Items?.FirstOrDefault();
                    if (dto == null)
                        return NotFound($"Medical data {medicalId} not found.");
                    if (dto.UserId != loguserId)
                        throw new ForbiddenException("You are only allowed to view your own medical data.");
                }

                return await GetMedicalDataListPaged(
                    searchText,
                    loguserId,
                    medicalId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

            }
            throw new ForbiddenException("You do not have permission to view medical data of users.");



        }

        private async Task<IActionResult> GetMedicalDataListPaged(
    string? searchText,
    int? userId,
    int? medicalId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var result = await _medicalDataService.GetMedicalDataListPagedAsync(
               searchText,
               userId,
               medicalId,
               isActive,
               pageNo,
               pageSize,
               ct);

            //if (result == null || !result.Items.Any())
            //    return NotFound("No medical data found matching criteria.");

            return Ok(result);
        }
    }
}
