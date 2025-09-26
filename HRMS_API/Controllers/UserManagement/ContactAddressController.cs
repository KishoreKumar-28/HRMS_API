using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;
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
    [Route("api/contact-address")]
    [ApiController]
    public class ContactAddressController : ControllerBase
    {
        private readonly IContactAddressService _contactAddressService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        /// <summary>
        /// Initializes a new instance of the ContactAddressController.
        /// </summary>
        /// <param name="contactAddressService">Service for contact address operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public ContactAddressController(IContactAddressService contactAddressService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator)
        {
            _contactAddressService = contactAddressService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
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
        [HttpGet("get-all-contact-addresses")]
        public async Task<IActionResult> GetContactAddressList(
    CancellationToken ct,
    int? addressId = null,
    bool? isActive = null,
    int? userId = null,
    string? searchText = null,   
    int pageNo = 1,
    int pageSize = 10)
        {
            AppLogger.Debug("[Controller] Entering GetAllContactAddresses");

            var loguserId = _user.UserIdInt();
            if (loguserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var targetUserId = userId ?? 0;
            await _permissionValidator.ValidatePermissionAsync(loguserId, (int)targetUserId, "contact address", "view", ct);


            var result = await _contactAddressService.GetContactAddressListAsync(
                loguserId, userId, addressId, isActive, searchText, pageNo, pageSize, ct);

            AppLogger.Info($"[Controller] UserId={userId} fetched contact addresses. " +
                           $"Count={result.Items.Count()} TotalCount={result.TotalCount}");
            AppLogger.Debug("[Controller] Exiting GetAllContactAddresses");

            return Ok(result);
        }

        /// <summary>
        /// Creates a new contact address record for the current user.
        /// </summary>
        /// <param name="dto">Contact address transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>


        [HttpPost("create")]
        public async Task<IActionResult> CreateContactAddressAsync([FromBody] ContactAddressInDto dto, CancellationToken ct)
        {
            AppLogger.Debug("[Controller] Entering CreateContactAddressAsync");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            dto.CreatedBy = loggedInUserId;
           
            await _permissionValidator.ValidatePermissionAsync(loggedInUserId, (int)dto.UserId, "contact address", "create", ct);



            var result = await _contactAddressService.CreateContactAddressAsync(dto,loggedInUserId, ct);

            if (result)
                AppLogger.Info($"[Controller] Contact address created successfully. UserId={loggedInUserId}");
            else
                AppLogger.Error("[Controller] Failed to create contact address.");

            AppLogger.Debug("[Controller] Exiting CreateContactAddressAsync");
            return result ? Ok("Contact address created successfully.") : StatusCode(500, "Contact address creation failed.");
        }
        /// <summary>
        /// Updates an existing contact address record for the current user.
        /// </summary>
        /// <param name="dto">Contact address transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateContactAddressAsync([FromBody] ContactAddressInDto dto, CancellationToken ct)
        {
            AppLogger.Debug("[Controller] Entering UpdateContactAddressAsync");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            dto.EditedBy = loggedInUserId;
            await _permissionValidator.ValidatePermissionAsync(loggedInUserId, (int)dto.UserId, "contact address", "update", ct);


            var result = await _contactAddressService.UpdateContactAddressAsync(dto, loggedInUserId, ct);

            if (result)
                AppLogger.Info($"[Controller] Contact address updated successfully. AddressId={dto.AddressId}, UserId={loggedInUserId}");
            else
                AppLogger.Error($"[Controller] Failed to update contact address. AddressId={dto.AddressId}");

            AppLogger.Debug("[Controller] Exiting UpdateContactAddressAsync");
            return result ? Ok("Contact address updated successfully.") : StatusCode(500, "Contact address update failed.");
        }
        /// <summary>
        /// Deletes (soft delete) a contact address record by ID for the current user.
        /// </summary>
        /// <param name="addressId">ID of the contact address record to delete. Must be greater than zero.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if addressId is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{addressId}")]
        public async Task<IActionResult> DeleteContactAddress(int addressId, [FromQuery] string reason, CancellationToken ct)
        {
            AppLogger.Debug("[Controller] Entering DeleteContactAddress");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            if (addressId <= 0)
            {
                AppLogger.Warn("[Controller] Invalid addressId received.");
                return BadRequest("Invalid addressId.");
            }

            var result = await _contactAddressService.DeleteContactAddressAsync(addressId, loggedInUserId, ct);

            if (result)
                AppLogger.Info($"[Controller] Contact address soft deleted successfully. AddressId={addressId}, UserId={loggedInUserId}");
            else
                AppLogger.Error($"[Controller] Failed to delete contact address. AddressId={addressId}");

            AppLogger.Debug("[Controller] Exiting DeleteContactAddress");
            return result ? Ok("Contact address deleted successfully.") : StatusCode(500, "Failed to delete contact address.");
        }
    }
}
