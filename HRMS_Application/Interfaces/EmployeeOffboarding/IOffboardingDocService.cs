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

		/// <summary>
		/// Uploads a custom offboarding letter PDF (base64) and stores the resulting URL on the offboarding record.
		/// </summary>
		/// <param name="offboardId">The offboarding record identifier.</param>
		/// <param name="fileBase64">Base64-encoded PDF content.</param>
		/// <param name="fileName">Optional file name. If omitted, a default name is generated.</param>
		/// <param name="uploadedBy">The user identifier who is uploading the document.</param>
		/// <returns>The URL of the uploaded letter document.</returns>
		Task<string> UploadRelievingLetterAsync(long offboardId, string fileBase64, string? fileName, int uploadedBy);

        /// <summary>
        /// Regenerates a relieving letter for the given offboarding record, overriding any existing letter URL.
        /// </summary>
        /// <param name="offboardId">The offboarding record identifier.</param>
        /// <param name="regeneratedBy">The user identifier who is regenerating the document.</param>
        /// <returns>The URL of the regenerated relieving letter document.</returns>
        Task<string> RegenerateRelievingLetterAsync(long offboardId, int regeneratedBy);
    }
}
