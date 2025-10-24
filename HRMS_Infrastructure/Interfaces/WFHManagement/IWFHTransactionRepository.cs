using HRMS_Domain.Models.DTOs.WFHManagement;

namespace HRMS_Infrastructure.Interfaces.WFHManagement
{
    public interface IWFHTransactionRepository
    {
        /// <summary>
        /// Queries all WFH (Work From Home) transactions.
        /// </summary>
        /// <returns>An IQueryable of WFH transaction DTOs.</returns>
        Task<IQueryable<WfhTransactionDto>> QueryWfhTransactions();

        /// <summary>
        /// Gets a WFH transaction by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the WFH transaction.</param>
        /// <returns>The WFH transaction DTO.</returns>
        Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id);

        /// <summary>
        /// Creates a new WFH transaction.
        /// </summary>
        /// <param name="wfhTransactionDto">The WFH transaction DTO to create.</param>
        /// <returns>The created WFH transaction DTO.</returns>
        Task<WfhTransactionDto> CreateWfhTransactionAsync(WfhTransactionDto wfhTransactionDto);

        /// <summary>
        /// Updates an existing WFH transaction.
        /// </summary>
        /// <param name="wfhTransactionDto">The WFH transaction DTO to update.</param>
        /// <returns>The updated WFH transaction DTO.</returns>
        Task<WfhTransactionDto> UpdateWfhTransactionAsync(WfhTransactionDto wfhTransactionDto);

        /// <summary>
        /// Deletes a WFH transaction by its unique identifier.
        /// </summary>
        /// <param name="wfhTransactionId">The unique identifier of the WFH transaction to delete.</param>
        /// <param name="deletedBy">The identifier of the user performing the deletion.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteWfhTransactionAsync(long wfhTransactionId, int deletedBy);
    }
}
