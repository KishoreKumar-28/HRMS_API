namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    /// <summary>
    /// Data transfer object representing a leave policy in the system
    /// </summary>
    public class LeavePolicyDto
    {
        /// <summary>
        /// Unique identifier for the leave policy
        /// </summary>
        public long LeavePolicyId { get; set; }

        /// <summary>
        /// Employee type identifier this leave policy applies to
        /// </summary>
        public int EmpTypeId { get; set; }

        /// <summary>
        /// Type of leave this policy governs (e.g. sick leave, casual leave)
        /// </summary>
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Maximum number of leave days allowed per year
        /// </summary>
        public decimal YearlyLeaveLimit { get; set; }

        /// <summary>
        /// Company identifier this leave policy belongs to
        /// </summary>
        public Guid CompanyId { get; set; }

        /// <summary>
        /// Optional branch identifier if the policy is branch-specific
        /// </summary>
        public short? BranchId { get; set; }

        /// <summary>
        /// Gender specification if the policy is gender-specific
        /// </summary>
        public string? Gender { get; set; }

        /// <summary>
        /// Marital status specification if the policy applies to specific marital status
        /// </summary>
        public string? MaritalStatus { get; set; }

        /// <summary>
        /// Indicates if leave credits are allocated on a monthly basis
        /// </summary>
        public bool IsMonthlyCredit { get; set; }

        /// <summary>
        /// Monthly leave credit amount if IsMonthlyCredit is true
        /// </summary>
        public decimal? MonthlyCredit { get; set; }

        /// <summary>
        /// Type of carry forward allowed (e.g. percentage, fixed days)
        /// </summary>
        public string CarryForwardType { get; set; } = null!;

        /// <summary>
        /// Period after which carried forward leaves expire (in months)
        /// </summary>
        public short? CarryForwardExpiry { get; set; }

        /// <summary>
        /// Type of expiry calculation (e.g. from allocation date, calendar year)
        /// </summary>
        public string ExpiryType { get; set; } = null!;

        /// <summary>
        /// Period after which leaves expire (in months)
        /// </summary>
        public short? ExpiryPeriod { get; set; }

        /// <summary>
        /// Indicates if this leave policy is currently active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// User ID of the person who created this leave policy
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// User ID of the person who last edited this leave policy, if any
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Date and time when this leave policy was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date and time when this leave policy was last updated, if any
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Reference to audit record ID for tracking changes
        /// </summary>
        public long? AuditId { get; set; }

    }
}
