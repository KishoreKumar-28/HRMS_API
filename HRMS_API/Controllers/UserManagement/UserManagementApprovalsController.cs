using HRMS_Application.Interfaces.Approvals;
using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Approvals;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace HRMS_API.Controllers.Approvals
{
    /// <summary>
    /// Controller for handling User Management checklist approvals.
    /// Provides a unified endpoint for updating the status of different checklists
    /// such as Achievements, Bank Info, Certification Courses, Core Skills, Membership, Language Data, and References.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/approvals")]
    [Authorize] 
    public class UserManagementApprovalsController : ControllerBase
    {
        private readonly IUserManagementApprovals _approvalService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IMasterService _masterService;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="UserManagementApprovalsController"/> class.
        /// </summary>
        /// <param name="approvalService">Service responsible for handling user management approval workflows.</param>
        /// <param name="user">Provides access to the currently authenticated user's context and claims.</param>
        /// <param name="options">Provides access to configured permission settings.</param>
        /// <param name="userPermissionValidator">Validator for checking user roles and permission access.</param>
        /// <param name="masterService">Service for fetching master data and related configurations.</param>
        public UserManagementApprovalsController(IUserManagementApprovals approvalService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator userPermissionValidator, IMasterService masterService)
        {
            _approvalService = approvalService;
            _user = user;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
            _masterService= masterService;
        }

        /// <summary>
        /// Updates the status of a checklist record.
        /// </summary>
        /// <param name="request">Checklist update request DTO</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>True if status updated successfully</returns>
        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateChecklistStatus(
            [FromBody] UpdateChecklistStatusRequest request,
            CancellationToken ct)
        {
            try
            {
                var userId = _user.UserIdInt();
                if (userId <= 0)
                {
                    return Unauthorized("Invalid user information in token.");
                }
             
                if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
                {
                    await _approvalService.UpdateChecklistStatusAsync(request, userId, ct);


                    return Ok(new
                    {
                        Success = true,
                        Message = true
                            ? $"All records ({request.RecordIds.Count()}) updated successfully."
                            : "No changes were applied."
                    });
                }
                else
                {
                    return Forbid("You do not have permission to approve pending approval.");
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Approvals.UpdateChecklistStatus | Error: {ex.Message}", ex);
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves a paginated list of pending approval requests with optional search and filtering.
        /// </summary>
        /// <param name="searchText">Optional text to filter pending approvals by employee name, code, or related fields.</param>
        /// <param name="pageNo">Optional page number for pagination (defaults to first page).</param>
        /// <param name="pageSize">Optional number of records per page.</param>
        /// <param name="ct">Cancellation token to cancel the operation if needed.</param>
        /// <returns>
        /// Returns a list of <see cref="PendingApprovalDto"/> items representing pending approvals.
        /// </returns>
        /// <response code="200">Successfully retrieved the list of pending approvals.</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="403">If the user lacks permission to view pending approvals.</response>
        [HttpGet("pending")]
           public async Task<ActionResult<List<PendingApprovalDto>>> GetAllPendingApprovals(string? searchText = null,
        int? pageNo = null,
        int? pageSize = null, CancellationToken ct = default)
        {
            try
            {
                var userId = _user.UserIdInt();
                if (userId <= 0)
                {
                    return Unauthorized("Invalid user information in token.");
                }

                if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
                {
                    var companyId = _user.CompanyId();
                    var results = await _approvalService.GetAllPendingApprovalsAsync(companyId, searchText, pageNo, pageSize, ct);

                    var totalResults = await _approvalService.GetAllPendingApprovalsAsync(companyId, searchText, null, null, ct);

                    if (!results.Any())
                    {
                        return Ok(new
                        {
                            Success = true,
                            Message = "No pending approvals found.",
                            Items = new List<PendingApprovalDto>()
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        TotalCount = totalResults.Count,
                        PageNo = pageNo,
                        PageSize = pageSize,
                        Items = results
                    });
                }
                else
                {
                    return Forbid("You do not have permission to view pending approval.");
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Approvals.GetAllPendingApprovals | {ex.Message}", ex);
                return StatusCode(500, new { Success = false, Error = ex.Message });
            }
        }
    }
}
