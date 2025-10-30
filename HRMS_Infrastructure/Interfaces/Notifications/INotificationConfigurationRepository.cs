using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Notifications
{
    public interface INotificationConfigurationRepository
    {
        Task<long> SaveAsync(NotificationConfiguration entity, CancellationToken cancellationToken = default);
        Task<IEnumerable<NotificationConfiguration>> GetAsync(long? id = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<NotificationConfiguration>> GetByCompanyBranchOrIdAsync(
            Guid companyId,
            int? branchId,
            long? notificationConfigId,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<NotificationConfiguration>> GetByCompanyModuleAsync(
            Guid companyId,
            int? branchId,
            string moduleName,
            string? subModuleName,
            CancellationToken cancellationToken = default);

        Task<bool> SoftDeleteAsync(
            Guid companyId,
            int? branchId,
            long notificationConfigId,
            int userId,
            CancellationToken cancellationToken = default);
    }
}
