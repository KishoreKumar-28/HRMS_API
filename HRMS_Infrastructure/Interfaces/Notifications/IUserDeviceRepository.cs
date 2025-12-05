using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Notifications
{
    public interface IUserDeviceRepository
    {
        Task UpsertAsync(UserDevice entity, CancellationToken ct = default);
        Task<List<string>> GetActiveTokensAsync(int userId, Guid companyId, short? branchId, CancellationToken ct = default);
        Task DeactivateTokenAsync(string token, CancellationToken ct = default);
    }
}
