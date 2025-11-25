using HRMS_Domain.Utilities.Validation;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.WFHManagement
{
    /// <summary>
    /// Data transfer object representing a work-from-home (WFH) policy in the system.
    /// </summary>
    public class WfhPolicyDto
    {
        /// <summary>
        /// Unique identifier for the WFH policy.
        /// </summary>
        public long WfhPolicyId { get; set; }

        /// <summary>
        /// Name of the WFH policy.
        /// </summary>
        [Display(Name = "WFH Policy Name")]
        [Required(ErrorMessage = "{0} field is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot exceed {1} characters.")]
        public string WfhPolicyName { get; set; } = null!;

        /// <summary>
        /// Grade identifier this WFH policy applies to.
        /// </summary>
        [Display(Name = "Grade")]
        [Required(ErrorMessage = "{0} field is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "{0} must be a positive number.")]
        public long GradeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the grade.
        /// </summary>
        public string? GradeName { get; set; } = null;

        /// <summary>
        /// Gets or sets the code for the grade.
        /// </summary>
        public string? GradeCode { get; set; } = null;

        /// <summary>
        /// Company identifier this WFH policy belongs to.
        /// </summary>
        [Display(Name = "Company")]
        [Required(ErrorMessage = "{0} field is required.")]
        public Guid CompanyId { get; set; }

        /// <summary>
        /// Maximum number of WFH days allowed per month.
        /// </summary>
        [Display(Name = "Max WFH Per Month")]
        [Required(ErrorMessage = "{0} field is required.")]
        [HalfOrWholeDecimal]
        [Range(0, 31, ErrorMessage = "{0} must be between {1} and {2}.")]
        public short MaxWfhPerMonth { get; set; }

        /// <summary>
        /// Maximum number of WFH days allowed per year.
        /// </summary>
        [Display(Name = "Max WFH Per Year")]
        [Required(ErrorMessage = "{0} field is required.")]
        [HalfOrWholeDecimal]
        [Range(0, 366, ErrorMessage = "{0} must be between {1} and {2}.")]
        public short MaxWfhPerYear { get; set; }

        /// <summary>
        /// Indicates if manager approval is required for WFH requests.
        /// </summary>
        [Display(Name = "Requires Manager Approval")]
        [Required(ErrorMessage = "{0} field is required.")]
        public bool RequiresManagerApproval { get; set; }

        /// <summary>
        /// Date from which the WFH policy is effective.
        /// </summary>
        [Display(Name = "Effective From")]
        [Required(ErrorMessage = "{0} field is required.")]
        [Range(typeof(DateOnly), "2020-01-01", "2100-12-31", ErrorMessage = "{0} must be a valid date.")]
        public DateOnly EffectiveFrom { get; set; }

        /// <summary>
        /// Date until which the WFH policy is effective (optional).
        /// </summary>
        [Display(Name = "Effective To")]
        [Range(typeof(DateOnly), "2020-01-01", "2100-12-31", ErrorMessage = "{0} must be a valid date.")]
        public DateOnly? EffectiveTo { get; set; }

        /// <summary>
        /// Indicates if this WFH policy is currently active.
        /// </summary>
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        /// <summary>
        /// User ID of the person who created this WFH policy.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// User ID of the person who last edited this WFH policy, if any.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Date and time when this WFH policy was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date and time when this WFH policy was last updated, if any.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Reference to audit record ID for tracking changes.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
