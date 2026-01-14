using HRMS_Domain.Utilities.Validation;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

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
        [Required(ErrorMessage = "Employee Id is required.")]
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the name of the employee.
        /// </summary>
        public string? EmployeeName { get; set; } = null;

        /// <summary>
        /// Gets or sets the employee code associated with the current entity.
        /// </summary>
        public string? EmpCode { get; set; } = null;

        /// <summary>
        /// Gets or sets the leave type ID.
        /// </summary>
        [Required(ErrorMessage = "Leave Type Id is required.")]
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the leave type.
        /// </summary>
        public string? LeaveTypeName { get; set; }

        /// <summary>
        /// Gets or sets the start date of the leave.
        /// </summary>
        [Required(ErrorMessage = "From Date is required.")]
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Gets or sets the day part for the start date (e.g., full day, half day).
        /// </summary>
        [Required(ErrorMessage = "From Leave Day Part is required.")]
        public int FromLeaveDayPart { get; set; }

        /// <summary>
        /// Gets or sets the name of the day part for the start date.
        /// </summary>
        public string? FromLeaveDayPartName { get; set; }

        /// <summary>
        /// Gets or sets the end date of the leave.
        /// </summary>
        [Required(ErrorMessage = "To Date is required.")]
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
        [Required(ErrorMessage = "Number of Days is required.")]
        [HalfOrWholeDecimal]
        [Range(0.5, 365, ErrorMessage = "Number of Days must be between {1} and {2}.")]
        public decimal NumberOfDays { get; set; }

        /// <summary>
        /// Gets or sets the reason for the leave.
        /// </summary>
        [Required(ErrorMessage = "Leave Reason is required.")]
        [StringLength(200, ErrorMessage = "Leave Reason cannot exceed {1} characters.")]
        public string LeaveReason { get; set; } = null!;

        /// <summary>
        /// Gets or sets additional details about the leave.
        /// </summary>
        [StringLength(500, ErrorMessage = "Remarks cannot exceed {1} characters.")]
        public string? Remarks { get; set; }

        /// <summary>
        /// Gets or sets the status of the leave.
        /// </summary>
        [Required(ErrorMessage = "Leave Status is required.")]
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
        /// Gets or sets the name of the user who performed the latest action (e.g., approver/proxy).
        /// </summary>
        public string? ActionByUserName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the leave is a medical leave.
        /// </summary>
        public bool IsMedicalLeave { get; set; }

        /// <summary>
        /// Gets or sets the document associated with the leave, if any.
        /// </summary>
        public string? LeaveDocument { get; set; }

        /// <summary>
        /// Gets or sets the emergency contact details for the employee.
        /// </summary>
        public string? EmergencyContact { get; set; }

        /// <summary>
        /// Gets or sets the contact number for the employee.
        /// </summary>
        [StringLength(15, ErrorMessage = "Employee Contact Number must be {1} characters or less.")]
        public string? EmployeeContactNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the item has been marked as read.
        /// </summary>
        public bool IsRead { get; set; } = false;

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