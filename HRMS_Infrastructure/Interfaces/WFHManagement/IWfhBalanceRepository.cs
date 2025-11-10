using HRMS_Domain.Models.DTOs.WFHManagement;

namespace HRMS_Infrastructure.Interfaces.WFHManagement
{
    /// <summary>
    /// Repository interface for managing WFH balances in the HRMS system.
    /// </summary>
    public interface IWfhBalanceRepository
    {
        /// <summary>
        /// Retrieves all WFH balances.
        /// </summary>
        /// <returns>A collection of WFH balance DTOs.</returns>
        Task<IEnumerable<WfhBalanceDto>> GetAllWfhBalancesAsync();

        /// <summary>
        /// Retrieves a WFH balance by its ID.
        /// </summary>
        /// <param name="wfhBalanceId">The ID of the WFH balance.</param>
        /// <returns>The WFH balance DTO if found.</returns>
        Task<WfhBalanceDto> GetWfhBalanceAsync(long? wfhBalanceId = null);

        /// <summary>
        /// Creates a new WFH balance.
        /// </summary>
        /// <param name="wfhBalanceDto">The WFH balance DTO to create.</param>
        /// <returns>The created WFH balance DTO.</returns>
        Task<WfhBalanceDto> CreateWfhBalanceAsync(WfhBalanceDto wfhBalanceDto);

        /// <summary>
        /// Updates an existing WFH balance.
        /// </summary>
        /// <param name="wfhBalanceDto">The WFH balance DTO to update.</param>
        /// <returns>The updated WFH balance DTO.</returns>
        Task<WfhBalanceDto> UpdateWfhBalanceAsync(WfhBalanceDto wfhBalanceDto);

        /// <summary>
        /// Deletes a WFH balance by its ID.
        /// </summary>
        /// <param name="wfhBalanceId">The ID of the WFH balance to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteWfhBalanceAsync(long wfhBalanceId, int deletedBy);
    }
}
