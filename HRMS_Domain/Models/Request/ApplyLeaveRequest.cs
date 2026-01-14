using HRMS_Domain.Utilities.Validation;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Request model for applying for leave.
    /// </summary>
    public class ApplyLeaveRequest
    {
        /// <summary>
        /// Identifier for the type of leave being applied for.
        /// </summary>
        [Required(ErrorMessage = "Leave Type ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Leave Type ID must be a positive value.")]
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Start date of the leave.
        /// </summary>
        [Required(ErrorMessage = "From Date is required.")]
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Day part for the start date (e.g., full day, first half, second half).
        /// </summary>
        [Required(ErrorMessage = "From Leave Day Part is required.")]
        [Range(1, 3, ErrorMessage = "From Leave Day Part must be a valid value.")]
        public int FromLeaveDayPart { get; set; }

        /// <summary>
        /// End date of the leave.
        /// </summary>
        [Required(ErrorMessage = "To Date is required.")]
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// Day part for the end date (optional).
        /// </summary>
        [Range(1, 3, ErrorMessage = "To Leave Day Part must be a valid value.")]
        public int? ToLeaveDayPart { get; set; }

        /// <summary>
        /// Total number of leave days requested.
        /// </summary>
        [Required(ErrorMessage = "Number of Days is required.")]
        [HalfOrWholeDecimal]
        [Range(0.5, 365, ErrorMessage = "Number of Days must be between {1} and {2}.")]
        public decimal NumberOfDays { get; set; }

        /// <summary>
        /// Reason for the leave application.
        /// </summary>
        [Required(ErrorMessage = "Leave Reason is required.")]
        [MinLength(3, ErrorMessage = "Leave Reason must be at least {1} characters long.")]
        [MaxLength(200, ErrorMessage = "Leave Reason cannot exceed {1} characters.")]
        public string LeaveReason { get; set; } = null!;

        /// <summary>
        /// Indicates whether the leave is for medical reasons.
        /// </summary>
        [Required(ErrorMessage = "Is Medical Leave flag is required.")]
        public bool IsMedicalLeave { get; set; }

        /// <summary>
        /// Base64-encoded document supporting the leave application.
        /// <para>
        /// <b>Optional:</b> This field is only required if <see cref="IsMedicalLeave"/> is <c>true</c>.
        /// </para>
        /// <para>
        /// <b>Validation:</b>
        /// <list type="bullet">
        /// <item>Accepted file types: PDF, JPG, JPEG, PNG.</item>
        /// <item>Maximum file size: 2 MB.</item>
        /// <item>Required for medical leave applications.</item>
        /// </list>
        /// </para>
        /// </summary>
        [RequiredIf(nameof(IsMedicalLeave), true, ErrorMessage = "Medical leave requires a supporting document.")]
        public string? LeaveDocument { get; set; }

        /// <summary>
        /// Gets or sets the emergency contact details.
        /// </summary>
        [MaxLength(50, ErrorMessage = "Emergency Contact cannot exceed {1} characters.")]
        public string? EmergencyContact { get; set; } = null!;

        /// <summary>
        /// Gets or sets the employee contact number.
        /// </summary>
        [StringLength(15, ErrorMessage = "Employee Contact Number must be {1} characters or less.")]
        public string? EmployeeContactNumber { get; set; } = null!;


        /// <summary>
        /// Gets or sets the employee ID for the leave application. 
        /// <remarks>
        /// (Optional) by default, it can be fetched from the logged-in user context. Only set this when applying leave on behalf of another employee.
        /// </remarks>
        /// </summary>
        public int? EmpId { get; set; } = null!;
    }
}
