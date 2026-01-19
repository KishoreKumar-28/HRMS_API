using HRMS_Domain.Utilities.Validation;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Represents a request to apply for Work From Home (WFH).
    /// </summary>
    public class ApplyWfhRequest
    {
        /// <summary>
        /// Gets or sets the start date of the WFH period.
        /// </summary>
        [Required(ErrorMessage = "From Date is required.")]
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Gets or sets the end date of the WFH period.
        /// </summary>
        [Required(ErrorMessage = "To Date is required.")]
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// Gets or sets the total number of WFH days requested.
        /// </summary>
        [Required(ErrorMessage = "Number of Days is required.")]
        [HalfOrWholeDecimal]
        [Range(0.5, 365, ErrorMessage = "Number of Days must be between {1} and {2}.")]
        public decimal NumberOfDays { get; set; }

        /// <summary>
        /// Gets or sets the reason for the WFH application.
        /// </summary>
        [Required(ErrorMessage = "WFH Reason is required.")]
        [MinLength(3, ErrorMessage = "WFH Reason must be at least {1} characters long.")]
        [MaxLength(200, ErrorMessage = "WFH Reason cannot exceed {1} characters.")]
        public string WfhReason { get; set; } = null!;

        /// <summary>
        /// Gets or sets a value indicating whether the WFH is for medical reasons.
        /// </summary>
        [Required(ErrorMessage = "Is Medical Reason flag is required.")]
        public bool IsMedical { get; set; }

        /// <summary>
        /// Gets or sets the document supporting the WFH application.
        /// <para>
        /// <b>Optional:</b> Required only if <see cref="IsMedical"/> is <c>true</c>.
        /// </para>
        /// <para>
        /// <b>Validation:</b>
        /// <list type="bullet">
        /// <item>Accepted file types: PDF, JPG, JPEG, PNG.</item>
        /// <item>Maximum file size: 2 MB.</item>
        /// <item>Required for medical WFH applications.</item>
        /// </list>
        /// </para>
        /// </summary>
        [RequiredIf(nameof(IsMedical), true, ErrorMessage = "WFH supporting document is required for medical WFH.")]
        public string? WfhReasonDocument { get; set; }

        /// <summary>
        /// Gets or sets the emergency contact details for WFH. Optional.
        /// </summary>
        [MaxLength(50, ErrorMessage = "Emergency Contact cannot exceed {1} characters.")]
        public string? EmergencyContact { get; set; } = null!;

        /// <summary>
        /// Optional target employee id. If not provided, the request is applied for the logged-in user.
        /// If provided and different from the logged-in user, proxy permission is required.
        /// </summary>
        public int? EmpId { get; set; }

    }
}
