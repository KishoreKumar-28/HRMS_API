using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.ComponentModel.Design;
using System.Drawing.Printing;
using System.Formats.Asn1;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing users, including creation, update, deletion, and retrieval.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 400 for bad requests, 404 for not found, and 500 for internal errors.
    /// </remarks>

    [Authorize]
    [Route("api/user-management")]
    [ApiController]
    public class UserManagementController : ControllerBase
    {
        private readonly IUserManagementService _userManagementService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        /// <summary>
        /// Initializes a new instance of the <see cref="UserManagementController"/> class.
        /// </summary>
        /// <param name="userManagementService">Service for managing user-related operations.</param>
        /// <param name="user">Accessor for retrieving the currently logged-in user's context and claims.</param>
        /// <param name="options">Provides access to permission configuration settings.</param>
        /// <param name="permissionValidator">Validator used to check user roles and permission access.</param>
        public UserManagementController(IUserManagementService userManagementService , CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator)
        {
            _userManagementService = userManagementService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
        }
        /// <summary>
        /// Retrieves a list of users filtered by optional parameters.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="companyId">Optional company ID filter.</param>
        /// <param name="branchId">Optional branch ID filter.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="userName">Optional user name filter.</param>
        /// <param name="departmentId">Optional department ID filter.</param>
        /// <param name="teamId">Optional team ID filter.</param>
        /// <param name="reportingToId">Optional reporting-to user ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <returns>
        /// 200 OK with user list, 404 NotFound if no users match criteria.
        /// </returns>
        [HttpGet("get-user-list")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> GetUserListAsync(CancellationToken ct,Guid? companyId=null, int? branchId = null, int? userId = null, string? userName = null, int? departmentId = null, int? teamId = null, int? reportingToId = null, bool? isActive = null)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();
            if (loggedUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
           
            if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct) || await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewAll, ct))
            {
                return await GetUserListInternalAsync(companyId, branchId, userId, userName, departmentId, teamId, reportingToId, isActive, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewCompany, ct))
            {

                companyId ??= loggedCompanyId;

                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view users within your own company.");

                return await GetUserListInternalAsync(companyId, branchId, userId, userName, departmentId, teamId, reportingToId, isActive, ct);
            }

             throw new ForbiddenException("You do not have permission to view users.");
        }

        private async Task<IActionResult> GetUserListInternalAsync(Guid? companyId,
     int? branchId, int? userId, string? userName,
     int? departmentId, int? teamId, int? reportingToId,
     bool? isActive, CancellationToken ct)
        {
            var result = await _userManagementService.GetUserListAsync(companyId, branchId, userId, userName, departmentId, teamId, reportingToId, isActive, ct);
            if (result == null || !result.Any())
                return NotFound("No users found matching criteria.");
            return Ok(result);
        }

        /// <summary>
        /// Creates a new user.
        /// </summary>
        /// <param name="dto">User data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 201 Created on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> CreateUser([FromBody] UserInDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();
           
            if (await _permissionValidator.IsSuperAdmin(userId,ct))
            {
                return await CreateUserInternalAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserCreate, ct))
            {
                if (dto.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create users for your own company.");

                return await CreateUserInternalAsync(dto, ct);
            }
            throw new ForbiddenException("You do not have permission to create users.");
        }

        private async Task<IActionResult> CreateUserInternalAsync(UserInDto dto, CancellationToken ct)
        {
            var result = await _userManagementService.CreateUserAsync(dto, ct);
            if (result > 0)
            {
                return StatusCode(StatusCodes.Status201Created, new
                {
                    Message = "User created successfully.",
                    UserId = result
                });
            }

            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                Message = "User creation failed."
            });
        }



        /// <summary>
        /// Updates an existing user.
        /// </summary>
        /// <param name="dto">User data transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>

        [HttpPut("update")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> UpdateUser([FromBody] UserUpdateInDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();
            if (await _permissionValidator.IsSuperAdmin(userId, ct))
                return await UpdateUserInternalAsync(dto, ct);
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserUpdate, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update users within your own company.");

                return await UpdateUserInternalAsync(dto, ct);
            }

            throw new ForbiddenException("You do not have permission to update users.");

        }

        private async Task<IActionResult> UpdateUserInternalAsync(UserUpdateInDto dto, CancellationToken ct)
        {
            var result = await _userManagementService.UpdateUserAsync(dto, ct);
            return result
                ? Ok("User updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "User update failed.");
        }
        /// <summary>
        /// Deletes (soft delete) a user by ID.
        /// </summary>
        /// <param name="userId">ID of the user to delete.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{userId}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        public async Task<IActionResult> DeleteUser(int userId, [FromQuery] string reason, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var loggedCompanyId = _user.CompanyId();
            if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct))
                return await DeleteUserInternalAsync(userId, loggedUserId, reason, ct);
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserDelete, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete users from your own company.");

                return await DeleteUserInternalAsync(userId, loggedUserId, reason, ct);
            }

            throw new ForbiddenException("You do not have permission to delete users.");

        }

        private async Task<IActionResult> DeleteUserInternalAsync(int userId, int deletedBy, string reason, CancellationToken ct)
        {
            var result = await _userManagementService.DeleteUserAsync(userId, deletedBy, reason, ct);
            return result
                ? Ok("User deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete user.");
        }

        /// <summary>
        /// Retrieves a paginated list of users with optional filtering by company, search text, and active status.
        /// </summary>
        /// <param name="ct">Cancellation token to cancel the request if needed.</param>
        /// <param name="companyId">Optional company ID to filter users by company.</param>
        /// <param name="searchText">Optional search text to filter users by name, email, or employee code.</param>
        /// <param name="userId">Optional user ID to filter users by user.</param>
        /// <param name="pageNo">Page number for pagination (default is first page).</param>
        /// <param name="pageSize">Number of records per page.</param>
        /// <param name="isActive">Optional filter to include only active or inactive users.</param>
        /// <param name="branchId"></param>
        /// <returns>Returns a paginated list of users matching the filter criteria.</returns>
        [HttpGet("paged")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> GetUserListPaged(
     CancellationToken ct,
     Guid? companyId = null,
     string? searchText = null,
     int? userId=null,
     int? pageNo = null,
     int? pageSize = null,bool? isActive=null, short? branchId = null)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();
            var loggedBranchId = _user.BranchId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct) || await _user.HasPermissionAsync(loggedUserId,PermissionConstants.UserManagement.UserViewAll,ct))
            {
                var result = await _userManagementService.GetUserListPagedAsync(companyId, searchText,userId, pageNo, pageSize, isActive, branchId, ct);
                return Ok(result);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewCompany, ct))
            {

                companyId ??= loggedCompanyId;
                _ = branchId ?? loggedBranchId;

                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view users within your own company.");

                var result = await _userManagementService.GetUserListPagedAsync(companyId, searchText, userId, pageNo, pageSize, isActive, branchId, ct);
                return Ok(result);
            }
          

            throw new ForbiddenException("You do not have permission to view users.");
        }
        /// <summary>
        /// Gets a reporting-to user from logged user.
        /// </summary>
        /// <param name="companyId">Company ID (required).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK with reporting-to user list, 400 BadRequest if companyId is empty, 404 NotFound if no users match criteria.
        /// </returns>
        [HttpGet("get-reporting-to")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> GetReportListAsync(
    [FromQuery] Guid companyId,
    CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                return BadRequest("CompanyId is required.");
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();
           
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct))
            {
                return await GetReportToListAsync(companyId, loggedUserId, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewReportingHead, ct))
            {
                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view users within your own company.");

                return await GetReportToListAsync(companyId, loggedUserId, ct);
            }
            //else if(await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewSelf, ct))
            //{
            //    if (companyId != loggedCompanyId)
            //        throw new ForbiddenException("You can only view users within your own company.");

            ////    return await GetReportToListAsync(companyId, loggedUserId, ct);
            //}

            throw new ForbiddenException("You do not have permission to view users.");
        }

        private async Task<IActionResult> GetReportToListAsync(Guid companyId,int UserId,CancellationToken ct)
        {
            var result = await _userManagementService.GetDashboardReportingToAsync(companyId, UserId,ct);
            if (result == null || !result.Any())
                return NotFound("No users found matching criteria.");
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a list of users who can be reported to (i.e., potential reporting managers) based on company, branch, and department filters.
        /// </summary>
        /// <param name="companyId">The ID of the company to filter users by. This is required.</param>
        /// <param name="branchId">Optional branch ID to further filter users within the specified branch.</param>
        /// <param name="departmentId">Optional department ID to further filter users within the specified department.</param>
        /// <param name="ct">Cancellation token to cancel the operation if needed.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> containing:
        /// - 200 OK with the list of users if the request is successful.
        /// - 400 BadRequest if the <paramref name="companyId"/> is empty.
        /// - 401 Unauthorized if the logged-in user information is invalid.
        /// - 403 Forbidden if the user does not have the required permissions.
        /// </returns>
        [HttpGet("get-reporting-to-users")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> GetUsersReportListAsync(
  [FromQuery] Guid companyId,
  int? branchId,  
  int? departmentId,
  CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                return BadRequest("CompanyId is required.");
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct) || await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewAll, ct))
            {
                return await GetReportingToUsersListAsync(loggedUserId, companyId, branchId, departmentId, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewCompany, ct))
            {
                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view users within your own company.");

                return await GetReportingToUsersListAsync(loggedUserId, companyId, branchId, departmentId, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewSelf, ct))
            {
                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view users within your own company.");

                return await GetReportingToUsersListAsync(loggedUserId,companyId, branchId, departmentId, ct);
            }

            throw new ForbiddenException("You do not have permission to view users.");
        }

        private async Task<IActionResult> GetReportingToUsersListAsync(int loggedUserId,Guid companyId,int? branchId,int? departmentId, CancellationToken ct)
        {
            var result = await _userManagementService.GetReportListAsync(companyId, branchId, departmentId, ct);
            var filteredResult = result.Where(u => u.UserId != loggedUserId).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Updates the profile image of a user.
        /// </summary>
        /// <param name="userId">ID of the user whose profile image will be updated.</param>
        /// <param name="profileImageUrl">New profile image URL.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update-profile-image/{userId}")]
        public async Task<IActionResult> UpdateUserProfileImage(int userId, [FromQuery] string profileImageUrl, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var loggedCompanyId = _user.CompanyId();


            if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct) || await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewAll, ct))
                return await UpdateUserProfileImageInternalAsync(userId, profileImageUrl, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update profile images for users in your own company.");

                return await UpdateUserProfileImageInternalAsync(userId, profileImageUrl, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId != loggedUserId)
                    return Forbid("You can only update profile images of your own.");
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");

                return await UpdateUserProfileImageInternalAsync(userId, profileImageUrl, ct);
            }

            throw new ForbiddenException("You do not have permission to update profile images.");
        }

        private async Task<IActionResult> UpdateUserProfileImageInternalAsync(int userId, string profileImageUrl, CancellationToken ct)
        {
            var result = await _userManagementService.UpdateUserProfileImageAsync(userId, profileImageUrl, ct);
            return result
                ? Ok("Profile image updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to update profile image.");
        }

        /// <summary>
        /// Retrieves the contact address (both current and permanent) and family member details for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose details are being requested.</param>
        /// <param name="ct">Cancellation token to cancel the request if needed.</param>
        /// <returns>
        /// Returns:
        /// <list type="bullet">
        /// <item><description><see cref="UserContactFamilyDto"/> containing user contact and family info if found.</description></item>
        /// <item><description><c>404 NotFound</c> if no details are available for the user.</description></item>
        /// <item><description><c>500 InternalServerError</c> in case of any server-side error.</description></item>
        /// </list>
        /// </returns>
        /// <response code="200">Successfully retrieved the contact and family details.</response>
        /// <response code="404">No details found for the provided user ID.</response>
        /// <response code="500">An unexpected error occurred.</response>
        [HttpGet("user-contact-family/{userId}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(typeof(UserContactFamilyDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserContactAndFamilyAsync(int userId, CancellationToken ct)
        {
              var loggedUserId = _user.UserIdInt();
                if (loggedUserId <= 0)
                {
                    return Unauthorized("Invalid user information in token.");
                }

                var loggedCompanyId = _user.CompanyId();
                if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct) || await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewAll, ct))
                     return await GetUserContactAndFamilyInternalAsync(userId, ct);
                else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
                {
                    var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                    if (targetUser == null)
                        return NotFound($"User {userId} not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only retrieve contact and family details for users in your own company.");

                return await GetUserContactAndFamilyInternalAsync(userId, ct);
                }
                else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
                {
                    if (userId != loggedUserId)
                        throw new ForbiddenException("You can only retrieve your own contact and family details.");
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                    if (targetUser == null)
                        return NotFound($"User {userId} not found.");

                    return await GetUserContactAndFamilyInternalAsync(userId, ct);
                }

                throw new ForbiddenException("You do not have permission to retrieve contact and family details.");

            
        }

        private async Task<IActionResult> GetUserContactAndFamilyInternalAsync(int userId, CancellationToken ct)
        {
            var result = await _userManagementService.GetUserContactAndFamilyAsync(userId, ct);
            if (result == null)
            {
                return NoContent();
            }
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the complete skill profile of a user including language skills,
        /// core skills, memberships, and achievements.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item><description><c>200 OK</c> with user skill profile.</description></item>
        /// <item><description><c>404 NotFound</c> if no details are available for the user.</description></item>
        /// <item><description><c>500 InternalServerError</c> if an error occurs.</description></item>
        /// </list>
        /// </returns>
        [HttpGet("user-skill-profile/{userId}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(typeof(UserSkillProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserSkillProfileAsync(int userId, CancellationToken ct)
        {
            
                var loggedUserId = _user.UserIdInt();
                if (loggedUserId <= 0)
                {
                    return Unauthorized("Invalid user information in token.");
                }

                var loggedCompanyId = _user.CompanyId();
                if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct) || await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewAll, ct))
                    return await GetUserSkillProfile(userId, ct);
                else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
                {
                    var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                    if (targetUser == null)
                        return NotFound($"User {userId} not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view user skill for users in your own company.");

                    return await GetUserSkillProfile(userId, ct);
                }
                else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
                {
                    if (userId != loggedUserId)
                        throw new ForbiddenException("You can only view user skill of your own.");
                    var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                    if (targetUser == null)
                        return NotFound($"User {userId} not found.");

                    return await GetUserSkillProfile(userId, ct);
                }
                throw new ForbiddenException("You do not have permission to retrieve contact and family details.");
           
        }

        private async Task<IActionResult> GetUserSkillProfile(int userId, CancellationToken ct)
        {
            var result = await _userManagementService.GetUserSkillProfileAsync(userId, ct);
            //if (result == null)
            //    return NotFound($"No skill profile found for user with ID {userId}.");
            if (result == null)
            {
                return NoContent();
            }
            return Ok(result);
        }


        /// <summary>
        /// Retrieves personal information of a user based on access permissions.
        /// </summary>
        /// <remarks>
        /// - <b>Super Admin:</b> Can view any user's personal info.<br/>
        /// - <b>HR (ManageHr):</b> Can view users within their company.<br/>
        /// - <b>Regular User (ViewOwn):</b> Can view only their own info.
        /// </remarks>
        /// <param name="userId">The ID of the user whose personal info is requested.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Returns user personal information if authorized; otherwise, an appropriate HTTP error.</returns>
        /// <response code="200">Personal info retrieved successfully.</response>
        /// <response code="401">Invalid or missing authentication token.</response>
        /// <response code="403">Access denied due to insufficient permissions.</response>
        /// <response code="404">User not found.</response>
        [HttpGet("view-user-personal-info/{userId}")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> ViewUserInfo(int userId, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var loggedCompanyId = _user.CompanyId();
            if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct) || await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewAll, ct))
                return await GetViewUserInfo(userId, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view user personal info of users in your own company.");

                return await GetViewUserInfo(userId, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId != loggedUserId)
                    throw new ForbiddenException("You can only view user personal info of your own.");
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");

                return await GetViewUserInfo(userId, ct);
            }
            throw new ForbiddenException("You do not have permission to retrieve personal info of users.");
        }


        private async Task<IActionResult> GetViewUserInfo(int userId, CancellationToken ct)
        {
            var result = await _userManagementService.ViewPersonalUserInfoAsync(userId, ct);
            //if (result == null)
            //    return NotFound($"No user found with ID {userId}");
            if (result == null)
            {
                return NoContent();
            }
            return Ok(result);
        }
        /// <summary>
        /// Retrieves an employee profile based on user ID with role-based access validation.
        /// </summary>
        /// <remarks>
        /// - Super Admin: Can view any profile.<br/>
        /// - HR (ManageHr): Can view profiles within their company.<br/>
        /// - Regular User (ViewOwn): Can view only their own profile.
        /// </remarks>
        /// <param name="userId">The ID of the employee whose profile is requested.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Returns the employee profile if authorized and found; otherwise an appropriate HTTP error.</returns>
        /// <response code="200">Profile retrieved successfully.</response>
        /// <response code="401">Invalid or missing authentication token.</response>
        /// <response code="403">Access denied due to insufficient permissions.</response>
        /// <response code="404">Requested user not found.</response>
        [HttpGet("userprofile/others")]
        public async Task<IActionResult> GetEmployeeProfile([FromQuery] int userId, CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var loggedCompanyId = _user.CompanyId();
            if (await _permissionValidator.IsSuperAdmin(loggedUserId, ct) || await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserViewAll, ct))
                return await GetEmployeeProfileAsync(userId, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view employee profile in your own company.");

                return await GetEmployeeProfileAsync(userId, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId != loggedUserId)
                    throw new ForbiddenException("You can only view your own employee profile.");
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");

                return await GetEmployeeProfileAsync(userId, ct);
            }
            throw new ForbiddenException("You do not have permission to retrieve personal info of users.");
        }

        private async Task<IActionResult> GetEmployeeProfileAsync(int userId, CancellationToken ct = default)
        {
            var profile = await _userManagementService.GetEmployeeProfileAsync(userId);
            if (profile == null)
            {
                return NoContent();
            }
            return Ok(profile);
        }


        /// <summary>
        /// Retrieves educational details for a specified user.
        /// HR can view any employee’s details.
        /// Regular users can view only their own details.
        /// </summary>
        [HttpGet("educational-details")]
        [Authorize]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeEducationDetails([FromQuery] int userId, CancellationToken ct)
        {
            AppLogger.Debug("[Controller] Entering GetEmployeeEducationDetails");

            if (userId <= 0)
            {
                AppLogger.Warn("[Controller] Invalid userId received.");
                return BadRequest("Invalid userId.");
            }

            var loggedInUserId = _user.UserIdInt();
            if (loggedInUserId <= 0)
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            // HR permission — can view any user's education details
            if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                var result = await _userManagementService.GetEmployeeEducationDetailsAsync(userId, ct);
                AppLogger.Info($"[Controller] HR fetched education details for UserId={userId} by LoggedInUser={loggedInUserId}");
                AppLogger.Debug("[Controller] Exiting GetEmployeeEducationDetails");
                return Ok(result);
            }

            //  Self-view permission — can view only own details
            if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                if (userId != loggedInUserId)
                {
                    AppLogger.Warn($"[Controller] Unauthorized view attempt. TokenUser={loggedInUserId}, PayloadUser={userId}");
                    return Forbid("You are not allowed to view other users' education details.");
                }

                var result = await _userManagementService.GetEmployeeEducationDetailsAsync(userId, ct);
                AppLogger.Info($"[Controller] User fetched own education details. UserId={userId}");
                AppLogger.Debug("[Controller] Exiting GetEmployeeEducationDetails");
                return Ok(result);
            }

            AppLogger.Warn($"[Controller] Forbidden view attempt by User={loggedInUserId}");
            AppLogger.Debug("[Controller] Exiting GetEmployeeEducationDetails");
            return Forbid("You do not have permission to view education details.");
        }

        /// <summary>
        /// Retrieves the detailed portfolio information for a specific user.
        /// </summary>
        /// <remarks>
        /// This endpoint is used to fetch the employee portfolio data for a given <c>userId</c>.
        /// 
        /// <para><b>Access Control:</b></para>
        /// <list type="bullet">
        ///   <item>
        ///     <description>
        ///     Users with the <b>ViewOwn</b> permission can only access their own portfolio.  
        ///     Attempting to access another user's portfolio will result in a <see cref="ForbiddenException"/>.
        ///     </description>
        ///   </item>
        ///   <item>
        ///     <description>
        ///     Users with the <b>ManageHr</b> permission can access any employee's portfolio.
        ///     </description>
        ///   </item>
        /// </list>
        ///
        /// <para><b>Validation:</b></para>
        /// <list type="bullet">
        ///   <item><description>Checks if the user ID from the token is valid (greater than zero).</description></item>
        ///   <item><description>Performs permission validation based on role and assigned privileges.</description></item>
        ///   <item><description>Ensures the requested user exists in the system.</description></item>
        /// </list>
        ///
        /// <para><b>Responses:</b></para>
        /// <list type="bullet">
        ///   <item><description><b>200 OK</b> – Returns the portfolio details of the specified user.</description></item>
        ///   <item><description><b>401 Unauthorized</b> – Returned when the token does not contain valid user information.</description></item>
        ///   <item><description><b>403 Forbidden</b> – Returned when the logged-in user does not have permission to view the requested portfolio.</description></item>
        ///   <item><description><b>404 Not Found</b> – Returned when the specified user ID does not exist.</description></item>
        /// </list>
        /// </remarks>
        /// <param name="userId">The unique identifier of the user whose portfolio is to be retrieved.</param>
        /// <param name="ct">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> containing the employee portfolio data 
        /// if found; otherwise returns the appropriate HTTP error response.
        /// </returns>
        /// <response code="200">Returns the portfolio data of the specified user.</response>
        /// <response code="401">If the logged-in user's token is invalid.</response>
        /// <response code="403">If the logged-in user lacks permission to access the portfolio.</response>
        /// <response code="404">If the specified user ID is not found.</response>
        [HttpGet("{userId:int}/portfolio")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        public async Task<IActionResult> GetPortfolio(int userId, CancellationToken ct)
        {
            var logUserId = _user.UserIdInt();
            if (logUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(logUserId, PermissionConstants.UserManagement.UserProfileViewSelf))
            {
                if (userId != logUserId)
                {
                    throw new ForbiddenException("You are only allowed to view your own portfolio.");
                }
            }
            else if (!await _user.HasPermissionAsync(logUserId, PermissionConstants.UserManagement.UserProfileViewCompany))
            {
                throw new ForbiddenException("You do not have permission to view employee portfolios.");
            }

            var dto = await _userManagementService.GetPortfolioAsync(userId, ct);
            if (dto == null)
            {
                return NotFound($"Employee {userId} not found.");
            }

            return Ok(dto);
        }

        //[HttpGet("company-Employee-Architecture-hierarchy")]
        //public async Task<IActionResult> GetCompanyHierarchy(Guid companyId, CancellationToken ct)
        //{
        //    var TokenCompanyId = _user.CompanyId();

        //    if (companyId == Guid.Empty || companyId != TokenCompanyId)
        //    {
        //        AppLogger.Warn($"[Controller] Unauthorized GetWhatsNew attempt for Company={companyId}");
        //        return Unauthorized("Invalid company information in token");
        //    }

        //    var result = await _userManagementService.GetCompanyEmployeeArchitectureHierarchyAsync(companyId, ct);
        //    return Ok(result);
        //}



    }

}

