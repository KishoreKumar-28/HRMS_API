namespace HRMS_Domain.Models.DTOs.WFHManagement
{
    /// <summary>
    /// Data Transfer Object representing the WFH (Work From Home) balance details for an employee.
    /// </summary>
    public class WfhBalanceDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the WFH balance record.
        /// </summary>
        public long WfhBalanceId { get; set; }

        /// <summary>
        /// Gets or sets the employee's unique identifier.
        /// </summary>
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the year for which the WFH balance is recorded.
        /// </summary>
        public short Year { get; set; }

        /// <summary>
        /// Gets or sets the month for which the WFH balance is recorded.
        /// </summary>
        public short Month { get; set; }

        /// <summary>
        /// Gets or sets the number of WFH days used in the specified month.
        /// </summary>
        public decimal WfhUsedInMonth { get; set; }

        /// <summary>
        /// Gets or sets the number of WFH days used in the specified year.
        /// </summary>
        public decimal WfhUsedInYear { get; set; }

        /// <summary>
        /// Gets or sets the remaining WFH balance for the employee.
        /// </summary>
        public decimal Balance { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the WFH balance was last updated.
        /// </summary>
        public DateTime LastUpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit identifier associated with this record, if any.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
