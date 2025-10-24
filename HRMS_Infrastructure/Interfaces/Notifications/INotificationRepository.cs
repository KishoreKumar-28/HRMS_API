using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Notifications
{
    public interface INotificationRepository
    {
        Task<HRMS_Domain.Models.Entity.Notification> AddAsync(
            HRMS_Domain.Models.Entity.Notification entity,
            CancellationToken ct);

        Task<List<HRMS_Domain.Models.Entity.Notification>> GetUserNotificationsAsync(
            int userId,
            Guid companyId,
            short branchId,
            bool? isRead,
            CancellationToken ct);

        Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct);
    }
}
