using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IContactAddressService
    {
        Task<PagedResult<ContactAddressDto>> GetContactAddressListAsync(
         int loggedInUserId,
         int? userId = null,
         int? addressId = null,
         bool? isActive = null,
         string? searchText = null,
         int pageNo = 1,
         int pageSize = 10,
         Guid? companyId = null,
         short? branchId = null,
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
        Task<ContactAddress> GetContactAddressByIdAsync(int addressId, CancellationToken ct);
    }
}
