namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for offboarding tasks that need to be completed during the exit process.
    /// </summary>
    public class OffboardTaskDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the task.
        /// </summary>
        public long TaskId { get; set; }

        /// <summary>
        /// Gets or sets the offboarding identifier that this task is associated with.
        /// </summary>
        public long OffboardId { get; set; }

        /// <summary>
        /// Gets or sets the type of task (e.g., Asset Return, Access Revocation, Exit Interview).
        /// </summary>
        public string TaskType { get; set; } = null!;

        /// <summary>
        /// Gets or sets a detailed description of the task.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who assigned this task.
        /// </summary>
        public int AssignedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user to whom this task is assigned.
        /// </summary>
        public int AssignedTo { get; set; }

        /// <summary>
        /// Gets or sets the due date by which this task should be completed.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this task has been completed.
        /// </summary>
        public bool? IsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the task was marked as completed.
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Gets or sets optional remarks or notes about the task completion.
        /// </summary>
        public string? Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this task record is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created this record.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last edited this record.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this record was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit log identifier associated with this record.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
