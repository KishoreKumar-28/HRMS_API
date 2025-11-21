using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    /// <summary>
    /// Data Transfer Object representing leave entitlement details for an employee.
    /// </summary>
    public class LeaveEntitlementDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the leave entitlement record.
        /// </summary>
        [Required(ErrorMessage = "Leave Entitlement Id is required.")]
        public long LeaveEntitlementId { get; set; }

        /// <summary>
        /// Gets or sets the employee identifier.
        /// </summary>
        [Required(ErrorMessage = "Employee Id is required.")]
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the identifier for the leave type.
        /// </summary>
        [Required(ErrorMessage = "Leave Type Id is required.")]
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the leave type.
        /// </summary>
        [StringLength(50, ErrorMessage = "Leave Type Name cannot exceed {1} characters.")]
        public string? LeaveTypeName { get; set; } = null;

        /// <summary>
        /// Gets or sets the identifier for the employee type.
        /// </summary>
        [Required(ErrorMessage = "Employee Type Id is required.")]
        public int EmpTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the employee type.
        /// </summary>
        [StringLength(50, ErrorMessage = "Employee Type Name cannot exceed {1} characters.")]
        public string? EmpTypeName { get; set; } = null;

        /// <summary>
        /// Gets or sets the total leave allocated to the employee.
        /// </summary>
        [Required(ErrorMessage = "Total Allocated leave is required.")]
        [HalfOrWholeDecimal]
        [Range(0, 365, ErrorMessage = "Total Allocated leave must be between {1} and {2}.")]
        public decimal TotalAllocated { get; set; }

        /// <summary>
        /// Gets or sets the leave allocated per month, if applicable.
        /// </summary>
        [HalfOrWholeDecimal]
        [Range(0, 31, ErrorMessage = "Month Allocation must be between {1} and {2}.")]
        public decimal? MonthAllocation { get; set; }

        /// <summary>
        /// Gets or sets the year for which the leave entitlement is applicable.
        /// </summary>
        [Required(ErrorMessage = "Year is required.")]
        [Range(2000, 2100, ErrorMessage = "Year must be between {1} and {2}.")]
        public short Year { get; set; }

        /// <summary>
        /// Gets or sets the last month in which leave was credited.
        /// </summary>
        [Range(1, 12, ErrorMessage = "Last Credited Month must be between {1} and {2}.")]
        public short LastCreditedMonth { get; set; }

        /// <summary>
        /// Gets or sets the total leave used by the employee.
        /// </summary>
        [HalfOrWholeDecimal]
        [Required(ErrorMessage = "Total Used leave is required.")]
        [Range(0, 365, ErrorMessage = "Total Used leave must be between {1} and {2}.")]
        public decimal TotalUsed { get; set; }

        /// <summary>
        /// Gets or sets the remaining leave balance.
        /// </summary>
        [Required(ErrorMessage = "Balance is required.")]
        [HalfOrWholeDecimal]
        public decimal Balance { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the leave entitlement has expired.
        /// </summary>
        public bool IsExpired { get; set; }

        /// <summary>
        /// Gets or sets the date when the leave entitlement expires.
        /// </summary>
        public DateTime? ExpiresOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the carry forward leave has expired.
        /// </summary>
        public bool? IsCarryForwardExpired { get; set; }

        /// <summary>
        /// Gets or sets the amount of leave carried forward from previous period.
        /// </summary>
        [HalfOrWholeDecimal]
        [Range(0, 365, ErrorMessage = "Carry Forward leave must be between {1} and {2}.")]
        public decimal? CarryForward { get; set; }

        /// <summary>
        /// Gets or sets the expiry date for the carry forward leave.
        /// </summary>
        public DateTime? CarryForwardExpiry { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the leave entitlement is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the identifier for the user who created the record.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier for the user who last edited the record.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the record was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit identifier for tracking changes.
        /// </summary>
        public long? AuditId { get; set; }
    }
}