using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Models.DTOs.Notifications;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Notifications
{
    /// <summary>  
    /// Controller for managing notifications.  
    /// </summary>  
    [ApiController]
    [Authorize]
    [Route("api/notifications")]
    public sealed class NotificationController : ControllerBase
    {
        private readonly INotificationPendngCountServices _notificationPendingCountServices;
        private readonly INotificationService _svc;

        /// <summary>  
        /// Initializes a new instance of the <see cref="NotificationController"/> class.  
        /// </summary>  
        /// <param name="svc">The notification service.</param>
        /// <param name="notificationPendingCountServices"></param>  
        public NotificationController(INotificationService svc, INotificationPendngCountServices notificationPendingCountServices)
        {
            _svc = svc;
            _notificationPendingCountServices = notificationPendingCountServices;
        }

        /// <summary>  
        /// Registers a device for notifications.  
        /// </summary>  
        /// <param name="dto">The device registration details.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An action result indicating the outcome of the operation.</returns>  
        [HttpPost("register-device")]
        public async Task<IActionResult> RegisterDevice([FromBody] RegisterDeviceDto dto, CancellationToken ct)
        {
            await _svc.RegisterDeviceAsync(dto.DeviceTypeId, dto.Token, ct);
            return Ok(new { message = "Device registered successfully." });
        }

        /// <summary>  
        /// Sends a notification to a user with action and entity ID for cross-platform compatibility.
        /// </summary>  
        /// <param name="dto">The notification details.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An action result containing the notification ID.</returns>  
        /// <example>
        /// Example request body:
        /// {
        ///   "userId": 123,
        ///   "title": "Leave Application Approved",
        ///   "message": "Your leave application has been approved",
        ///   "action": "VIEW_LEAVE_DETAILS",
        ///   "entityId": "456"
        /// }
        /// </example>
        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] SendNotificationDto dto, CancellationToken ct)
        {
            var id = await _svc.SendNotificationAsync(dto.UserId, dto.Title, dto.Message, dto.Action, dto.EntityId, ct);
            return Ok(new { NotificationId = id });
        }

        /// <summary>  
        /// Retrieves notifications for the current user.  
        /// </summary>  
        /// <param name="isRead">Filter for read/unread notifications.</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>A list of notifications.</returns>  
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] bool? isRead,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var result = await _svc.GetUserNotificationsAsync(isRead, page, pageSize, ct);
            return Ok(result);
        }

        /// <summary>
        /// Marks the specified notifications as read for the current user.
        /// </summary>
        /// <param name="req">The request containing the notification IDs to mark as read.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An action result indicating the outcome of the operation.</returns>
        [HttpPost("read")]
        public async Task<IActionResult> MarkRead(
            [FromBody] MarkNotificationReadRequest req,
            CancellationToken ct)
        {
            if (req?.NotificationIds == null || !req.NotificationIds.Any())
                return BadRequest("Notification IDs are required.");

            await _svc.MarkAsReadAsync(req.NotificationIds, ct);
            return Ok();
        }

        /// <summary>  
        /// Marks all notifications as read.  
        /// </summary>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An action result indicating the outcome of the operation.</returns>  
        [HttpPost("read-all")]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
        {
            await _svc.MarkAllAsReadAsync(ct);
            return Ok();
        }
        /// <summary>
        /// Retrieves the count of pending notifications for a specific reporting manager.
        /// </summary>
        /// <param name="reportingToId">The ID of the reporting manager.</param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>An IActionResult containing the count of pending notifications.</returns>
        [HttpGet("pending-count/{reportingToId}")]
        public async Task<IActionResult> GetNotificationPendingCount(int reportingToId, CancellationToken ct)
        {
            var count = await _notificationPendingCountServices.GetNotificationPendingCount(reportingToId, ct);
            return Ok(count);
        }

        /// <summary>
        /// Soft deletes a notification for the current user.
        /// </summary>
        /// <param name="id">The notification ID.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>No content.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> SoftDelete(int id, CancellationToken ct)
        {
            await _svc.SoftDeleteAsync(id, ct);
            return Ok();
        }
    }
}