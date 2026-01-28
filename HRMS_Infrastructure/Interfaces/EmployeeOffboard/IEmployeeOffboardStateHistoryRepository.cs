using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
	/// <summary>
	/// Provides persistence operations for employee offboard state history records.
	/// </summary>
	public interface IEmployeeOffboardStateHistoryRepository
	{
		/// <summary>
		/// Gets a state history record by its identifier.
		/// </summary>
		/// <param name="historyId">History record identifier.</param>
		/// <returns>The state history record if found; otherwise an empty DTO.</returns>
		Task<EmployeeOffboardStateHistoryDto> GetByIdAsync(long historyId);

		/// <summary>
		/// Gets all state history records for an offboarding record.
		/// </summary>
		/// <param name="offboardId">Offboarding identifier.</param>
		/// <returns>A collection of state history records ordered by ChangedAt descending.</returns>
		Task<IEnumerable<EmployeeOffboardStateHistoryDto>> GetByOffboardIdAsync(long offboardId);

		/// <summary>
		/// Gets all state history records with optional filtering.
		/// </summary>
		/// <param name="offboardId">Optional offboarding identifier filter.</param>
		/// <returns>A collection of state history records.</returns>
		Task<IEnumerable<EmployeeOffboardStateHistoryDto>> GetAllAsync(long? offboardId = null);

		/// <summary>
		/// Creates a new state history record.
		/// </summary>
		/// <param name="dto">State history payload.</param>
		/// <returns>The created state history record.</returns>
		Task<EmployeeOffboardStateHistoryDto> CreateAsync(EmployeeOffboardStateHistoryDto dto);

		/// <summary>
		/// Updates an existing state history record.
		/// </summary>
		/// <param name="dto">State history payload.</param>
		/// <returns>The updated state history record.</returns>
		Task<EmployeeOffboardStateHistoryDto> UpdateAsync(EmployeeOffboardStateHistoryDto dto);

		/// <summary>
		/// Deletes a state history record.
		/// </summary>
		/// <param name="historyId">History record identifier.</param>
		/// <returns><c>true</c> if deleted; otherwise <c>false</c>.</returns>
		Task<bool> DeleteAsync(long historyId);
	}
}
