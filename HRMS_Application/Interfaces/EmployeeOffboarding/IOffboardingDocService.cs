namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
	public interface IOffboardingDocService
	{
		Task<string> GenerateRelievingLetterAsync(long offboardId, int generatedBy);
	}
}
