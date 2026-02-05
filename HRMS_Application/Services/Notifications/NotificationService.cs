using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Notifications;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.Notifications
{
    /// <summary>
    /// Handles business logic for notifications and device registration.
    /// </summary>
    public sealed class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notifRepo;
        private readonly IUserDeviceRepository _deviceRepo;
        private readonly IDeviceTypeRepository _deviceTypeRepo;
        private readonly FirebaseMessaging _messaging;
        private readonly CurrentUserAccessor _me;

        public NotificationService(
            INotificationRepository notifRepo,
            IUserDeviceRepository deviceRepo,
            IDeviceTypeRepository deviceTypeRepo, 
            FirebaseApp fbApp,
            CurrentUserAccessor me)
        {
            _notifRepo = notifRepo;
            _deviceRepo = deviceRepo;
            _deviceTypeRepo = deviceTypeRepo;
            _messaging = FirebaseMessaging.GetMessaging(fbApp);
            _me = me;
        }

        #region Register Device
        public async Task RegisterDeviceAsync(short deviceTypeId, string token, CancellationToken ct)
        {
            Guard.Positive(deviceTypeId, nameof(deviceTypeId));
            Guard.NotNull(token, nameof(token));

            var exists = await _deviceTypeRepo.ExistsAsync(deviceTypeId, ct);
            if (!exists)
                throw new InvalidOperationException($"Device Type ID '{deviceTypeId}' does not exist.");

            var entity = new UserDevice
            {
                UserId = _me.UserIdInt(),
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                DeviceTypeId = deviceTypeId,
                FcmToken = token.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _deviceRepo.UpsertAsync(entity, ct);
            AppLogger.Info($"Device registered for User {_me.UserIdInt()} (Type {deviceTypeId})");
        }
        #endregion

        #region Send Notification
        public async Task<int> SendNotificationAsync(
            int userId,
            string title,
            string message,
            string action,
            string entityId,
            CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            Guard.NotNull(title, nameof(title));
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(action, nameof(action));
            Guard.NotNull(entityId, nameof(entityId));

            var entity = new HRMS_Domain.Models.Entity.Notification
            {
                UserId = userId,
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                Title = title.Trim(),
                Message = message.Trim(),
                Action = action.Trim(),
                EntityId = entityId.Trim(),
                IsRead = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Save and audit handled in repo
            var saved = await _notifRepo.CreateAsync(entity, "Notification created and sent to FCM", _me.UserIdInt(), ct);
            AppLogger.Info($"Notification {saved.NotificationId} created for User {userId}");

            var tokens = await _deviceRepo.GetActiveTokensAsync(userId, _me.CompanyId(), (short)_me.BranchId(), ct);
            if (tokens.Count == 0)
            {
                AppLogger.Warn($"No active devices found for User {userId}");
                return saved.NotificationId;
            }

            var fcmMessage = new MulticastMessage
            {
                Tokens = tokens,
                Notification = new FirebaseAdmin.Messaging.Notification
                {
                    Title = title,
                    Body = message
                },
                Data = new Dictionary<string, string>
                {
                    ["notificationId"] = saved.NotificationId.ToString(),
                    ["action"] = action,
                    ["entityId"] = entityId,
                    ["timestamp"] = DateTime.UtcNow.ToString("o")
                }
            };

            var response = await _messaging.SendEachForMulticastAsync(fcmMessage, ct);
            AppLogger.Info($"FCM sent: {response.SuccessCount} success, {response.FailureCount} failed.");

            // Deactivate invalid tokens
            for (int i = 0; i < response.Responses.Count; i++)
            {
                if (!response.Responses[i].IsSuccess)
                {
                    var errorCode = response.Responses[i].Exception?.MessagingErrorCode;
                    if (errorCode == MessagingErrorCode.InvalidArgument ||
                        errorCode == MessagingErrorCode.Unregistered)
                    {
                        await _deviceRepo.DeactivateTokenAsync(tokens[i], ct);
                        AppLogger.Warn($"Deactivated invalid token for User {userId}");
                    }
                }
            }

            return saved.NotificationId;
        }


        #endregion
        #region Send Notification with company
        public async Task<int> SendNotificationAsync(
            int userId,
            Guid companyId,
            short? branchId,
            int senderId,
            string title,
            string message,
            string action,
            string entityId,
            CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            Guard.NotNull(title, nameof(title));
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(action, nameof(action));
            Guard.NotNull(entityId, nameof(entityId));

            var entity = new HRMS_Domain.Models.Entity.Notification
            {
                UserId = userId,
                CompanyId = companyId,
                BranchId = branchId,
                Title = title.Trim(),
                Message = message.Trim(),
                Action = action.Trim(),
                EntityId = entityId.Trim(),
                IsRead = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Save and audit handled in repo
            var saved = await _notifRepo.CreateAsync(entity, "Notification created and sent to FCM", senderId, ct);
            AppLogger.Info($"Notification {saved.NotificationId} created for User {userId}");

            var tokens = await _deviceRepo.GetActiveTokensAsync(userId, companyId, branchId, ct);
            if (tokens.Count == 0)
            {
                AppLogger.Warn($"No active devices found for User {userId}");
                return saved.NotificationId;
            }

            var fcmMessage = new MulticastMessage
            {
                Tokens = tokens,
                Notification = new FirebaseAdmin.Messaging.Notification
                {
                    Title = title,
                    Body = message
                },
                Data = new Dictionary<string, string>
                {
                    ["notificationId"] = saved.NotificationId.ToString(),
                    ["action"] = action,
                    ["entityId"] = entityId,
                    ["timestamp"] = DateTime.UtcNow.ToString("o")
                }
            };

            var response = await _messaging.SendEachForMulticastAsync(fcmMessage, ct);
            AppLogger.Info($"FCM sent: {response.SuccessCount} success, {response.FailureCount} failed.");

            // Deactivate invalid tokens
            for (int i = 0; i < response.Responses.Count; i++)
            {
                if (!response.Responses[i].IsSuccess)
                {
                    var errorCode = response.Responses[i].Exception?.MessagingErrorCode;
                    if (errorCode == MessagingErrorCode.InvalidArgument ||
                        errorCode == MessagingErrorCode.Unregistered)
                    {
                        await _deviceRepo.DeactivateTokenAsync(tokens[i], ct);
                        AppLogger.Warn($"Deactivated invalid token for User {userId}");
                    }
                }
            }

            return saved.NotificationId;
        }


        #endregion


        #region Send Bulk Notification to users
        public async Task<List<int>> SendNotificationsAsync(
            List<int> userIds,
            string title,
            string message,
            string action,
            string entityId,
            CancellationToken ct)
        {
            Guard.NotNull(userIds, nameof(userIds));            
            Guard.NotNull(title, nameof(title));
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(action, nameof(action));
            Guard.NotNull(entityId, nameof(entityId));

            var notificationIds = new List<int>();

            foreach (var userId in userIds)
            {
                try
                {
                    var id = await SendNotificationAsync(userId, title, message, action, entityId, ct);
                    notificationIds.Add(id);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"Failed to send notification to User {userId}: {ex.Message}", ex);
                }
            }

            return notificationIds;
        }

        #endregion

        #region Get Notifications
        public async Task<PagedResult<HRMS_Domain.Models.Entity.Notification>> GetUserNotificationsAsync(
            bool? isRead,
            int page,
            int pageSize,
            CancellationToken ct)
        {
            var result = await _notifRepo.GetUserNotificationsPagedAsync(
                _me.UserIdInt(),
                _me.CompanyId(),
                (short)_me.BranchId(),
                isRead,
                page,
                pageSize,
                ct);

            AppLogger.Info(
                $"Retrieved {result.Items.Count} notifications (Page {page}/{Math.Ceiling((double)result.TotalCount / pageSize)}) for user {_me.UserIdInt()}");

            return result;
        }
        #endregion

        #region Mark As Read
        public async Task MarkAsReadAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
        {
            Guard.NotNull(ids, nameof(ids));
            var userId = _me.UserIdInt();

            await _notifRepo.MarkAsReadAsync(
                ids,
                userId,
                "Notifications marked as read",
                userId,
                ct);

            AppLogger.Info($"Notifications [{string.Join(",", ids)}] marked as read by user {userId}");
        }

        #endregion
        public async Task MarkAllAsReadAsync(CancellationToken ct)
        {
            var userId = _me.UserIdInt();
            await _notifRepo.MarkAllAsReadAsync(userId, "All notifications marked as read", userId, ct);
            AppLogger.Info($"All notifications marked as read by user {userId}");
        }


        #region combined Notification Config & Send Notification        

        public async Task<List<int>> SendNotificationsAsync(
            Guid companyId,
            int? branchId,
            string moduleName,
            string? subModuleName,
            List<int> userIds,
            string title,
            string message,
            string action,
            string entityId,
            CancellationToken ct)
        {
            Guard.NotNull(userIds, nameof(userIds));
            Guard.NotNull(moduleName, nameof(moduleName));
            Guard.NotNull(action, nameof(action));
            Guard.NotNull(entityId, nameof(entityId));

            var notificationIds = new List<int>();

            var notifConfig = await _me.GetByCompanyModuleAsync(
                companyId,
                branchId,
                moduleName,
                subModuleName,
                ct);

            if (notifConfig != null)
            {
                if (!string.IsNullOrWhiteSpace(notifConfig.Title))
                    title = notifConfig.Title;

                if (!string.IsNullOrWhiteSpace(notifConfig.Description))
                    message = notifConfig.Description;

                if (!string.IsNullOrWhiteSpace(notifConfig.Action))
                    action = notifConfig.Action;
            }
            else
            {
                AppLogger.Warn($"No NotificationConfiguration found for CompanyId {companyId}, Module {moduleName}, SubModule {subModuleName}.");
            }

            foreach (var userId in userIds)
            {
                try
                {
                    var id = await SendNotificationAsync(userId, title, message, action, entityId, ct);
                    notificationIds.Add(id);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"Failed to send notification to User {userId}: {ex.Message}", ex);
                }
            }

            return notificationIds;
        }

        #endregion

        #region Soft Delete Notification
        public async Task SoftDeleteAsync(int notificationId, CancellationToken ct)
        {
            await _notifRepo.SoftDeleteAsync(
                notificationId,
                _me.UserIdInt(),
                _me.CompanyId(),
                (short)_me.BranchId(),
                ct);

            AppLogger.Info($"Notification {notificationId} soft deleted by user {_me.UserIdInt()}");
        }
        #endregion 

        #region Mark As Read By Entity IDs
        /// <summary>
        /// Marks all notifications for a specific user that match the given entity IDs and action as read.
        /// This is used to automatically clear notifications when related entities are processed.
        /// </summary>
        public async Task MarkAsReadByEntityIdsAsync(
            int userId,
            IEnumerable<string> entityIds,
            string? action,
            CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            Guard.NotNull(entityIds, nameof(entityIds));

            var entityIdList = entityIds.ToList();
            if (!entityIdList.Any())
            {
                AppLogger.Info($"No entity IDs provided for marking notifications as read (User: {userId})");
                return;
            }

            var query = _notifRepo.Query()
                .Where(n => n.UserId == userId &&
                            n.IsActive &&
                            !n.IsRead &&
                            entityIdList.Contains(n.EntityId));

            if (!string.IsNullOrWhiteSpace(action))
            {
                query = query.Where(n => n.Action == action);
            }

            var notifications = await query.ToListAsync(ct);

            if (!notifications.Any())
            {
                AppLogger.Info($"No matching notifications found to mark as read (User: {userId}, EntityIDs: {entityIdList.Count}, Action: {action ?? "any"})");
                return;
            }

            foreach (var notif in notifications)
            {
                notif.IsRead = true;
            }

            await _notifRepo.UpdateManyAsync(notifications, ct);

            AppLogger.Info(
                $"Marked {notifications.Count} notification(s) as read for User {userId} " +
                $"(EntityIDs: [{string.Join(", ", entityIdList)}], Action: {action ?? "any"})");
        }
        #endregion

    }
}
