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
        Task<Notification> AddAsync(Notification entity, CancellationToken ct);
        Task<List<Notification>> GetUserNotificationsAsync(int userId, Guid companyId, short branchId, bool? isRead, CancellationToken ct);
        Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct);
    }
}
