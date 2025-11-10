using HRMS_Domain.Models.DTOs.WFHManagement;

namespace HRMS_Application.Interfaces.WFHManagement
{
    /// <summary>
    /// Service interface for managing WFH balances.
    /// </summary>
    public interface IWfhBalanceService
    {
        /// <summary>
        /// Gets a WFH balance by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the WFH balance.</param>
        /// <returns>The WFH balance DTO.</returns>
        Task<WfhBalanceDto> GetWfhBalanceByIdAsync(long id);

        /// <summary>
        /// Gets WFH balances for an employee, optionally filtered by employee type, WFH type, and year.
        /// </summary>
        /// <param name="empId">The employee's unique identifier.</param>
        /// <param name="empTypeId">Optional employee type identifier.</param>
        /// <param name="wfhTypeId">Optional WFH type identifier.</param>
        /// <param name="year">Optional year.</param>
        /// <returns>A collection of WFH balance DTOs.</returns>
        Task<IEnumerable<WfhBalanceDto>> GetWfhBalanceAsync(int empId, int? empTypeId = null, int? wfhTypeId = null, short? year = null);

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
        /// Deletes a WFH balance by its unique identifier.
        /// </summary>
        /// <param name="wfhBalanceId">The unique identifier of the WFH balance to delete.</param>
        /// <param name="deletedBy">The identifier of the user performing the deletion.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteWfhBalanceAsync(long wfhBalanceId, int deletedBy);

        /// <summary>
        /// Gets the WFH balance for a given WFH balance DTO.
        /// </summary>
        /// <param name="wfhBalanceDto">The WFH balance DTO.</param>
        /// <returns>The WFH balance as a decimal value.</returns>
        Task<decimal> GetWfhBalance(WfhBalanceDto wfhBalanceDto);
    }
}
