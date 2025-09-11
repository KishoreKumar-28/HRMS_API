using HRMS_Domain.Models.DTOs.UserManagement;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IContactAddress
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
