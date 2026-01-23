namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
	/// <summary>
	/// Request payload for sending an offboarding letter (relieving letter) to an employee.
	/// </summary>
	public sealed class SendOffboardingLetterRequestDto
	{
		/// <summary>
		/// Offboarding record identifier.
		/// </summary>
		public long OffboardId { get; set; }

		/// <summary>
		/// Optional override recipient email. If not supplied, the employee personal email from the offboarding record is used.
		/// </summary>
		public string? EmailTo { get; set; }

		/// <summary>
		/// Optional Base64-encoded PDF file content. If supplied, it will be used instead of system-generated document.
		/// </summary>
		public string? FileBase64 { get; set; }

		/// <summary>
		/// Optional file name for <see cref="FileBase64"/>. Defaults to a generated name if omitted.
		/// </summary>
		public string? FileName { get; set; }
	}
}
