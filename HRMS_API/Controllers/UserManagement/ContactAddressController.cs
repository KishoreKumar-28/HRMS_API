using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactAddressController : ControllerBase
    {
        private readonly IContactAddressService _contactAddressService;
        private readonly CurrentUserAccessor _user;

        public ContactAddressController(IContactAddressService contactAddressService, CurrentUserAccessor user)
        {
            _contactAddressService = contactAddressService;
            _user = user;
        }

        [HttpGet("GetAllContactAddresses")]
        public async Task<IActionResult> GetContactAddressList(
            CancellationToken ct,
            int? addressId = null,
            bool? isActive = null)
        {
            AppLogger.Debug("[Controller] Entering GetAllContactAddresses");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            IEnumerable<ContactAddressDto> result;

            if (_user.Roles.Contains("Basic User"))
                result = await _contactAddressService.GetContactAddressListAsync(loggedInUserId, addressId, isActive, ct);
            else
                result = await _contactAddressService.GetContactAddressListAsync(null, addressId, isActive, ct);

            AppLogger.Info($"[Controller] UserId={loggedInUserId} fetched contact addresses. Count={result.Count()}");
            AppLogger.Debug("[Controller] Exiting GetAllContactAddresses");
            return Ok(result);
        }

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
            dto.UserId = loggedInUserId;

            var result = await _contactAddressService.CreateContactAddressAsync(dto,loggedInUserId, ct);

            if (result)
                AppLogger.Info($"[Controller] Contact address created successfully. UserId={loggedInUserId}");
            else
                AppLogger.Error("[Controller] Failed to create contact address.");

            AppLogger.Debug("[Controller] Exiting CreateContactAddressAsync");
            return result ? Ok("Contact address created successfully.") : StatusCode(500, "Contact address creation failed.");
        }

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

            var result = await _contactAddressService.UpdateContactAddressAsync(dto, loggedInUserId, ct);

            if (result)
                AppLogger.Info($"[Controller] Contact address updated successfully. AddressId={dto.AddressId}, UserId={loggedInUserId}");
            else
                AppLogger.Error($"[Controller] Failed to update contact address. AddressId={dto.AddressId}");

            AppLogger.Debug("[Controller] Exiting UpdateContactAddressAsync");
            return result ? Ok("Contact address updated successfully.") : StatusCode(500, "Contact address update failed.");
        }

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
