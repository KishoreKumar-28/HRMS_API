using HRMS_Domain.Models.DTOs.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Notifications
{
    public interface INotificationPendngCountServices
    {
        Task<NotificationPendingCountDto> GetNotificationPendingCount(int reportingToId, CancellationToken cancellationToken = default);
    }
}
