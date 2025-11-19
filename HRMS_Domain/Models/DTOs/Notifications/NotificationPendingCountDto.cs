using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Notifications
{
    public class NotificationPendingCountDto
    {
        public int AttendanceRegularizationPendingCount { get; set; } = 0;
        public int LeaveRequestPendingCount { get; set; } = 0;
        public int WFHPendingCount { get; set; } = 0;
        public int CompOffPendingCount { get; set; } = 0;
    }
}
