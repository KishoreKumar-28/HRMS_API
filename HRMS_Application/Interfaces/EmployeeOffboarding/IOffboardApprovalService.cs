using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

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
        /// <param name="reportingMangerId">Reporting manager user id.</param>
        /// <param name="hrId">HR user id.</param>
        /// <param name="createdBy">User id performing the operation.</param>
        /// <returns><c>true</c> if workflow created; otherwise <c>false</c>.</returns>
        Task<bool> CreateApprovalWorkflowAsync(long offboardId, int reportingMangerId, int hrId, int createdBy);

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
    }
}
