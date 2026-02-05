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

        /// <summary>
        /// Marks all notifications for a specific user that match the given entity IDs and action as read.
        /// This is used to automatically clear notifications when the related entities are processed (e.g., approved/rejected).
        /// Common use cases: Regularization approvals, Leave approvals, WFH approvals, etc.
        /// </summary>
        /// <param name="userId">The user whose notifications should be marked as read</param>
        /// <param name="entityIds">List of entity IDs (as strings) to match against notification EntityId</param>
        /// <param name="action">Optional action filter (e.g., "REGULARIZATION_REVIEW", "LEAVE_APPROVAL"). If null, marks all matching entity IDs regardless of action.</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Task representing the asynchronous operation</returns>
        Task MarkAsReadByEntityIdsAsync(
            int userId,
            IEnumerable<string> entityIds,
            string? action,
            CancellationToken ct);
    }
}
