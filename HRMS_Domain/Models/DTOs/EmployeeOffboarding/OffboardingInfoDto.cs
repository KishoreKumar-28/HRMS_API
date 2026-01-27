namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
	/// <summary>
	/// Data transfer object for offboarding summary/info displayed on the offboarding details page.
	/// </summary>
	public class OffboardingInfoDto
	{
		/// <summary>
		/// Total number of progress steps in the offboarding workflow.
		/// </summary>
		public const int TotalProgressSteps = 4;

		/// <summary>
		/// Gets or sets the offboarding record identifier.
		/// </summary>
		public long OffboardId { get; set; }

		/// <summary>
		/// Gets or sets the employee identifier.
		/// </summary>
		public int EmpId { get; set; }

		/// <summary>
		/// Gets or sets the employee code (e.g., EMP002).
		/// </summary>
		public string? EmployeeCode { get; set; }

		/// <summary>
		/// Gets or sets the employee name.
		/// </summary>
		public string? EmployeeName { get; set; }

		/// <summary>
		/// Gets or sets the department name.
		/// </summary>
		public string? DepartmentName { get; set; }

		/// <summary>
		/// Gets or sets the designation name.
		/// </summary>
		public string? DesignationName { get; set; }

		/// <summary>
		/// Gets or sets the employee tenure as a formatted string (e.g., "4 year 9 month").
		/// </summary>
		public string? Tenure { get; set; }

		/// <summary>
		/// Gets or sets the employee's joining date.
		/// </summary>
		public DateOnly? JoiningDate { get; set; }

		/// <summary>
		/// Gets or sets the reporting manager's identifier.
		/// </summary>
		public int? ReportingManagerId { get; set; }

		/// <summary>
		/// Gets or sets the reporting manager's name.
		/// </summary>
		public string? ReportingManagerName { get; set; }

		/// <summary>
		/// Gets or sets the reporting manager's designation.
		/// </summary>
		public string? ReportingManagerDesignation { get; set; }

		/// <summary>
		/// Gets or sets the employment end date (last working day).
		/// </summary>
		public DateOnly EmploymentEndDate { get; set; }

		/// <summary>
		/// Gets or sets the number of days until relieving (positive = future, negative = past).
		/// </summary>
		public int RelievingInDays { get; set; }

		/// <summary>
		/// Gets or sets the current offboarding status.
		/// </summary>
		public string? OffboardingStatus { get; set; }

		/// <summary>
		/// Gets the total number of progress steps (always 4).
		/// </summary>
		public int TotalSteps => TotalProgressSteps;

		/// <summary>
		/// Gets or sets the current completed step based on offboarding status.
		/// 1 = Initiated, 2 = Approved, 3 = ExitInterviewDone, 4 = Completed.
		/// </summary>
		public int CompletedSteps { get; set; }
	}
}
