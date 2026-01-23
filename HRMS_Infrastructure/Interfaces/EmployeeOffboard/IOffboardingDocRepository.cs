namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
	/// <summary>
	/// Repository for offboarding document operations (relieving letter generation/upload metadata persistence).
	/// </summary>
	public interface IOffboardingDocRepository
	{
		/// <summary>
		/// Gets an active offboarding record including employee navigation for document generation.
		/// </summary>
		Task<HRMS_Domain.Models.Entity.EmployeeOffboard?> GetActiveWithEmployeeAsync(long offboardId, CancellationToken ct = default);

		/// <summary>
		/// Updates relieving letter metadata fields on the offboarding record.
		/// </summary>
		Task UpdateRelievingLetterAsync(long offboardId, string letterUrl, int userId, DateTime utcNow, CancellationToken ct = default);
	}
}
