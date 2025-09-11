using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;

namespace HRMS_Application.Services.UserManagement
{
    public class ContactAddressService : IContactAddressService
    {
        private readonly IContactAddress _contactAddress;

        public ContactAddressService(IContactAddress contactAddress)
        {
            _contactAddress = contactAddress;
        }

        public async Task<IEnumerable<ContactAddressDto>> GetContactAddressListAsync(
            int? userId = null,
            int? addressId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            return await _contactAddress.GetContactAddressListAsync(userId, addressId, isActive, ct);
        }

        public async Task<bool> CreateContactAddressAsync(ContactAddressInDto dto, CancellationToken ct = default)
        {
            return await _contactAddress.CreateContactAddressAsync(dto, ct);
        }

        public async Task<bool> UpdateContactAddressAsync(ContactAddressInDto dto, CancellationToken ct = default)
        {
            return await _contactAddress.UpdateContactAddressAsync(dto, ct);
        }

        public async Task<bool> DeleteContactAddressAsync(int addressId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _contactAddress.DeleteContactAddressAsync(addressId, deletedBy, reasonText, ct);
        }
    }
}
