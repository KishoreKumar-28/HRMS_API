using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    /// <summary>
    /// Repository interface for managing leave transactions in the HRMS system.
    /// </summary>
    public interface ILeaveTransactionRepository
    {
        /// <summary>
        /// Queries all leave transactions.
        /// </summary>
        /// <returns>An IQueryable of leave transaction DTOs.</returns>
        Task<IQueryable<LeaveTransactionDto>> QueryLeaveTransactions();

        /// <summary>
        /// Gets a leave transaction by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the leave transaction.</param>
        /// <returns>The leave transaction DTO.</returns>
        Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id);

        /// <summary>
        /// Creates a new leave transaction.
        /// </summary>
        /// <param name="leaveTransactionDto">The leave transaction DTO to create.</param>
        /// <returns>The created leave transaction DTO.</returns>
        Task<LeaveTransactionDto> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);

        /// <summary>
        /// Updates an existing leave transaction.
        /// </summary>
        /// <param name="leaveTransactionDto">The leave transaction DTO to update.</param>
        /// <returns>The updated leave transaction DTO.</returns>
        Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);

        /// <summary>
        /// Deletes a leave transaction by its unique identifier.
        /// </summary>
        /// <param name="leaveTransactionId">The unique identifier of the leave transaction to delete.</param>
        /// <param name="deletedBy">The identifier of the user performing the deletion.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy);

        /// <summary>
        /// Gets all leave transactions for a specific employee.
        /// </summary>
        /// <param name="empId">The employee's unique identifier.</param>
        /// <returns>A collection of leave transaction DTOs.</returns>
        Task<IEnumerable<LeaveTransactionDto>> GetLeaveTransactionsByEmployeeIdAsync(long empId);
    }
}
