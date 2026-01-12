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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing contact address records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/contact-address")]
    [ApiController]
    public class ContactAddressController : ControllerBase
    {
        private readonly IContactAddressService _contactAddressService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the ContactAddressController.
        /// </summary>
        /// <param name="contactAddressService">Service for contact address operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public ContactAddressController(IContactAddressService contactAddressService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator, IUserManagementService userManagementService)
        {
            _contactAddressService = contactAddressService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }
        /// <summary>
        /// Gets a paged list of contact addresses with optional filters (addressId, isActive).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="addressId">Optional address ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <returns>
        /// 200 OK with paged contact address list, 401 Unauthorized if user is invalid.
        /// </returns>
        /// <summary>
        /// Retrieves a paginated list of employee contact addresses for the logged-in user or all employees (for HR).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="addressId">Filter by specific address ID.</param>
        /// <param name="isActive">Filter by active status.</param>
        /// <param name="userId">Optional target user ID (HR only).</param>
        /// <param name="searchText">Search text for filtering addresses.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <returns>Paginated list of contact addresses.</returns>
        [HttpGet("get-all-contact-addresses")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetContactAddressList(
            CancellationToken ct,
            int? addressId = null,
            bool? isActive = null,
            int? userId = null,
            string? searchText = null,
            int pageNo = 1,
            int pageSize = 10)
        {
            AppLogger.Debug("[Controller] Entering GetContactAddressList");

            if (pageNo <= 0)
                return BadRequest("pageNo must be greater than zero.");
            if (pageSize <= 0)
                return BadRequest("pageSize must be greater than zero.");

            var loggedInUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (loggedInUserId <= 0)
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
                {
                    // HR can view any employee’s contact address within same company/branch
                    var result = await _contactAddressService.GetContactAddressListAsync(
                        loggedInUserId,
                        userId,
                        addressId,
                        isActive,
                        searchText,
                        pageNo,
                        pageSize,
                        companyId,
                        branchId,
                        ct);

                    return Ok(result);
                }
                else if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
                {
                    // Regular employee can view only their own contact address
                    var result = await _contactAddressService.GetContactAddressListAsync(
                        loggedInUserId,
                        loggedInUserId, // restrict to own data
                        addressId,
                        isActive,
                        searchText,
                        pageNo,
                        pageSize,
                        companyId,
                        branchId,
                        ct);

                    return Ok(result);
                }

                return Forbid();
            }
            catch (Exception ex)
            {
                AppLogger.Error("[Controller] Error in GetContactAddressList");
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
            finally
            {
                AppLogger.Debug("[Controller] Exiting GetContactAddressList");
            }
        }


        /// <summary>
        /// Creates a new employee contact address record for the current user.
        /// </summary>
        /// <param name="dto">Employee contact address transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 201 Created on success, 400 BadRequest if input is invalid, 
        /// 401 Unauthorized if user is invalid, 403 Forbidden if no permission, 
        /// 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateEmployeeContactAddressAsync([FromBody] ContactAddressInDto dto, CancellationToken ct)
        {
            if (dto == null)
                return BadRequest("Invalid input.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid or missing User ID in token.");
            var loggedCompanyId = _user.CompanyId();
            try
            {
                // SuperAdmin check — can only create their own record
                if (await _permissionValidator.IsSuperAdmin(userId))
                {
                    if (dto.UserId != userId)
                        return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });

                    await _contactAddressService.CreateContactAddressAsync(dto, userId, ct);
                    return StatusCode(StatusCodes.Status201Created);
                }

                // Check if the user has permission to add their own contact address
                if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf))
                {
                    if (dto.UserId == userId)
                    {
                        await _contactAddressService.CreateContactAddressAsync(dto, userId, ct);
                    }
                    else
                    {
                        return Forbid(); // Prevent creating for another user without HR rights
                    }
                }
                // HRs can create contact address for any employee
                else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate))
                {
                    var targetUser = await _userManagementService.GetUserByIdAsync((int)dto.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User {dto.UserId} not found.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new InvalidOperationException("You can only create contact address data of users for your own company.");
                    await _contactAddressService.CreateContactAddressAsync(dto, userId, ct);
                }
                else
                {
                    return Forbid(); // No sufficient permission
                }

                return StatusCode(StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error while creating contact address for UserId={userId}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing contact address record.
        /// </summary>
        [HttpPut("update")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateContactAddressAsync([FromBody] ContactAddressInDto dto, CancellationToken ct)
        {
            AppLogger.Debug("[Controller] Entering UpdateContactAddressAsync");

            if (dto == null)
                return BadRequest("Invalid request payload.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid or missing User ID in token.");

            if (dto.UserId <= 0)
                return BadRequest("UserId in payload must be a valid positive integer.");
            var loggedCompanyId = _user.CompanyId();
            try
            {
                // SuperAdmin check — can only update their own contact address
                if (await _permissionValidator.IsSuperAdmin(userId))
                {
                    var targetData = await _contactAddressService.GetContactAddressByIdAsync(dto.AddressId, ct);
                    if (targetData == null)
                    {
                        AppLogger.Warn($"[Controller] Contact address not found for update. AddressId={dto.AddressId}, UserId={dto.UserId}");
                        return NotFound("Contact address not found.");
                    }
                  
                    if (dto.UserId != userId || targetData.UserId!=userId)
                    {
                        AppLogger.Warn($"[Controller] SuperAdmin unauthorized update attempt. TokenUser={userId}, PayloadUser={dto.UserId}");
                        return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });
                    }

                    await _contactAddressService.UpdateContactAddressAsync(dto, userId, ct);
                    AppLogger.Info($"[Controller] Contact address updated successfully by SuperAdmin. AddressId={dto.AddressId}, UserId={userId}");
                    return Ok("Contact address updated successfully.");
                }

                // HR permission — can update any employee contact address
                if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
                {
                    var targetData = await _contactAddressService.GetContactAddressByIdAsync(dto.AddressId, ct);
                    if (targetData == null)
                    {
                        AppLogger.Warn($"[Controller] Contact address not found for update. AddressId={dto.AddressId}, UserId={dto.UserId}");
                        return NotFound("Contact address not found.");
                    }
                    var targetUser = await _userManagementService.GetUserByIdAsync(targetData.UserId, ct);
                    if (targetUser == null)
                        return NotFound($"User {dto.UserId} not found.");

                    if (targetData == null || targetData.UserId != dto.UserId)
                        throw new InvalidOperationException("Contact address does not belong to the specified user.");

                    if (targetUser.CompanyId != loggedCompanyId)
                        throw new InvalidOperationException("You can only update contact address data of users for your own company.");

                    await _contactAddressService.UpdateContactAddressAsync(dto, userId, ct);
                    AppLogger.Info($"[Controller] Contact address updated successfully by HR. AddressId={dto.AddressId}, UserId={userId}");
                    return Ok("Contact address updated successfully.");
                }

                // Regular user — can update only their own contact address
                if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf, ct))
                {
                    var targetData = await _contactAddressService.GetContactAddressByIdAsync(dto.AddressId, ct);
                    if (targetData == null)
                    {
                        AppLogger.Warn($"[Controller] Contact address not found for update. AddressId={dto.AddressId}, UserId={dto.UserId}");
                        return NotFound("Contact address not found.");
                    }

                    if (dto.UserId != userId || targetData.UserId != userId)
                    {
                        AppLogger.Warn($"[Controller] Unauthorized update attempt. TokenUser={userId}, PayloadUser={dto.UserId}");
                        return Forbid("You are not allowed to update another user's contact address.");
                    }

                    await _contactAddressService.UpdateContactAddressAsync(dto, userId, ct);
                    AppLogger.Info($"[Controller] Contact address updated successfully by User. AddressId={dto.AddressId}, UserId={userId}");
                    return Ok("Contact address updated successfully.");
                }

                AppLogger.Warn($"[Controller] Forbidden update attempt by User={userId}");
                return Forbid("You do not have permission to update contact address.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error updating contact address. UserId={userId}, Message={ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            finally
            {
                AppLogger.Debug("[Controller] Exiting UpdateContactAddressAsync");
            }
        }


        /// <summary>
        /// Deletes (soft delete) a cHrontact address record by ID for the current user or HR.
        /// </summary>
        [HttpDelete("delete/{addressId}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteContactAddress(int addressId, [FromQuery] string reason, [FromQuery] int userIdInPayload, CancellationToken ct)
        {
            AppLogger.Debug("[Controller] Entering DeleteContactAddress");

            if (addressId <= 0)
                return BadRequest("Invalid addressId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
               
                if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct))
                {
                    await _contactAddressService.DeleteContactAddressAsync(addressId, userId, ct);
                    AppLogger.Info($"[Controller] Contact address deleted successfully by HR. AddressId={addressId}, UserId={userId}");
                    return Ok("Contact address deleted successfully.");
                }

              
                else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDeleteSelf, ct))
                {
                    if (userIdInPayload != userId)
                    {
                        AppLogger.Warn($"[Controller] Unauthorized delete attempt. TokenUser={userId}, PayloadUser={userIdInPayload}");
                        return Forbid("You are not allowed to delete another user's contact address.");
                    }

                    await _contactAddressService.DeleteContactAddressAsync(addressId, userId, ct);
                    AppLogger.Info($"[Controller] Contact address deleted successfully by User. AddressId={addressId}, UserId={userId}");
                    return Ok("Contact address deleted successfully.");
                }

                AppLogger.Warn($"[Controller] Forbidden delete attempt by User={userId}");
                return Forbid("You do not have permission to delete contact address.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error deleting contact address. UserId={userId}, Message={ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            finally
            {
                AppLogger.Debug("[Controller] Exiting DeleteContactAddress");
            }
        }

    }
}
