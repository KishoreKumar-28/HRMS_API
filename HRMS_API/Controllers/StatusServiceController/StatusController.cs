using HRMS_Application.Interfaces.StatusService;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HRMS_Application.Interfaces.Permissions;

namespace HRMS_API.Controllers.StatusServiceController
{
    [Authorize]
    [Route("api/status")]
    [ApiController]
    public class StatusServiceController : ControllerBase
    {
        public readonly IStatusService _statusService;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly CurrentUserAccessor _user;
        public StatusServiceController(IStatusService statusService, IUserPermissionValidator permissionValidator, CurrentUserAccessor user)
        {
            _statusService = statusService;
            _permissionValidator = permissionValidator;
            _user = user;
        }
        /// <summary>
        /// Gets all active statuses.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK with a list of active statuses,
        /// 404 NotFound if no active statuses exist.
        /// </returns>
        [HttpGet("get-active-statuses")]
        public async Task<IActionResult> GetActiveStatusesAsync(CancellationToken ct)
        {
            var logUserId = _user.UserIdInt();
            if (logUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var result = await _statusService.GetActiveStatusesAsync(ct);

            if (result == null || !result.Any())
                return NotFound("No active statuses found.");

            return Ok(result);
        }

    }
}
