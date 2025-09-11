using HRMS_Domain.Models.DTOs.UserManagement;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IContactAddressService
    {
        Task<IEnumerable<ContactAddressDto>> GetContactAddressListAsync(
            int? userId = null,
            int? addressId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreateContactAddressAsync(ContactAddressInDto dto, CancellationToken ct = default);

        Task<bool> UpdateContactAddressAsync(ContactAddressInDto dto, CancellationToken ct = default);

        Task<bool> DeleteContactAddressAsync(int addressId, int deletedBy, string reasonText, CancellationToken ct = default);
    }
}
