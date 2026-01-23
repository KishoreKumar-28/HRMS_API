namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
	/// <summary>
	/// Provides document generation capabilities for the employee offboarding module.
	/// </summary>
	public interface IOffboardingDocService
	{
		/// <summary>
		/// Generates a relieving letter for the given offboarding record.
		/// </summary>
		/// <param name="offboardId">The offboarding record identifier.</param>
		/// <param name="generatedBy">The user identifier who is generating the document.</param>
		/// <returns>The URL of the generated relieving letter document.</returns>
		Task<string> GenerateRelievingLetterAsync(long offboardId, int generatedBy);
	}
}
