using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Notifications;

namespace HRMS_Application.Services.Notifications
{
    public sealed class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notifRepo;
        private readonly IUserDeviceRepository _deviceRepo;
        private readonly FirebaseMessaging _messaging;
        private readonly CurrentUserAccessor _me;

        public NotificationService(
            INotificationRepository notifRepo,
            IUserDeviceRepository deviceRepo,
            FirebaseApp fbApp,
            CurrentUserAccessor me)
        {
            _notifRepo = notifRepo;
            _deviceRepo = deviceRepo;
            _messaging = FirebaseMessaging.GetMessaging(fbApp);
            _me = me;
        }

        public async Task RegisterDeviceAsync(short deviceTypeId, string token, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("Token cannot be empty", nameof(token));

            var entity = new UserDevice
            {
                UserId = _me.UserIdInt(),
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                DeviceTypeId = deviceTypeId,
                FcmToken = token,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _deviceRepo.UpsertAsync(entity, ct);
            AppLogger.Info($"Device registered for User {_me.UserIdInt()}, DeviceType: {deviceTypeId}");
        }

        public async Task<int> SendNotificationAsync(
            int userId,
            string title,
            string message,
            string? actionUrl,
            CancellationToken ct)
        {
            // Save notification to database
            var entity = new HRMS_Domain.Models.Entity.Notification
            {
                UserId = userId,
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                Title = title,
                Message = message,
                ActionUrl = actionUrl,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            var saved = await _notifRepo.AddAsync(entity, ct);
            AppLogger.Info($"Notification {saved.NotificationId} created for User {userId}: {title}");

            // Get device tokens
            var tokens = await _deviceRepo.GetActiveTokensAsync(
                userId,
                _me.CompanyId(),
                (short)_me.BranchId(),
                ct);

            if (tokens.Count == 0)
            {
                AppLogger.Warn($"No active devices found for User {userId}");
                return saved.NotificationId;
            }

            // Send FCM notification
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
                    ["actionUrl"] = actionUrl ?? string.Empty,
                    ["timestamp"] = DateTime.UtcNow.ToString("o")
                },
                Webpush = new WebpushConfig
                {
                    Notification = new WebpushNotification
                    {
                        Title = title,
                        Body = message,
                        Icon = "/notification-icon.png",
                        Badge = "/badge-icon.png"
                    },
                    FcmOptions = new WebpushFcmOptions
                    {
                        Link = actionUrl
                    }
                },
                Android = new AndroidConfig
                {
                    Priority = Priority.High,
                    Notification = new AndroidNotification
                    {
                        Title = title,
                        Body = message,
                        ClickAction = actionUrl,
                        Sound = "default"
                    }
                },
                Apns = new ApnsConfig
                {
                    Aps = new Aps
                    {
                        Alert = new ApsAlert
                        {
                            Title = title,
                            Body = message
                        },
                        Sound = "default",
                        Badge = 1
                    },
                    FcmOptions = new ApnsFcmOptions
                    {
                        AnalyticsLabel = "notification"
                    }
                }
            };

            var response = await _messaging.SendEachForMulticastAsync(fcmMessage, ct);

            AppLogger.Info($"FCM sent: {response.SuccessCount} succeeded, {response.FailureCount} failed out of {tokens.Count} devices");

            // Handle failed tokens
            for (int i = 0; i < response.Responses.Count; i++)
            {
                if (!response.Responses[i].IsSuccess)
                {
                    var errorCode = response.Responses[i].Exception?.MessagingErrorCode;
                    AppLogger.Warn($"Failed to send to token: {errorCode}");

                    if (errorCode == MessagingErrorCode.InvalidArgument ||
                        errorCode == MessagingErrorCode.Unregistered)
                    {
                        await _deviceRepo.DeactivateTokenAsync(tokens[i], ct);
                        AppLogger.Info($"Deactivated invalid token for User {userId}");
                    }
                }
            }

            return saved.NotificationId;
        }

        public async Task<List<HRMS_Domain.Models.Entity.Notification>> GetUserNotificationsAsync(
            bool? isRead,
            CancellationToken ct)
        {
            return await _notifRepo.GetUserNotificationsAsync(
                _me.UserIdInt(),
                _me.CompanyId(),
                (short)_me.BranchId(),
                isRead,
                ct);
        }

        public async Task MarkAsReadAsync(int id, CancellationToken ct)
        {
            await _notifRepo.MarkAsReadAsync(id, _me.UserIdInt(), ct);
            AppLogger.Info($"Notification {id} marked as read by User {_me.UserIdInt()}");
        }
    }
}