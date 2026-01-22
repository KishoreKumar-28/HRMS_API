using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
	public abstract class EmployeeOffboardingRepositoryBase
	{
		protected static readonly JsonSerializerOptions AuditSerializerOptions = new()
		{
			ReferenceHandler = ReferenceHandler.IgnoreCycles,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		};
	}
}
