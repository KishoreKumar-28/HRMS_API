using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Application.Services.UserOnboarding;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserOnboarding.PreofferDocuments
{
    /// <summary>
    /// Controller that handles operations related to pre-offer approvals during the user onboarding process.
    /// </summary>
    /// <remarks>
    /// Secured controller; routes are prefixed with <c>api/preoffer-approval</c>.
    /// </remarks>
    [Authorize]
    [Route("api/preoffer-approval")]
    [ApiController]
    public class PreofferApprovalController : ControllerBase
    {
        private readonly IPreofferApprovalService _preofferApproval;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="PreofferApprovalController"/> class.
        /// </summary>
        /// <param name="preofferApproval">Service for pre-offer approval operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        /// <param name="permissionValidator">Validator for user permissions.</param>
        /// <param name="userManagementService">Service for user management operations.</param>
        public PreofferApprovalController(
          IPreofferApprovalService preofferApproval,
          CurrentUserAccessor user,
          IOptions<PermissionSettings> options,
          IUserPermissionValidator permissionValidator,
          IUserManagementService userManagementService)
        {
            _preofferApproval = preofferApproval;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }
        /// <summary>
        /// Retrieves the list of pre-offer approval documents for a specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the list of pre-offer approval documents if found; otherwise, a suitable error response.
        /// </returns>
        [HttpGet("get-by-companyId/{companyId:Guid}")]
        public async Task<IActionResult> GetPreofferApprovalsByCompanyIdAsync(Guid companyId, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
                return await GetPreofferApprovalsByCompanyIdListAsync(companyId, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, _options.Onboarding.DocumentsManage, ct))
            {
                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer approvals for your assigned company.");
                return await GetPreofferApprovalsByCompanyIdListAsync(companyId, ct);
            }
            throw new ForbiddenException("You do not have permission to view Pre-offer approval documents.");
        }

        private async Task<IActionResult> GetPreofferApprovalsByCompanyIdListAsync(
    Guid companyId,
    CancellationToken ct = default)
        {
            var result = await _preofferApproval.GetPreofferApprovalsAllUsersListAsync(companyId, ct);
            return Ok(result);
        }
        /// <summary>
        /// Retrieves the list of pre-offer approval documents based on provided filters.
        /// </summary>
        /// <param name="preofferEmpDocId">The unique identifier of the pre-offer employee document (optional).</param>
        /// <param name="preofferApprovalId">The unique identifier of the pre-offer approval (optional).</param>
        /// <param name="isActive">Specifies whether to filter by active status (optional).</param>
        /// <param name="companyId">The unique identifier of the company (optional).</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the list of pre-offer approval documents if found; otherwise, a suitable error response.
        /// </returns>

        [HttpGet("get-preoffer-approvals")]
        public async Task<IActionResult> GetPreofferApprovalsAsync(long? preofferEmpDocId = null,
    long? preofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null, CancellationToken ct=default)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
                return await GetPreofferApprovalsListAsync(preofferEmpDocId, preofferApprovalId, isActive,companyId, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, _options.Onboarding.DocumentsManage, ct))
            {
                if(companyId == null)
                    companyId = loggedCompanyId;
                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer approvals for your assigned company.");
                return await GetPreofferApprovalsListAsync(preofferEmpDocId, preofferApprovalId, isActive, companyId, ct);
            }
            throw new ForbiddenException("You do not have permission to view Pre-offer approval documents.");
        }

        private async Task<IActionResult> GetPreofferApprovalsListAsync(
   long? preofferEmpDocId = null,
    long? preofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default)
        {
            var result = await _preofferApproval.GetPreofferApprovalsListAsync(preofferEmpDocId, preofferApprovalId, isActive, companyId, ct);
            if (result == null || !result.Any())
                return NotFound("No Pre-offer approval documents found for this company.");
            return Ok(result);
        }

        [HttpGet("get-by-userid/{userId:int}")]
        public async Task<IActionResult> GetPreofferApprovalsByUserIdAsync(int userId, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
                return await GetPreofferApprovalsByUserIdListAsync(userId, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, _options.Onboarding.DocumentsManage, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound("The specified user does not exist.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer approvals for your assigned company.");
                return await GetPreofferApprovalsByUserIdListAsync(userId, ct);
            }
            throw new ForbiddenException("You do not have permission to view Pre-offer approval documents.");
        }
        private async Task<IActionResult> GetPreofferApprovalsByUserIdListAsync(
int userId,
CancellationToken ct = default)
        {
            var result = await _preofferApproval.GetPreofferApprovalUserAsync(userId, ct);
            return Ok(result);
        }

    }
}
