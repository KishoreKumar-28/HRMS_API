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

        Task<bool> CreateContactAddressAsync(
            ContactAddressInDto dto,
            int loggedInUserId,
            CancellationToken ct = default);

        Task<bool> UpdateContactAddressAsync(
            ContactAddressInDto dto,
            int loggedInUserId,
            CancellationToken ct = default);

        Task<bool> DeleteContactAddressAsync(
            int addressId,
            int loggedInUserId,
            CancellationToken ct = default);
    }
}
