namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for employee notice period configuration based on employee type.
    /// </summary>
    public class EmployeeNoticePeriodDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the employee notice period record.
        /// </summary>
        public int EmpNoticeId { get; set; }

        /// <summary>
        /// Gets or sets the employee type identifier.
        /// </summary>
        public int EmpTypeId { get; set; }

        /// <summary>
        /// Gets or sets the number of notice period days required for this employee type.
        /// </summary>
        public int NoticeDays { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this notice period configuration is active.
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
