using HRMS_Domain.Models.DTOs.Attendance;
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
        Task<PagedResult<Notification>> GetUserNotificationsPagedAsync(
                    int userId,
                    Guid companyId,
                    short branchId,
                    bool? isRead,
                    int page,
                    int pageSize,
                    CancellationToken ct = default);
        Task MarkAsReadAsync(
               IReadOnlyCollection<int> ids,
               int userId,
               string reason,
               int editedBy,
               CancellationToken ct = default);
        Task MarkAllAsReadAsync(int userId, string reason, int editedBy, CancellationToken ct = default);
        Task SoftDeleteAsync(int notificationId, int userId, Guid companyId, short branchId, CancellationToken ct = default);

        /// <summary>
        /// Returns a queryable for notifications to enable custom filtering
        /// </summary>
        IQueryable<Notification> Query();

        /// <summary>
        /// Updates multiple notification entities in a single operation
        /// </summary>
        Task UpdateManyAsync(IEnumerable<Notification> notifications, CancellationToken ct = default);
    }
}
