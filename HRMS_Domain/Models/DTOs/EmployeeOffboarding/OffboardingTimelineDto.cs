namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
	/// <summary>
	/// Response contract for offboarding process timeline.
	/// </summary>
	public class OffboardingTimelineResponse
	{
		/// <summary>
		/// Gets or sets the offboarding record identifier.
		/// </summary>
		public long OffboardId { get; set; }

		/// <summary>
		/// Gets or sets the current state of the offboarding process.
		/// </summary>
		public string CurrentState { get; set; } = null!;

		/// <summary>
		/// Gets or sets the list of timeline items representing each step in the process.
		/// </summary>
		public List<OffboardingTimelineItemDto> Items { get; set; } = [];
	}

	/// <summary>
	/// Represents a single item in the offboarding process timeline.
	/// </summary>
	public class OffboardingTimelineItemDto
	{
		/// <summary>
		/// Gets or sets the state/step identifier.
		/// </summary>
		public string State { get; set; } = null!;

		/// <summary>
		/// Gets or sets the display title for this step.
		/// </summary>
		public string Title { get; set; } = null!;

		/// <summary>
		/// Gets or sets the description of this step.
		/// </summary>
		public string Description { get; set; } = null!;

		/// <summary>
		/// Gets or sets when this step occurred (null if not yet reached).
		/// </summary>
		public DateTime? OccurredAt { get; set; }

		/// <summary>
		/// Gets or sets the UI status for rendering: Completed | Active | Pending.
		/// </summary>
		public string UiStatus { get; set; } = null!;
	}

	/// <summary>
	/// UI status constants for timeline items.
	/// </summary>
	public static class TimelineUiStatus
	{
		public const string Completed = "Completed";
		public const string Active = "Active";
		public const string Pending = "Pending";
	}
}
