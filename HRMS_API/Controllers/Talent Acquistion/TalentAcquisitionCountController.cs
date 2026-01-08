using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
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

        ///// <summary>
        ///// Gets the count of pending MRF (Manpower Requisition Form) items for the current user.
        ///// </summary>
        ///// <param name="ct">Cancellation token for the async operation.</param>
        ///// <returns>The count of pending MRF items if the user has permission; otherwise, an error response.</returns>
        //[HttpGet("candidate-process-pending-count")]
        //public async Task<IActionResult> GetMRFPendingCount(CancellationToken ct)
        //{
        //    var userId = _user.UserIdInt();
        //    if (userId <= 0)
        //        return Unauthorized("Invalid user information in token.");
           
        //        var count = await _talentAcquisitionCountService.GetMRFPendingCountAsync(userId, ct);
        //        return Ok(count);
           
        //}
        /// <summary>
        /// Gets the count of pending interview items for the current user.
        /// </summary>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>The count of pending interview items.</returns>
        [HttpGet("interview-pending-count")]
        public async Task<IActionResult> GetInterviewPendingCount(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            var count = await _talentAcquisitionCountService.GetInterviewPendingCountAsync(userId, ct);
            return Ok(count);

        }
        /// <summary>
        /// Gets the count of pending MRF items for the CEO review.
        /// </summary>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>The count of pending MRF items for CEO review.</returns>
        [HttpGet("ceo-mrf-pending-count")]
        public async Task<IActionResult> GetCEOPendingCount(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (await _user.HasPermissionAsync(userId, _options.MRFPermissions.MRFApprove, ct))
            {
                var count = await _talentAcquisitionCountService.GetCEOPendingMRFCountAsync(companyId, ct);
                return Ok(count);
            }
            else
            {
                var ret = new CEOPendingMRFCountDto();
                return Ok(ret);
            }

        }
        /// <summary>
        /// Gets the count of MRF (Manpower Requisition Form) items assigned to HR for the current company.
        /// </summary>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>The count of MRF items assigned</returns>
        [HttpGet("hr-mrf-assign-count")]
        public async Task<IActionResult> GetHRMrfAssignCount(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = _user.BranchId();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _user.HasPermissionAsync(userId, _options.MRFPermissions.MRFManage, ct) || await _user.HasPermissionAsync(userId, _options.MRFPermissions.MRFViewHR, ct))
            {
                var count = await _talentAcquisitionCountService.GetHRAssignMRFCountAsync(companyId, userId,branchId, ct);
           
                return Ok(count);
            }
            else
            {
                var ret = new HRAssignMRFCountDto();
                return Ok(ret);
            }

        }
        /// <summary>
        /// Gets the count of MRF (Manpower Requisition Form) assignments for HR for the current user.
        /// </summary>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>The count of MRF assignments for HR.</returns>

        [HttpGet("hr-mrf-assignments-count")]
        public async Task<IActionResult> GetHRMrfAssignmentsCount(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _user.HasPermissionAsync(userId, _options.MRFPermissions.MRFManage, ct) || await _user.HasPermissionAsync(userId, _options.MRFPermissions.MRFViewHR, ct))
            {
                var count = await _talentAcquisitionCountService.GetHRAssignmentsCountAsync(userId, ct);

                return Ok(count);
            }
            else
            {
                var ret = new HRAssignmentsCountDto();
                return Ok(ret);
            }

        }
        /// <summary>
        /// Gets the count of pending candidate items for the manager for the current user.
        /// </summary>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>The count of pending candidate items for the manager.</returns>


        [HttpGet("manager-candidate-pending-count")]
        public async Task<IActionResult> GetManagerCandidatePendingCount(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (await _user.HasPermissionAsync(userId, _options.CandidateScreenings.CandidateManage, ct) || await _user.HasPermissionAsync(userId, _options.CandidateScreenings.CandidateHRManage, ct))
            {
                var count = await _talentAcquisitionCountService.GetManagerCandidatePendingCountAsync(userId, ct);
                return Ok(count);
            }
            else
            {
                var ret = new ManagerCandidatePendingCountDto();
                return Ok(ret);
            }
        }
    }
}
