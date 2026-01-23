using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
	public interface IOffboardingStatusRepository
	{
		Task<bool> SetOffboardingStatusAsync(long offboardId, string status, int editedBy, CancellationToken ct = default);
	}
}
