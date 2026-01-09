using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Application.Services.UserOnboarding;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserOnboarding.PostofferDocuments
{
    /// <summary>
    /// Controller that handles operations related to post-offer approvals during the user onboarding process.
    /// </summary>
    /// <remarks>
    /// Secured controller; routes are prefixed with <c>api/postoffer-approval</c>.
    /// </remarks>
    [Authorize]
    [Route("api/postoffer-approval")]
    [ApiController]
    public class PostofferApprovalController : ControllerBase
    {
        private readonly IPostofferApprovalService _postofferApproval;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="PostofferApprovalController"/> class.
        /// </summary>
        /// <param name="postofferApproval">Service for pre-offer approval operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        /// <param name="permissionValidator">Validator for user permissions.</param>
        /// <param name="userManagementService">Service for user management operations.</param>
        public PostofferApprovalController(
          IPostofferApprovalService postofferApproval,
          CurrentUserAccessor user,
          IOptions<PermissionSettings> options,
          IUserPermissionValidator permissionValidator,
          IUserManagementService userManagementService)
        {
            _postofferApproval = postofferApproval;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }
        /// <summary>
        /// Retrieves the list of pre-offer approval documents for a specified company.
        /// </summary>
        /// <param name="pageNo">The page number for pagination (optional, default is 1).</param>
        /// <param name="pageSize">The number of items per page for pagination (optional, default is 10).</param>
        /// <param name="sortOrder">The sort order, either "asc" for ascending or "desc" for descending (optional, default is "asc").</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the list of pre-offer approval documents if found; otherwise, a suitable error response.
        /// </returns>
        [HttpGet("get-by-companyId")]
        public async Task<IActionResult> GetPostofferApprovalsByCompanyIdAsync(string type, string? searchText = null, int? pageNo = 1,
            int? pageSize = 10,
            string? sortOrder = "asc", CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (loggedCompanyId == Guid.Empty)
                return BadRequest("Invalid company information in token.");
            //var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            //if (isSuperAdmin)
            //    return await GetPostofferApprovalsByCompanyIdListAsync(loggedCompanyId, ct);
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                return await GetPostofferApprovalsByCompanyIdListAsync(loggedCompanyId, type, searchText, pageNo, pageSize, sortOrder, ct);
            }
            throw new ForbiddenException("You do not have permission to view Pre-offer approval documents.");
        }

        private async Task<IActionResult> GetPostofferApprovalsByCompanyIdListAsync(
    Guid companyId, string type, string? searchText = null, int? pageNo = 1,
            int? pageSize = 10,
            string? sortOrder = "asc",
    CancellationToken ct = default)
        {
            var result = await _postofferApproval.GetPostofferApprovalsAllUsersListAsync(companyId, type, searchText, pageNo, pageSize, sortOrder, ct);
            return Ok(result);
        }
        /// <summary>
        /// Retrieves the list of pre-offer approval documents based on provided filters.
        /// </summary>
        /// <param name="postofferEmpDocId">The unique identifier of the pre-offer employee document (optional).</param>
        /// <param name="postofferApprovalId">The unique identifier of the pre-offer approval (optional).</param>
        /// <param name="isActive">Specifies whether to filter by active status (optional).</param>
        /// <param name="companyId">The unique identifier of the company (optional).</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the list of pre-offer approval documents if found; otherwise, a suitable error response.
        /// </returns>

        [HttpGet("get-postoffer-approvals")]
        public async Task<IActionResult> GetPostofferApprovalsAsync(long? postofferEmpDocId = null,
    long? postofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null, CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
                return await GetPostofferApprovalsListAsync(postofferEmpDocId, postofferApprovalId, isActive, companyId, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                if (companyId == null)
                    companyId = loggedCompanyId;
                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer approvals for your assigned company.");
                return await GetPostofferApprovalsListAsync(postofferEmpDocId, postofferApprovalId, isActive, companyId, ct);
            }
            throw new ForbiddenException("You do not have permission to view Pre-offer approval documents.");
        }

        private async Task<IActionResult> GetPostofferApprovalsListAsync(
   long? postofferEmpDocId = null,
    long? postofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default)
        {
            var result = await _postofferApproval.GetPostofferApprovalsListAsync(postofferEmpDocId, postofferApprovalId, isActive, companyId, ct);
            //if (result == null || !result.Any())
            //    return NotFound("No Pre-offer approval documents found for this company.");
            return Ok(result);
        }
        /// <summary>
        /// Retrieves the list of pre-offer approval documents for a specified user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user whose pre-offer approvals are requested.</param>
        /// <param name="type">The type of pre-offer approval documents to retrieve.</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the list of pre-offer approval documents for the specified user.
        /// Returns <see cref="UnauthorizedObjectResult"/> when the current token does not contain valid user information.
        /// Returns <see cref="NotFoundObjectResult"/> when the specified user does not exist.
        /// Throws <see cref="SendGrid.Helpers.Errors.Model.ForbiddenException"/> when the caller lacks permission to view the resource.
        /// </returns>
        /// <remarks>
        /// Secured endpoint. Route: <c>GET api/Postoffer-approval/get-by-userid/{userId}</c>.
        /// Super admins can retrieve any user's pre-offer approvals. Users with the onboarding document manage permission
        /// can retrieve approvals only for users in their assigned company.
        /// </remarks>
        [HttpGet("get-by-userid")]
        public async Task<IActionResult> GetPostofferApprovalsByUserIdAsync(int userId, string type, int? candidateId, CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
                return await GetPostofferApprovalsByUserIdListAsync(userId, type, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                if (candidateId.HasValue)
                {
                    var candidateUser = await _userManagementService.GetTempUserByCandidateIdAsync(candidateId.Value, ct);
                    if (candidateUser == null)
                        return NotFound("The specified candidate user does not exist.");
                    if (candidateUser.CompanyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view Pre-offer approvals for your assigned company.");
                    var users = await _userManagementService.GetUserByTempIdAsync(candidateUser.TempUserId, ct);
                    return await GetPostofferApprovalsByUserIdListAsync(users.UserId, type, ct);
                }

                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound("The specified user does not exist.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer approvals for your assigned company.");
                return await GetPostofferApprovalsByUserIdListAsync(userId, type, ct);
            }
            throw new ForbiddenException("You do not have permission to view Pre-offer approval documents.");
        }
        private async Task<IActionResult> GetPostofferApprovalsByUserIdListAsync(
    int userId, string type,
    CancellationToken ct = default)
        {
            var result = await _postofferApproval.GetPostofferApprovalUserAsync(userId, type, ct);
            return Ok(result);
        }
        /// <summary>
        /// Updates the status of pre-offer approval documents in bulk for a specified user.
        /// </summary>
        /// <param name="dto">The DTO containing user ID, status ID, comments, and a list of pre-offer employee document IDs to update.</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the result of the update operation.
        /// Returns <see cref="UnauthorizedObjectResult"/> when the current token does not contain valid user information.
        /// Throws <see cref="SendGrid.Helpers.Errors.Model.ForbiddenException"/> when the caller lacks permission to update the resource.
        /// </returns>
        [HttpPut("update-postoffer-approval-status")]
        public async Task<IActionResult> UpdatePostofferApprovalStatusAsync(PostofferApprovalUpdateDto dto, CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var result = await _postofferApproval.UpadatePostofferApprovalBulkAsync(dto, ct);
                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to update Pre-offer approval documents.");
        }

    }
}
