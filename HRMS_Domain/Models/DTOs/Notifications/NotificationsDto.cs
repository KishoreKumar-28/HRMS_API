using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Notifications
{
    public sealed record RegisterDeviceDto(short DeviceTypeId, string Token);
    public sealed record SendNotificationDto(int UserId, string Title, string Message, string? ActionUrl);
}
