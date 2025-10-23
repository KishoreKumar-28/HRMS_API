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
        /// Employee ID of the applicant.
        /// </summary>
        [Required(ErrorMessage = "Employee ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be a positive value.")]
        public int EmpId { get; set; }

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
        /// Additional details for the leave application (optional).
        /// </summary>
        [MaxLength(500, ErrorMessage = "Remarks cannot exceed {1} characters.")]
        public string? Remarks { get; set; }

        /// <summary>
        /// Indicates whether the leave is for medical reasons.
        /// </summary>
        [Required(ErrorMessage = "Is Medical Leave flag is required.")]
        public bool IsMedicalLeave { get; set; }

        /// <summary>
        /// Document supporting the leave application.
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
        [FileExtensions(Extensions = "pdf,jpg,jpeg,png", ErrorMessage = "Only PDF, JPG, JPEG, or PNG files are allowed.")]
        [MaxFileSize(2 * 1024 * 1024, ErrorMessage = "File size must not exceed 2 MB.")]
        [RequiredIf(nameof(IsMedicalLeave), true, ErrorMessage = "Medical leave requires a supporting document.")]
        public IFormFile? LeaveDocument { get; set; }

        /// <summary>
        /// Gets or sets the emergency contact details.
        /// </summary>
        public string? EmergencyContact { get;set; } = null!;
    }
}
