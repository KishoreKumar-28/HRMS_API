using HRMS_Domain.Models.DTOs.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Notifications
{
    public interface INotificationConfigurationService
    {
        Task<long> CreateAsync(NotificationConfigurationDTO dto, int userId, CancellationToken cancellationToken = default);
        Task<long> UpdateAsync(NotificationConfigurationUpdateDTO dto, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<NotificationConfigurationGetDTO>> GetByCompanyBranchOrIdAsync(
            Guid companyId,
            int? branchId,
            long? notificationConfigId,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<NotificationConfigurationGetDTO>> GetByCompanyModuleAsync(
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
