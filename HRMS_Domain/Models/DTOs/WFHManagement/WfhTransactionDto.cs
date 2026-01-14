using HRMS_Domain.Utilities.Validation;
using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.WFHManagement
{
    /// <summary>
    /// Data Transfer Object representing a Work From Home (WFH) transaction.
    /// </summary>
    public class WfhTransactionDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the WFH transaction.
        /// </summary>
        public long WfhTransactionId { get; set; }

        /// <summary>
        /// Gets or sets the employee's unique identifier.
        /// </summary>
        [Required(ErrorMessage = "Employee Id is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Employee Id must be a positive integer.")]
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the name of the employee.
        /// </summary>
        public string? EmployeeName { get; set; } = null;

        /// <summary>
        /// Gets or sets the unique code assigned to the employee.
        /// </summary>
        public string? EmployeeCode { get; set; } = null;

        /// <summary>
        /// Gets or sets the start date of the WFH period.
        /// </summary>
        [Required(ErrorMessage = "From Date is required.")]
        [DataType(DataType.Date, ErrorMessage = "From Date must be a valid date.")]
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Gets or sets the end date of the WFH period.
        /// </summary>
        [Required(ErrorMessage = "To Date is required.")]
        [DataType(DataType.Date, ErrorMessage = "To Date must be a valid date.")]
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// Gets or sets the number of days for the WFH period.
        /// </summary>
        [HalfOrWholeDecimal]
        [Range(1.0, 365, ErrorMessage = "Number of Days must be between 1 and 365.")]
        public decimal NumberOfDays { get; set; }

        /// <summary>
        /// Gets or sets the reason for WFH.
        /// </summary>
        [Required(ErrorMessage = "WFH Reason is required.")]
        [StringLength(500, ErrorMessage = "WFH Reason cannot exceed 500 characters.")]
        public string WfhReason { get; set; } = null!;

        /// <summary>
        /// Gets or sets additional remarks for the WFH transaction.
        /// </summary>
        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        public string? Remarks { get; set; }

        /// <summary>
        /// Gets or sets the status code of the WFH transaction.
        /// </summary>
        [Required(ErrorMessage = "Status is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Status must be a positive integer.")]
        public int Status { get; set; }

        /// <summary>
        /// Gets or sets the name of the status.
        /// </summary>
        public string? StatusName { get; set; } = null;

        /// <summary>
        /// Gets or sets the identifier of the user who changed the status.
        /// </summary>
        public int? StatusChangedBy { get; set; }

        /// <summary>
        /// Gets or sets the username of the user who performed the latest action (apply/approve/reject/withdraw/revoke).
        /// </summary>
        public string? ActionByUserName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the WFH is for medical reasons.
        /// </summary>
        [Required(ErrorMessage = "IsMedical is required.")]
        public bool IsMedical { get; set; }

        /// <summary>
        /// Gets or sets the document related to the WFH reason.
        /// </summary>
        [RequiredIf("IsMedical", true, ErrorMessage = "WFH Reason Document is required when IsMedical is true.")]
        public string? WfhReasonDocument { get; set; } = null;

        /// <summary>
        /// Gets or sets the emergency contact information.
        /// </summary>
        [StringLength(50, ErrorMessage = "Emergency Contact cannot exceed 50 characters.")]
        public string? EmergencyContact { get; set; } = null;

        /// <summary>
        /// Gets or sets a value indicating whether the item has been marked as read.
        /// </summary>
        public bool IsRead { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the transaction is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created the transaction.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last edited the transaction.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp of the transaction.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the last update timestamp of the transaction.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit identifier for the transaction.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
