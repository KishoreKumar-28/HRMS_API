using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides application-level operations to manage the offboarding approval workflow.
    /// </summary>
    public interface IOffboardApprovalService
    {
        /// <summary>
        /// Creates the initial approval workflow (typically Manager + HR) for an offboarding record.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <param name="reportingManagerId">Reporting manager user id.</param>
        /// <param name="hrId">HR user id.</param>
        /// <param name="createdBy">User id performing the operation.</param>
        /// <param name="approvalType">Type of approval workflow (e.g., Offboard, Revoke). Defaults to Offboard.</param>
        /// <returns><c>true</c> if workflow created; otherwise <c>false</c>.</returns>
        Task<bool> CreateApprovalWorkflowAsync(long offboardId, int reportingManagerId, int? hrId, int createdBy, string approvalType = HRMS_Domain.Constants.OffboardConstants.ApprovalTypeOffboard);

        /// <summary>
        /// Gets approvals for an offboarding record.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier filter.</param>
        /// <param name="query">Additional query filters.</param>
        /// <returns>A collection of approvals.</returns>
        Task<IEnumerable<OffboardApprovalDto>> GetApprovalsAsync(long? offboardId, ApprovalsQuery query);

        /// <summary>
        /// Submits an approval decision for an offboarding record.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <param name="approvalRequestDto">Approval action payload.</param>
        /// <param name="updatedBy">User id performing the action.</param>
        /// <returns><c>true</c> if submitted successfully; otherwise <c>false</c>.</returns>
        Task<bool> SubmitApprovalAsync(long offboardId, ApprovalRequestDto approvalRequestDto, int updatedBy);

        /// <summary>
        /// Gets the list of approvals for a user, optionally filtered by approval type, status, and search term.
        /// </summary>
        /// <param name="userId">User identifier.</param>
        /// <param name="approvalType">Optional approval type filter.</param>
        /// <param name="status">Optional status filter (e.g., Pending, Approved, Rejected).</param>
        /// <param name="searchTerm">Optional search term to filter approvals by employee name, code, department, etc.</param>
        /// <returns>A collection of approval items.</returns>
        Task<IEnumerable<ApprovalListItemDto>> GetPendingApprovalsForUserAsync(int userId, string? approvalType = null, string? status = null, string? searchTerm = null);
    }
}
