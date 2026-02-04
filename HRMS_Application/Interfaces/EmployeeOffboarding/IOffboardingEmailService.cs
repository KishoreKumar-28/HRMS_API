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

		/// <summary>
		/// Sends approval request email to manager and HR for the specified offboarding.
		/// </summary>
		/// <param name="offboardId">Offboarding record identifier.</param>
		/// <param name="approvalType">Approval type (e.g., Offboard/Revoke).</param>
		/// <param name="initiatedBy">User id who initiated the approval request.</param>
		Task<bool> SendApprovalRequestAsync(long offboardId, string approvalType, int initiatedBy);

		/// <summary>
		/// Sends an exit interview invitation email to the employee for the specified offboarding.
		/// </summary>
		/// <param name="offboardId">Offboarding record identifier.</param>
		/// <param name="invitedBy">User id who initiated the invitation (typically HR/manager).</param>
		Task<bool> SendExitInterviewInvitationAsync(long offboardId, int invitedBy);

		/// <summary>
		/// Sends a reminder to the employee to complete the exit interview.
		/// </summary>
		/// <param name="offboardId">Offboarding record identifier.</param>
		/// <param name="reminderBy">User id who initiated the reminder (could be system user).</param>
		Task<bool> SendExitInterviewReminderAsync(long offboardId, int reminderBy);

		/// <summary>
		/// Sends notification when a revoke (withdraw) request is submitted by employee.
		/// </summary>
		/// <param name="offboardId">Offboarding record identifier.</param>
		/// <param name="submittedBy">User id who submitted the revoke request.</param>
		Task<bool> SendRevokeSubmittedAsync(long offboardId, int submittedBy);

		/// <summary>
		/// Sends a notification to the employee (and optionally HR) when the approval workflow completes with a decision.
		/// </summary>
		/// <param name="offboardId">Offboarding record identifier.</param>
		/// <param name="decision">The final decision value (e.g. Approved/Rejected).</param>
		/// <param name="decisionBy">User id who finalized the decision.</param>
		/// <param name="feedback">Optional feedback or comments provided by the approver.</param>
		Task<bool> SendApprovalDecisionAsync(long offboardId, string approvalType, string decision, int decisionBy, string? feedback = null);
	}
}
