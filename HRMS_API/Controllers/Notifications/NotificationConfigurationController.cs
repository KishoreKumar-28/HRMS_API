using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Notifications;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net;

namespace HRMS_API.Controllers.Notifications
{
    /// <summary>
    /// Controller responsible for managing Notification Configuration operations,
    /// including creation, update, retrieval, and soft deletion of notification templates
    /// configured at the company or branch level.
    /// </summary>
    /// <remarks>
    /// This controller is part of the HRMS Notifications module.
    /// It provides endpoints to manage system-level notification settings for specific
    /// modules and submodules. All operations are secured and respect user and company-level scoping.
    /// </remarks>
    /// <response code="200">Operation completed successfully.</response>
    /// <response code="201">New notification configuration created successfully.</response>
    /// <response code="400">Invalid request or missing required parameters.</response>
    /// <response code="404">The specified notification configuration could not be found.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]

    public class NotificationConfigurationController : ControllerBase
    {
        private readonly INotificationConfigurationService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationConfigurationController"/> class.
        /// </summary>
        /// <param name="service">
        /// The <see cref="INotificationConfigurationService"/> instance used to handle
        /// business logic for notification configuration operations.
        /// </param>
        /// <param name="currentUserAccessor">
        /// The <see cref="CurrentUserAccessor"/> instance used to access details
        /// of the currently authenticated user (e.g., UserId, CompanyId, BranchId).
        /// </param>
        /// <param name="permissionSettings">
        /// The <see cref="PermissionSettings"/> configuration instance containing
        /// permission and access control settings for the current environment.
        /// </param>
        /// <remarks>
        /// This constructor initializes controller dependencies that handle user context,
        /// authorization validation, and service-layer operations.
        /// </remarks>
        public NotificationConfigurationController(INotificationConfigurationService service, CurrentUserAccessor currentUserAccessor, IOptions<PermissionSettings> options, IUserPermissionValidator userPermissionValidator)
        {
            _service = service;
            _user = currentUserAccessor;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
        }

        /// <summary>
        /// Creates a new Notification Configuration entry.
        /// </summary>
        /// <param name="dto">The DTO containing notification configuration details to create.</param>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>
        /// Returns 201 Created with the created record ID on success,
        /// 400 Bad Request for invalid input,
        /// or 500 Internal Server Error for unexpected exceptions.
        /// </returns>
        [HttpPost("create")]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] NotificationConfigurationDTO dto, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid or missing user identity.");
            
             if (! await _user.HasPermissionAsync(userId, _options.NotificationConfiguration.NotificationConfigurationManage))
                return Forbid("You do not have permission to create notification configurations.");

            await _service.CreateAsync(dto, userId, ct);
            return StatusCode((int)HttpStatusCode.Created, new
            {
                Message = "Notification configuration created successfully."                
            });
        }

        /// <summary>
        /// Updates an existing Notification Configuration record.
        /// </summary>
        /// <param name="dto">The DTO containing updated notification configuration details.</param>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>
        /// Returns 200 OK if updated successfully,
        /// 404 Not Found if record doesn’t exist,
        /// or 400 Bad Request for invalid data.
        /// </returns>
        [HttpPut("update")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] NotificationConfigurationUpdateDTO dto, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            if (!await _user.HasPermissionAsync(userId, _options.NotificationConfiguration.NotificationConfigurationManage))
                return Forbid("You do not have permission to create notification configurations.");

            await _service.UpdateAsync(dto, userId, ct);
            return Ok(new { Message = "Notification configuration updated successfully." });
        }

        /// <summary>
        /// Retrieves Notification Configurations filtered by Company, Branch, or ID.
        /// </summary>
        /// <param name="companyId">The company ID (required).</param>
        /// <param name="branchId">The optional branch ID for filtering.</param>
        /// <param name="notificationConfigId">The optional notification configuration ID.</param>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>
        /// Returns 200 OK with list of configurations,
        /// or 400 Bad Request if company ID is missing.
        /// </returns>
        [HttpGet("get")]
        [ProducesResponseType(typeof(IEnumerable<NotificationConfigurationGetDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get(
            [FromQuery] Guid companyId,
            [FromQuery] int? branchId,
            [FromQuery] long? notificationConfigId,
            CancellationToken ct)
        {            
            if (companyId == Guid.Empty)
                return BadRequest(new { Message = "Company ID is required." });

            var data = await _service.GetByCompanyBranchOrIdAsync(companyId, branchId, notificationConfigId, ct);
            return Ok(data);
        }

        /// <summary>
        /// Soft deletes a Notification Configuration record (marks as inactive).
        /// </summary>
        /// <param name="companyId">The company ID (required).</param>
        /// <param name="branchId">The optional branch ID.</param>
        /// <param name="notificationConfigId">The NotificationConfigId to delete.</param>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>
        /// Returns 200 OK if deleted successfully,
        /// 404 Not Found if record not found,
        /// or 400 Bad Request if validation fails.
        /// </returns>
        [HttpDelete("delete")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(
            [FromQuery] Guid companyId,
            [FromQuery] int? branchId,
            [FromQuery] long notificationConfigId,
            CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            if (!await _user.HasPermissionAsync(userId, _options.NotificationConfiguration.NotificationConfigurationManage))
                return Forbid("You do not have permission to create notification configurations.");

            var success = await _service.SoftDeleteAsync(companyId, branchId, notificationConfigId, userId, ct);

            return NoContent();
        }
    }
}
