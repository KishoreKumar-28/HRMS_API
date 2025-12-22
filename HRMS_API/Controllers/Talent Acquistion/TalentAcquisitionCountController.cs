using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;


namespace HRMS_API.Controllers.Talent_Acquistion
{
    /// <summary>
    /// Controller for Talent Acquisition count related endpoints.
    /// </summary>
    [Authorize]
    [Route("api/talent-acquisition-count")]
    [ApiController]
    public class TalentAcquisitionCountController(
    ITalentAcquisitionCountService talentAcquisitionCountService,
    CurrentUserAccessor user,
    IOptions<PermissionSettings> options,
    IUserPermissionValidator permissionValidator,
    IUserManagementService userManagementService)
    : ControllerBase
    {
        private readonly ITalentAcquisitionCountService _talentAcquisitionCountService = talentAcquisitionCountService;
        private readonly CurrentUserAccessor _user = user;
        private readonly PermissionSettings _options = options.Value;
        private readonly IUserPermissionValidator _permissionValidator = permissionValidator;
        private readonly IUserManagementService _userManagementService = userManagementService;

        /// <summary>
        /// Gets the count of pending MRF (Manpower Requisition Form) items for the current user.
        /// </summary>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>The count of pending MRF items if the user has permission; otherwise, an error response.</returns>
        [HttpGet("mrf-pending-count")]
        public async Task<IActionResult> GetMRFPendingCount(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
           
                var count = await _talentAcquisitionCountService.GetMRFPendingCountAsync(userId, ct);
                return Ok(count);
           
        }
        /// <summary>
        /// Gets the count of pending interview items for the current user.
        /// </summary>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>The count of pending intervie
        [HttpGet("interview-pending-count")]
        public async Task<IActionResult> GetInterviewPendingCount(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            var count = await _talentAcquisitionCountService.GetInterviewPendingCountAsync(userId, ct);
            return Ok(count);

        }
    }
}
