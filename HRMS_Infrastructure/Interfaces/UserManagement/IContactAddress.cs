using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IContactAddress
    {
        Task<bool> IsActiveUserExists(int userId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<ContactAddress> ContactAddresses, int TotalCount)> GetContactAddressListAsync(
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

        Task<ContactAddress?> GetByIdAsync(int addressId, CancellationToken ct = default);

        Task SaveAsync(ContactAddress entity, CancellationToken ct = default);

        Task UpdateAsync(ContactAddress entity, CancellationToken ct = default);

        Task DeleteAsync(ContactAddress entity, CancellationToken ct = default);

    }
}
