using HRMS_Domain.Models.DTOs.Response;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.WFHManagement
{
    public interface IWfhManagerService
    {
        /// <summary>
        /// Applies for work-from-home for an employee.
        /// </summary>
        /// <param name="applyWfhRequest">The request containing work-from-home application details.</param>
        /// <param name="userId">The ID of the user who created the request.</param>
        /// <returns>The result of the work-from-home validation.</returns>
        Task<LeaveValidationResult> ApplyWfh(ApplyWfhRequest applyWfhRequest, int userId);

        /// <summary>
        /// Validates if an employee can apply for work-from-home.
        /// </summary>
        /// <param name="empId">The ID of the employee.</param>
        /// <param name="startDate">The start date of the work-from-home.</param>
        /// <param name="endDate">The end date of the work-from-home.</param>
        /// <param name="numberOfDays">The number of work-from-home days.</param>
        /// <returns>The result of the work-from-home validation.</returns>
        Task<LeaveValidationResult> CanApplyWfh(int empId, DateOnly startDate, DateOnly endDate, decimal numberOfDays);

        /// <summary>
        /// Approves a work-from-home application.
        /// </summary>
        /// <param name="wfhTransactionId">The ID of the work-from-home transaction.</param>
        /// <param name="approvedBy">The ID of the user who approved the work-from-home.</param>
        /// <param name="remarks">Optional remarks for the approval.</param>
        /// <returns>True if the work-from-home application was approved; otherwise, false.</returns>
        Task<bool> ApproveWfh(long wfhTransactionId, int approvedBy, string? remarks = null);

        /// <summary>
        /// Rejects a work-from-home application.
        /// </summary>
        /// <param name="wfhTransactionId">The ID of the work-from-home transaction.</param>
        /// <param name="rejectedBy">The ID of the user who rejected the work-from-home application.</param>
        /// <param name="remarks">Optional remarks for the rejection.</param>
        /// <returns>True if the work-from-home application was rejected; otherwise, false.</returns>
        Task<bool> RejectWfh(long wfhTransactionId, int rejectedBy, string? remarks = null);

        /// <summary>
        /// Revokes an approved work-from-home application.
        /// </summary>
        /// <param name="wfhTransactionId">The ID of the work-from-home transaction.</param>
        /// <param name="cancelledBy">The ID of the user who cancelled the work-from-home application.</param>
        /// <param name="remarks">Optional remarks for the revocation. These will be appended to existing remarks.</param>
        /// <returns>True if the work-from-home application was revoked; otherwise, false.</returns>
        Task<bool> RevokeWfh(long wfhTransactionId, int cancelledBy, string? remarks = null);

        /// <summary>
        /// Withdraws a pending work-from-home application.
        /// </summary>
        /// <param name="wfhTransactionId">The ID of the work-from-home transaction.</param>
        /// <param name="withdrawnBy">The ID of the user who withdrew the work-from-home application.</param>
        /// <returns>True if the work-from-home application was withdrawn; otherwise, false.</returns>
        Task<bool> WithdrawWfh(long wfhTransactionId, int withdrawnBy);

        /// <summary>
        /// Gets the work-from-home history for an employee.
        /// </summary>
        /// <param name="query">The query parameters for retrieving work-from-home history.</param>
        /// <returns>A paged result of work-from-home transactions.</returns>
        Task<PagedResult<WfhTransactionDto>> GetWfhHistory(WfhHistoryQuery query);

        /// <summary>
        /// Retrieves a work-from-home transaction by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the work-from-home transaction to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a  <see
        /// cref="WfhTransactionDto"/> object representing the work-from-home transaction,  or <see langword="null"/> if
        /// no transaction with the specified identifier exists.</returns>
        Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id);


        /// <summary>
        /// Performs bulk actions on work-from-home transactions based on the specified status.
        /// </summary>
        /// <param name="wfhTransactionIds">The IDs of the work-from-home transactions.</param>
        /// <param name="status">The status to apply to the work-from-home transactions (e.g., approved, rejected).</param>
        /// <param name="actionedBy">The ID of the user who actioned the work-from-home requests.</param>
        /// <returns>A <see cref="BulkWFHActionResponse"/> containing the result of the bulk action, including processed and failed IDs.</returns>
        Task<BulkWFHActionResponse> BulkWFHAction(List<long> wfhTransactionIds, int status, int actionedBy);
    }
}
