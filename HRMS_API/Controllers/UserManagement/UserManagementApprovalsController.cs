using HRMS_Application.Interfaces.Approvals;
using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Configuration;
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
                //Guid comId = _user.CompanyId();
                // await _permissionValidator.ValidateUserManagementAdmin(userId, ct);
                if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageUsers, ct))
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

        // <summary>
        // Get all pending approvals across all checklists.
        // </summary>
        // <param name = "ct" > CancellationToken </ param >
        // < returns > List of pending approvals</returns>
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

                if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageUsers, ct))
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
