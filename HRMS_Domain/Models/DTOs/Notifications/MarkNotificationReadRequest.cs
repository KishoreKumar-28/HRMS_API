using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Notifications
{
    public sealed class MarkNotificationReadRequest
    {
        public IReadOnlyCollection<int> NotificationIds { get; set; } = [];
    }
}
