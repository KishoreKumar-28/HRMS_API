using HRMS_Application.Interfaces.HierarchyChart;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.HierarchyChart;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;


namespace HRMS_API.Controllers.HierarchyChart
{
    /// <summary>
    /// API controller for retrieving user hierarchy details.
    /// This includes the reporting manager (parent) and all direct reports (children).
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserHierarchyController : ControllerBase
    {
        private readonly IUserHierarchyService _userHierarchyService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="UserHierarchyController"/> class.
        /// </summary>
        /// <param name="userHierarchyService">The user hierarchy service used to fetch hierarchy data.</param>
        /// <param name="user">Accessor for current user context and claims.</param>
        /// <param name="options">Configured permission settings.</param>
        /// <param name="permissionValidator">Validator used to check user permissions.</param>
        /// <param name="userManagementService">Service for user management related operations.</param>

        public UserHierarchyController(IUserHierarchyService userHierarchyService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator, IUserManagementService userManagementService)
        {
            _userHierarchyService = userHierarchyService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }

        /// <summary>
        /// Retrieves the hierarchy for a user by finding their reporting manager 
        /// and all direct reports under that manager.
        /// </summary>
        /// <param name="userId">The user ID for which to fetch hierarchy.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK with parent and direct reports hierarchy,
        /// 404 NotFound if user or hierarchy not found.
        /// </returns>
        [HttpGet("get-user-hierarchy")]
        public async Task<IActionResult> GetUserHierarchyAsync([FromQuery] int userId, CancellationToken ct)
        {
            var result = await _userHierarchyService.GetUserHierarchyAsync(userId, ct);

            if (result == null)
                return NotFound($"No hierarchy found for user {userId}.");

            return Ok(result);
        }
        /// <summary>
        /// Get user hierarchy for the given userId (user and their direct reports).
        /// </summary>
        [HttpGet("{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserHierarchy(
     int userId,
     [FromQuery] string? searchText,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0) return Unauthorized("Invalid user information in token.");
            var loggedCompanyId = _user.CompanyId();
            var loggedBranchId = _user.BranchId();

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");

                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update users within your own company.");

                var hierarchyAll= await _userHierarchyService.GetHierarchyAllAsync(userId, loggedCompanyId, loggedBranchId, searchText, pageNo, pageSize);
                return Ok(hierarchyAll);
            }

            var hierarchy = await _userHierarchyService.GetHierarchyAsync(userId, searchText, pageNo, pageSize, ct);
            return Ok(hierarchy);
        }

        /// <summary>
        /// Gets all users under the given user's manager, grouped team-wise.
        /// If the given user is also a manager, their own team reports are included too.
        /// </summary>
        /// <param name="userId">The userId of the employee whose manager’s team structure is needed.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK with a list of teams and users,
        /// 404 NotFound if no manager or users are found.
        /// </returns>
        [HttpGet("get-manager-teams-users")]
        public async Task<IActionResult> GetManagerTeamsUsersAsync(
            int userId,
            CancellationToken ct)
        {
            if (!await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
                return Forbid("You do not have permission to view manager teams and users.");

            var result = await _userHierarchyService.GetManagerAndTeamsAsync(userId, ct);
            if (result == null)
                return NotFound($"No teams or users found for userId={userId}");

            return Ok(result);
        }
        /// <summary>
        /// Gets all users, optionally filtered by department.
        /// </summary>
        /// <param name="departmentId">Optional departmentId to filter users.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of UserCardDto</returns>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsersActionAsync(
            [FromQuery] int? departmentId = null,
            CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");
            var loggedCompanyId = _user.CompanyId();
            var loggedBranchId=_user.BranchId();
            return await GetAllUsersAsync(loggedCompanyId, loggedBranchId,departmentId, ct);
        }

        private async Task<IActionResult> GetAllUsersAsync(Guid? companyId=null,int? branchId=null,
            int? departmentId = null,
            CancellationToken ct = default)
        {
            var users= await _userHierarchyService.GetAllUsersAsync(companyId, branchId, departmentId, ct);
            return Ok(users);
        }
    }
}
