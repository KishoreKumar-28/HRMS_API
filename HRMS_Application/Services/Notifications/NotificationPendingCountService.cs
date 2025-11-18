using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Models.DTOs.Notifications;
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

        public async Task<NotificationPendingCountDto> GetNotificationPendingCount(int reportingToId, CancellationToken cancellationToken = default)
        {
            int regularizeCount= await _notificationPendingCount.GetPendingAttendanceRegularizationCount(reportingToId, cancellationToken);
            int compOffCount= await _notificationPendingCount.GetPendingCompOffCount(reportingToId, cancellationToken);
            int leaveCount= await _notificationPendingCount.GetPendingLeaveApproveCount(reportingToId, cancellationToken);
            int wfhCount= await _notificationPendingCount.GetPendingWFHCount(reportingToId, cancellationToken);
            NotificationPendingCountDto dto = new NotificationPendingCountDto();
            dto.AttendanceRegularizationPendingCount= regularizeCount;
            dto.CompOffPendingCount= compOffCount;
            dto.LeaveRequestPendingCount= leaveCount;
            dto.WFHPendingCount= wfhCount;
            return dto;
        }
    }
}
