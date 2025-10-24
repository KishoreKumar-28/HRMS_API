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
        Task<Notification> CreateAsync(Notification entity, string reason, int createdBy, CancellationToken ct = default);
        Task<List<Notification>> GetUserNotificationsAsync(int userId, Guid companyId, short branchId, bool? isRead, CancellationToken ct = default);
        Task MarkAsReadAsync(int id, int userId, string reason, int editedBy, CancellationToken ct = default);
    }
}
