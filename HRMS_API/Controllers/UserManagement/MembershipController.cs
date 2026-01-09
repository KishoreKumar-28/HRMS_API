using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.Drawing;
using System.Linq;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// Handles all membership-related operations such as retrieval, creation, and deletion.
    /// </summary>
    /// <remarks>
    /// This controller provides endpoints to manage employee membership details within the HRMS system.
    /// All routes under this controller are secured using JWT authentication.
    /// </remarks>
    [Authorize]
    [Route("api/membership")]
    [ApiController]
    public class MembershipController : ControllerBase
    {
        private readonly IMembershipService _membershipService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="MembershipController"/> class.
        /// </summary>
        /// <param name="membershipService">Service responsible for managing employee membership records and related operations.</param>
        /// <param name="user">Accessor for retrieving the currently logged-in user's context and claims.</param>
        /// <param name="options">Provides access to configured permission settings.</param>
        /// <param name="userPermissionValidator">Validator used to verify user roles and permission access.</param>
        /// <param name="userManagementService">Service for fetching user management and profile information.</param>
        public MembershipController(IMembershipService membershipService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator userPermissionValidator, IUserManagementService userManagementService)
        {
            _membershipService = membershipService;
            _user = user;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
            _userManagementService = userManagementService;
        }

        /// <summary>
        /// Creates a new membership record for a user.
        /// </summary>
        /// <param name="dto">The membership input DTO.</param>
        /// <param name="ct">Cancellation token for request cancellation.</param>
        /// <returns>Returns the created membership details.</returns>

        [HttpPost("create")]
        public async Task<IActionResult> CreateMembershipAsync([FromBody] MembershipInDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (dto == null) return BadRequest("Invalid membership data.");
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (dto.UserId != userId)
                    throw new ForbiddenException("Super admin cannot create membership data for other users.");

                return await CreateMembershipInternalAsync(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate, ct))
            {
                if(dto.UserId == null)
                    return BadRequest("UserId is required to create membership data.");
                var targetUser = await _userManagementService.GetUserByIdAsync((int)dto.UserId, ct)
                    ?? throw new KeyNotFoundException($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create membership data for users within your own company.");

                return await CreateMembershipInternalAsync(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf, ct))
            {
                if (dto.UserId != userId)
                    throw new ForbiddenException("You can only create membership data for your own profile.");

                return await CreateMembershipInternalAsync(dto, userId, ct);
            }

            throw new ForbiddenException("You do not have permission to create membership data.");

        }

        private async Task<IActionResult> CreateMembershipInternalAsync(MembershipInDto dto, int userId, CancellationToken ct)
        {
           
            var result = await _membershipService.CreateMembershipAsync(dto, ct);
            return result ? Ok("Membership created successfully.") : StatusCode(500, "Membership creation failed.");
        }
        /// <summary>
        /// Updates an existing membership.
        /// </summary>
        /// <param name="dto">The membership input DTO with updated values.</param>
        /// <param name="ct">Cancellation token for request cancellation.</param>
        /// <returns>Returns 200 OK with updated membership details, or 404 if not found.</returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateMembershipAsync([FromBody] MembershipInDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (dto == null) return BadRequest("Invalid membership data.");
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _membershipService.GetMembershipDataListPagedAsync(null, null, dto.MembershipId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Membership data {dto.MembershipId} not found.");
                if (dto.UserId != userId || targetDto.UserId != userId)
                    throw new ForbiddenException("Super admin cannot update membership data of other users.");

                return await UpdateMembershipInternalAsync(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
            {
                var targetData = await _membershipService.GetMembershipDataListPagedAsync(null, null, dto.MembershipId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Membership data {dto.MembershipId} not found.");

                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in membership data.");
                if (targetDto.UserId == null)
                    return NotFound($"UserId not found for membership {dto.MembershipId}.");
                var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct)
                    ?? throw new KeyNotFoundException($"User {dto.UserId} not found.");

                if (targetDto == null || targetDto.UserId != dto.UserId)
                    throw new ForbiddenException("Membership data does not belong to the specified user.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update membership data for your own company users.");

                return await UpdateMembershipInternalAsync(dto, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf, ct))
            {
                var targetData = await _membershipService.GetMembershipDataListPagedAsync(null, null, dto.MembershipId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Membership data {dto.MembershipId} not found.");
                if (dto.UserId != userId || targetDto.UserId!= userId)
                    throw new ForbiddenException("You can only update your own membership data.");

                return await UpdateMembershipInternalAsync(dto, userId, ct);
            }

            throw new ForbiddenException("You do not have permission to update membership data.");

        }
        private async Task<IActionResult> UpdateMembershipInternalAsync(MembershipInDto dto, int userId, CancellationToken ct)
        {
          
            var result = await _membershipService.UpdateMembershipAsync(dto, ct);
            return result ? Ok("Membership updated successfully.") : StatusCode(500, "Membership update failed.");
        }
        /// <summary>
        /// Deletes a membership by its ID.
        /// </summary>
        /// <param name="membershipId">The unique ID of the membership to delete.</param>
        /// <param name="ct">Cancellation token for request cancellation.</param>
        /// <returns>Returns 204 No Content if deleted, or 404 if not found.</returns>
        [HttpDelete("delete/{membershipId}")]
        public async Task<IActionResult> DeleteMembership(int membershipId, CancellationToken ct)
        {
            if (membershipId <= 0)
                return BadRequest("Invalid membershipId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                var targetData = await _membershipService.GetMembershipDataListPagedAsync(null, null, membershipId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Membership data with ID {membershipId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in membership data.");
                if (targetDto.UserId != userId)
                    throw new ForbiddenException("Super admin no need to delete other user membership data.");

                return await DeleteMembershipAsync(membershipId, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct))
            {
                var targetData = await _membershipService.GetMembershipDataListPagedAsync(null, null, membershipId, null, null, null, ct);
                var targetDto = targetData?.Items?.FirstOrDefault();

                if (targetDto == null)
                    return NotFound($"Membership data with ID {membershipId} not found.");
                if (targetDto.UserId <= 0)
                    return BadRequest("Invalid user ID in membership data.");
                if (targetDto.UserId == null)
                    return NotFound($"UserId not found for membership {membershipId}.");
                var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {targetDto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete membership data of users for your own company.");

                return await DeleteMembershipAsync(membershipId, userId, ct);
            }
            throw new ForbiddenException("You do not have permission to delete membership data of users.");
        }

        private async Task<IActionResult> DeleteMembershipAsync(int membershipId, int userId, CancellationToken ct)
        {
            var result = await _membershipService.DeleteMembershipAsync(membershipId, userId, ct);
            return result ? Ok("Membership deleted successfully.") : StatusCode(500, "Failed to delete membership.");
        }

        /// <summary>
        /// Gets a paged list of membership data with optional filters (userId, membershipId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="membershipId">Optional membership ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (e.g., user name, emp code, email, membership no, category).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of membership data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-membership-data-list")]
        public async Task<IActionResult> GetMembershipDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? membershipId = null,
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
                return await GetMembershipDataListPagedAsync(
               searchText,
               userId,
               membershipId,
               isActive,
               pageNo,
               pageSize,
               ct);
            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                if (membershipId.HasValue)
                {
                    var targetData = await _membershipService.GetMembershipDataListPagedAsync(null, null, membershipId, null, null, null, ct);
                    var targetDto = targetData?.Items?.FirstOrDefault();

                    if (targetDto == null)
                        return NotFound($"Membership data {membershipId} not found.");
                    if (targetDto.UserId == null)
                        return NotFound($"UserId not found for membership {membershipId}.");
                    var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDto.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view membership data of users in your own company.");

                    return await GetMembershipDataListPagedAsync(
                searchText,
                targetUser.UserId,
                membershipId,
                isActive,
                pageNo,
                pageSize,
                ct);
                }
                // Normal case — filter by company users
                var companyUsers = await _userManagementService.GetUserListAsync(loggedCompanyId, null, null, null, null, null, null, true, ct);
                var companyUserIds = companyUsers.Select(u => u.UserId).ToList();

                var result = await _membershipService.GetMembershipDataListPagedAsync(
                searchText,
                userId,
                membershipId,
                isActive,
                pageNo,
                pageSize,
                ct);

                // Filter backend results (only same-company users)
                var filteredItems = result.Items
    .Where(r => r.UserId.HasValue && companyUserIds.Contains(r.UserId.Value))
    .ToList();


                var filteredResult = new PagedResult<MembershipDto>
                {
                    Items = (IEnumerable<MembershipDto>)filteredItems,
                    TotalCount = filteredItems.Count,   // You can also keep result.TotalCount if you want original count
                    PageNo = result.PageNo,
                    PageSize = result.PageSize
                };

                return Ok(filteredResult);

              

            }
            else if (await _user.HasPermissionAsync(loguserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId.HasValue && userId.Value != loguserId)
                    throw new ForbiddenException("You are only allowed to view your own membership data.");

                if (membershipId.HasValue)
                {
                    var membershipData =  await _membershipService.GetMembershipDataListPagedAsync(null, null, membershipId, null, null, null, ct);
                    var dto = membershipData?.Items?.FirstOrDefault();
                    if (dto == null)
                        return NotFound($"Membership data {membershipId} not found.");
                    if (dto.UserId != loguserId)
                        throw new ForbiddenException("You are only allowed to view your own membership data.");
                }

                return await GetMembershipDataListPagedAsync(
                    searchText,
                    loguserId,
                    membershipId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

            }
            throw new ForbiddenException("You do not have permission to view language data of users.");


        }
        private async Task<IActionResult> GetMembershipDataListPagedAsync(
    string? searchText,
    int? userId,
    int? membershipId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var result = await _membershipService.GetMembershipDataListPagedAsync(
                searchText,
                userId,
                membershipId,
                isActive,
                pageNo,
                pageSize,
                ct);

            return Ok(result);
        }
        /// <summary>
        /// Updates the status of a membership.
        /// </summary>
        /// <param name="membershipId">The unique ID of the membership to update.</param>
        /// <param name="statusId">The new status ID to assign.</param>
        /// <param name="ct">Cancellation token for request cancellation.</param>
        /// <returns>Returns 200 OK if updated, 404 if not found, or 400 for invalid input.</returns>
        [HttpPut("update-status/{membershipId}/{statusId}")]
        public async Task<IActionResult> UpdateMembershipStatus(int membershipId, int statusId, CancellationToken ct)
        {
            if (membershipId <= 0 || statusId <= 0)
                return BadRequest("Invalid membershipId or statusId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            var membership = await _membershipService.GetMembershipListAsync(null, membershipId, null, ct);
            var membershipUserId = membership?.FirstOrDefault()?.UserId;
            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                if (membershipUserId <= 0)
                    return BadRequest("Invalid user ID in for approval membership data.");
                if (membershipUserId != userId)
                    throw new ForbiddenException("You do not have permission to approve membership data of  other users.");

                return await UpdateMembershipStatusAsync(membershipId, statusId, userId, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
            {
                var targetData = await _membershipService.GetMembershipListAsync(null, membershipId, null, ct);
                var targetDtoUserId = targetData?.FirstOrDefault()?.UserId;

                if (targetData == null)
                    return NotFound($"Membership data {membershipId} not found.");

                if (targetDtoUserId == null)
                    return NotFound($"UserId not found for membership {membershipId}.");
                var targetUser = await _userManagementService.GetUserByIdAsync((int)targetDtoUserId, ct);
                if (targetUser == null)
                    return NotFound($"User not found.");


                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update membership data of users for your own company.");

                return await UpdateMembershipStatusAsync(membershipId, statusId, userId, ct);
            }

            throw new ForbiddenException("You do not have permission to approve language data of  other users.");
        }

        private async Task<IActionResult> UpdateMembershipStatusAsync(
   int membershipId,
   int statusId,
   int userId,
   CancellationToken ct = default)
        {
            var result = await _membershipService.UpdateMembershipStatus(membershipId, statusId, userId, ct);

            return result
                ? Ok("Membership status updated successfully.")
                : StatusCode(500, "Failed to update membership data status.");
        }

    }
}
