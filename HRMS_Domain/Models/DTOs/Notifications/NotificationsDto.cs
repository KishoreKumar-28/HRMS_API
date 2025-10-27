using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Notifications
{
    public sealed record RegisterDeviceDto(short DeviceTypeId, string Token);
    
    /// <summary>
    /// DTO for sending notifications with action and entity ID for cross-platform compatibility
    /// </summary>
    /// <param name="UserId">The ID of the user to send notification to</param>
    /// <param name="Title">The notification title</param>
    /// <param name="Message">The notification message</param>
    /// <param name="Action">The action type (e.g., "VIEW_LEAVE_DETAILS", "VIEW_ATTENDANCE", etc.)</param>
    /// <param name="EntityId">The ID of the entity related to the action (e.g., leave ID, attendance ID, etc.)</param>
    public sealed record SendNotificationDto(int UserId, string Title, string Message, string Action, string EntityId);
}
