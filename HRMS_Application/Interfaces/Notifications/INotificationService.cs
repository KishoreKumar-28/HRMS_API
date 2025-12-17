using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Notifications
{
    public interface INotificationService
    {
        Task RegisterDeviceAsync(short deviceTypeId, string token, CancellationToken ct);
        
        /// <summary>
        /// Sends a notification with action and entity ID for cross-platform compatibility
        /// </summary>
        /// <param name="userId">The ID of the user to send notification to</param>
        /// <param name="title">The notification title</param>
        /// <param name="message">The notification message</param>
        /// <param name="action">The action type (e.g., "VIEW_LEAVE_DETAILS", "VIEW_ATTENDANCE")</param>
        /// <param name="entityId">The ID of the entity related to the action</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The notification ID</returns>
        Task<int> SendNotificationAsync(int userId, string title, string message, string action, string entityId, CancellationToken ct);
        Task<int> SendNotificationAsync(int userId, Guid companyId, short? branchId, int senderId, string title, string message, string action, string entityId, CancellationToken ct);
        Task<List<int>> SendNotificationsAsync(
            List<int> userIds,
            string title,
            string message,
            string action,
            string entityId,
            CancellationToken ct);
        

        Task<PagedResult<HRMS_Domain.Models.Entity.Notification>> GetUserNotificationsAsync(
                    bool? isRead,
                    int page,
                    int pageSize,
                    CancellationToken ct);
        Task MarkAsReadAsync(IReadOnlyCollection<int> ids, CancellationToken ct); Task MarkAllAsReadAsync(CancellationToken ct);

        Task<List<int>> SendNotificationsAsync(
            Guid companyId,
            int? branchId,
            string moduleName,
            string? subModuleName,
            List<int> userIds,
            string title,
            string message,
            string action,
            string entityId,
            CancellationToken ct);

        Task SoftDeleteAsync(int notificationId, CancellationToken ct);
    }
}
