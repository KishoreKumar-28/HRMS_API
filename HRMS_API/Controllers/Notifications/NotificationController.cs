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
        private readonly INotificationService _svc;
        private readonly CurrentUserAccessor _me;

        /// <summary>  
        /// Initializes a new instance of the <see cref="NotificationController"/> class.  
        /// </summary>  
        /// <param name="svc">The notification service.</param>  
        /// <param name="me">The current user accessor.</param>  
        public NotificationController(INotificationService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>  
        /// Registers a device for notifications.  
        /// </summary>  
        /// <param name="dto">The device registration details.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>  
        [HttpPost("register-device")]
        public async Task<IActionResult> RegisterDevice([FromBody] RegisterDeviceDto dto, CancellationToken ct)
        {
            await _svc.RegisterDeviceAsync(dto.DeviceTypeId, dto.Token, ct);
            return Ok(new { message = "Device registered successfully." });
        }

        /// <summary>  
        /// Sends a notification to a user.  
        /// </summary>  
        /// <param name="dto">The notification details.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> containing the notification ID.</returns>  
        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] SendNotificationDto dto, CancellationToken ct)
        {
            var id = await _svc.SendNotificationAsync(dto.UserId, dto.Title, dto.Message, dto.ActionUrl, ct);
            return Ok(new { NotificationId = id });
        }

        /// <summary>  
        /// Retrieves notifications for the current user.  
        /// </summary>  
        /// <param name="isRead">Filter for read/unread notifications.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> containing the list of notifications.</returns>  
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] bool? isRead, CancellationToken ct)
        {
            var list = await _svc.GetUserNotificationsAsync(isRead, ct);
            return Ok(list);
        }

        /// <summary>  
        /// Marks a notification as read.  
        /// </summary>  
        /// <param name="id">The notification ID.</param>  
        /// <param name="ct">The cancellation token.</param>  
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>  
        [HttpPost("{id:int}/read")]
        public async Task<IActionResult> MarkRead(int id, CancellationToken ct)
        {
            await _svc.MarkAsReadAsync(id, ct);
            return NoContent();
        }
    }
}
