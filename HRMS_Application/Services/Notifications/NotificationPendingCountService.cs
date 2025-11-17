using HRMS_Application.Interfaces.Notifications;
using HRMS_Infrastructure.Interfaces.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Notifications
{
    public class NotificationPendingCountService:INotificationPendngCountServices
    {
        private INotificationPendingCount _notificationPendingCount;
       public NotificationPendingCountService(INotificationPendingCount notificationPendingCount) 
        {
            _notificationPendingCount = notificationPendingCount;
        }

        public async Task<int> GetPendingAttendanceRegularizationCount(int reportingToId, CancellationToken cancellationToken = default)
        {
            return await _notificationPendingCount.GetPendingAttendanceRegularizationCount(reportingToId, cancellationToken);
        }
    }
}
