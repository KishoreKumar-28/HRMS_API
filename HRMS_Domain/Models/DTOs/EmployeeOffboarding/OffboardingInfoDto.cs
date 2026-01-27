namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
	/// <summary>
	/// Data transfer object for offboarding summary/info displayed on the offboarding details page.
	/// </summary>
	public class OffboardingInfoDto
	{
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
		/// Gets or sets the total number of clearance items.
		/// </summary>
		public int TotalClearanceItems { get; set; }

		/// <summary>
		/// Gets or sets the number of completed clearance items.
		/// </summary>
		public int CompletedClearanceItems { get; set; }

		/// <summary>
		/// Gets or sets the clearance progress details.
		/// </summary>
		public List<ClearanceProgressItemDto> ClearanceProgress { get; set; } = [];
	}

	/// <summary>
	/// Represents a single clearance item's progress.
	/// </summary>
	public class ClearanceProgressItemDto
	{
		/// <summary>
		/// Gets or sets the clearance type identifier.
		/// </summary>
		public int ClearanceTypeId { get; set; }

		/// <summary>
		/// Gets or sets the clearance type name.
		/// </summary>
		public string? ClearanceTypeName { get; set; }

		/// <summary>
		/// Gets or sets the clearance status (Open/Completed).
		/// </summary>
		public string Status { get; set; } = null!;

		/// <summary>
		/// Gets or sets whether this clearance is completed.
		/// </summary>
		public bool IsCompleted { get; set; }
	}
}
