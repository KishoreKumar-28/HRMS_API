using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
	/// <summary>
	/// Repository abstraction for updating an employee offboarding workflow status.
	/// </summary>
	public interface IOffboardingStatusRepository
	{
		/// <summary>
		/// Sets the offboarding workflow status for an active offboarding record.
		/// </summary>
		/// <param name="offboardId">The offboarding record identifier.</param>
		/// <param name="status">New workflow status value.</param>
		/// <param name="editedBy">The user identifier performing the update.</param>
		/// <param name="ct">Cancellation token.</param>
		/// <returns><c>true</c> if the record was found and updated; otherwise <c>false</c>.</returns>
		Task<bool> SetOffboardingStatusAsync(long offboardId, string status, int editedBy, CancellationToken ct = default);
	}
}
