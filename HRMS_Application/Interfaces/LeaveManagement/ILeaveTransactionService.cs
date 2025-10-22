using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Http;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Service for managing leave transactions in the HRMS system.
    /// </summary>
    public interface ILeaveTransactionService
    {
        /// <summary>
        /// Retrieves paged leave transactions based on the provided query.
        /// </summary>
        Task<PagedResult<LeaveTransactionDto>> GetLeaveTransactionsAsync(LeaveHistoryQuery leaveHistoryQuery);

        /// <summary>
        /// Retrieves a leave transaction by its unique identifier.
        /// </summary>
        Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id);

        /// <summary>
        /// Creates a new leave transaction.
        /// </summary>
        Task<LeaveTransactionDto> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);

        /// <summary>
        /// Updates an existing leave transaction.
        /// </summary>
        Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);

        /// <summary>
        /// Deletes a leave transaction by its unique identifier.
        /// </summary>
        Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy);

        /// <summary>
        /// Retrieves all leave transactions for a specific employee.
        /// </summary>
        Task<IEnumerable<LeaveTransactionDto>> GetLeaveTransactionsByEmployeeIdAsync(long empId);

        /// <summary>
        /// Uploads a leave document for a specific employee.
        /// </summary>
        Task<string> UploadLeaveDocumentAsync(IFormFile leaveDocument, long empId);
    }
}
