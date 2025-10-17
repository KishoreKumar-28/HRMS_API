using HRMS_Domain.Models.Entity;

namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    /// <summary>
    /// Data Transfer Object representing leave entitlement details for an employee.
    /// </summary>
    public class LeaveEntitlementDto
    {
        /// <summary>
        /// Unique identifier for the leave entitlement record.
        /// </summary>
        public long LeaveEntitlementId { get; set; }

        /// <summary>
        /// Employee identifier.
        /// </summary>
        public int EmpId { get; set; }

        /// <summary>
        /// Identifier for the leave type.
        /// </summary>
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Name of the leave type.
        /// </summary>
        public string? LeaveTypeName { get; set; } = null;

        /// <summary>
        /// Identifier for the employee type.
        /// </summary>
        public int EmpTypeId { get; set; }

        /// <summary>
        /// Name of the employee type.
        /// </summary>
        public string? EmpTypeName { get; set; } = null;

        /// <summary>
        /// Total leave allocated to the employee.
        /// </summary>
        public decimal TotalAllocated { get; set; }

        /// <summary>
        /// Leave allocated per month, if applicable.
        /// </summary>
        public decimal? MonthAllocation { get; set; }

        /// <summary>
        /// Year for which the leave entitlement is applicable.
        /// </summary>
        public short Year { get; set; }

        /// <summary>
        /// Last month in which leave was credited.
        /// </summary>
        public short LastCreditedMonth { get; set; }

        /// <summary>
        /// Total leave used by the employee.
        /// </summary>
        public decimal TotalUsed { get; set; }

        /// <summary>
        /// Remaining leave balance.
        /// </summary>
        public decimal Balance { get; set; }

        /// <summary>
        /// Indicates whether the leave entitlement has expired.
        /// </summary>
        public bool IsExpired { get; set; }

        /// <summary>
        /// Date when the leave entitlement expires.
        /// </summary>
        public DateTime? ExpiresOn { get; set; }

        /// <summary>
        /// Indicates whether the carry forward leave has expired.
        /// </summary>
        public bool? IsCarryForwardExpired { get; set; }

        /// <summary>
        /// Amount of leave carried forward from previous period.
        /// </summary>
        public decimal? CarryForward { get; set; }

        /// <summary>
        /// Expiry date for the carry forward leave.
        /// </summary>
        public DateTime? CarryForwardExpiry { get; set; }

        /// <summary>
        /// Indicates whether the leave entitlement is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Identifier for the user who created the record.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Identifier for the user who last edited the record.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Date and time when the record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date and time when the record was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Audit identifier for tracking changes.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
