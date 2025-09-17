using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IContactAddress
    {
        Task<IEnumerable<ContactAddress>> GetContactAddressListAsync(
      int? userId = null,
      int? addressId = null,
      bool? isActive = null,
      CancellationToken ct = default);

        Task<ContactAddress?> GetByIdAsync(int addressId, CancellationToken ct = default);

        Task SaveAsync(ContactAddress entity, CancellationToken ct = default);

        Task UpdateAsync(ContactAddress entity, CancellationToken ct = default);

        Task DeleteAsync(ContactAddress entity, CancellationToken ct = default);

    }
}
