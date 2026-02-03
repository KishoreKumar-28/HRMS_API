namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
	/// <summary>
	/// Sends employee offboarding communications (e.g., relieving letter).
	/// </summary>
	public interface IOffboardingEmailService
	{
		/// <summary>
		/// Sends the offboarding (relieving) letter to the employee.
		/// </summary>
		/// <param name="offboardId">Offboarding record identifier.</param>
		/// <param name="letterUrl">The document URL to include in the email.</param>
		/// <param name="emailTo">Optional override recipient email.</param>
		/// <param name="sentBy">User identifier initiating the send.</param>
		/// <returns><c>true</c> if email request was sent successfully; otherwise <c>false</c>.</returns>
		Task<bool> SendRelievingLetterAsync(long offboardId, string letterUrl, string? emailTo, int sentBy);

		/// <summary>
		/// Sends notification email(s) when an employee submits a resignation.
		/// </summary>
		/// <param name="offboardId">Offboarding record identifier.</param>
		/// <param name="submittedBy">User identifier who submitted the resignation.</param>
		/// <returns><c>true</c> if email request was sent successfully; otherwise <c>false</c>.</returns>
		Task<bool> SendResignationSubmittedAsync(long offboardId, int submittedBy);
	}
}
