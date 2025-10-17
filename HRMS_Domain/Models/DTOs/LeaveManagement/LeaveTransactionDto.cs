namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    /// <summary>
    /// Data Transfer Object representing a leave transaction.
    /// </summary>
    public class LeaveTransactionDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the leave transaction.
        /// </summary>
        public long LeaveTransactionId { get; set; }

        /// <summary>
        /// Gets or sets the employee ID associated with the leave.
        /// </summary>
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the name of the employee.
        /// </summary>
        public string? EmployeeName { get; set; } = null;

        /// <summary>
        /// Gets or sets the leave type ID.
        /// </summary>
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the leave type.
        /// </summary>
        public string? LeaveTypeName { get; set; }

        /// <summary>
        /// Gets or sets the start date of the leave.
        /// </summary>
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Gets or sets the day part for the start date (e.g., full day, half day).
        /// </summary>
        public int FromLeaveDayPart { get; set; }

        /// <summary>
        /// Gets or sets the name of the day part for the start date.
        /// </summary>
        public string? FromLeaveDayPartName { get; set; }

        /// <summary>
        /// Gets or sets the end date of the leave.
        /// </summary>
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// Gets or sets the day part for the end date (e.g., full day, half day).
        /// </summary>
        public int? ToLeaveDayPart { get; set; }

        /// <summary>
        /// Gets or sets the name of the day part for the end date.
        /// </summary>
        public string? ToLeaveDayPartName { get; set; }

        /// <summary>
        /// Gets or sets the total number of leave days.
        /// </summary>
        public decimal NumberOfDays { get; set; }

        /// <summary>
        /// Gets or sets the reason for the leave.
        /// </summary>
        public string LeaveReason { get; set; } = null!;

        /// <summary>
        /// Gets or sets additional details about the leave.
        /// </summary>
        public string? LeaveDetail { get; set; }

        /// <summary>
        /// Gets or sets the status of the leave.
        /// </summary>
        public int LeaveStatus { get; set; }

        /// <summary>
        /// Gets or sets the name of the leave status.
        /// </summary>
        public string? LeaveStatusName { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user who changed the status.
        /// </summary>
        public int? StatusChangedBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the leave transaction is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user who created the leave transaction.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user who last edited the leave transaction.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the leave transaction was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the leave transaction was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit ID associated with the leave transaction.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
