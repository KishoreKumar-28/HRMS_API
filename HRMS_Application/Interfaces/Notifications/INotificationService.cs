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
        Task<int> SendNotificationAsync(int userId, string title, string message, string? actionUrl, CancellationToken ct);
        Task<List<HRMS_Domain.Models.Entity.Notification>> GetUserNotificationsAsync(bool? isRead, CancellationToken ct);
        Task MarkAsReadAsync(int id, CancellationToken ct);
    }
}
