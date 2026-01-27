namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
	/// <summary>
	/// Data transfer object for employee offboard state history information.
	/// </summary>
	public class EmployeeOffboardStateHistoryDto
	{
		/// <summary>
		/// Gets or sets the unique identifier for the history record.
		/// </summary>
		public long HistoryId { get; set; }

		/// <summary>
		/// Gets or sets the offboarding record identifier.
		/// </summary>
		public long OffboardId { get; set; }

		/// <summary>
		/// Gets or sets the previous status before the transition.
		/// </summary>
		public string FromStatus { get; set; } = null!;

		/// <summary>
		/// Gets or sets the new status after the transition.
		/// </summary>
		public string ToStatus { get; set; } = null!;

		/// <summary>
		/// Gets or sets remarks or notes about the state change.
		/// </summary>
		public string? Remarks { get; set; }

		/// <summary>
		/// Gets or sets the name of the user who made the change.
		/// </summary>
		public string ChangedBy { get; set; } = null!;

		/// <summary>
		/// Gets or sets the timestamp when the state change occurred.
		/// </summary>
		public DateTime ChangedAt { get; set; }

		/// <summary>
		/// Gets or sets the title/summary of the state change.
		/// </summary>
		public string? Title { get; set; }

		/// <summary>
		/// Gets or sets additional description about the state change.
		/// </summary>
		public string? Description { get; set; }
	}
}
