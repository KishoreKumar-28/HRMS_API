using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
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
        public async Task<IActionResult> GetContactAddressList(CancellationToken ct, int? userId = null, int? addressId = null, bool? isActive = null)
        {
            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");
            if (addressId.HasValue && addressId <= 0)
                return BadRequest("addressId must be greater than zero.");

            var result = await _contactAddressService.GetContactAddressListAsync(userId, addressId, isActive, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateContactAddressAsync([FromBody] ContactAddressInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid contact address input.");
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required.");

            try
            {
                var result = await _contactAddressService.CreateContactAddressAsync(dto, ct);
                return result ? Ok("Contact address created successfully.") : StatusCode(500, "Contact address creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateContactAddressAsync([FromBody] ContactAddressInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid contact address input.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                return BadRequest("EditedBy is required.");

            try
            {
                var result = await _contactAddressService.UpdateContactAddressAsync(dto, ct);
                return result ? Ok("Contact address updated successfully.") : StatusCode(500, "Contact address update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{addressId}")]
        public async Task<IActionResult> DeleteContactAddress(int addressId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (addressId <= 0 || deletedBy <= 0)
                return BadRequest("Invalid addressId or deletedBy.");

            try
            {
                var result = await _contactAddressService.DeleteContactAddressAsync(addressId, deletedBy, reason, ct);
                return result ? Ok("Contact address deleted successfully.") : StatusCode(500, "Failed to delete contact address.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
