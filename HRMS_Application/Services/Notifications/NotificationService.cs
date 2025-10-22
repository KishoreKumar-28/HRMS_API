using FirebaseAdmin.Messaging;
using FirebaseAdmin;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            var entity = new UserDevice
            {
                UserId = _me.UserIdInt(),
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                DeviceTypeId = deviceTypeId,
                FcmToken = token,
                IsActive = true
            };
            await _deviceRepo.UpsertAsync(entity, ct);
        }

        public async Task<int> SendNotificationAsync(int userId, string title, string message, string? actionUrl, CancellationToken ct)
        {
            var entity = new HRMS_Domain.Models.Entity.Notification
            {
                UserId = userId,
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                Title = title,
                Message = message,
                ActionUrl = actionUrl
            };
            var saved = await _notifRepo.AddAsync(entity, ct);

            var tokens = await _deviceRepo.GetActiveTokensAsync(userId, _me.CompanyId(), (short)_me.BranchId(), ct);
            if (tokens.Count == 0) return saved.NotificationId;

            var msg = new MulticastMessage
            {
                Tokens = tokens,
                Notification = new FirebaseAdmin.Messaging.Notification { Title = title, Body = message },
                Data = new Dictionary<string, string>
                {
                    ["notificationId"] = saved.NotificationId.ToString(),
                    ["actionUrl"] = actionUrl ?? string.Empty
                }
            };

            var res = await _messaging.SendMulticastAsync(msg, false, ct);
            for (int i = 0; i < res.Responses.Count; i++)
                if (!res.Responses[i].IsSuccess)
                    await _deviceRepo.DeactivateTokenAsync(tokens[i], ct);

            return saved.NotificationId;
        }

        public Task<List<HRMS_Domain.Models.Entity.Notification>> GetUserNotificationsAsync(bool? isRead, CancellationToken ct) =>
            _notifRepo.GetUserNotificationsAsync(_me.UserIdInt(), _me.CompanyId(), (short)_me.BranchId(), isRead, ct);

        public Task MarkAsReadAsync(int id, CancellationToken ct) =>
            _notifRepo.MarkAsReadAsync(id, _me.UserIdInt(), ct);
    }
}
