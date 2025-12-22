using HRMS_Domain.Utilities.Validation;
using System.ComponentModel.DataAnnotations;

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
        [Display(Name = "Employee Type")]
        [Required(ErrorMessage = "{0} field is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "{1} must be a positive value.")]
        public int EmpTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the employee type.
        /// </summary>
        public string? EmpTypeName { get; set; } = null;

        /// <summary>
        /// Type of leave this policy governs (e.g. sick leave, casual leave)
        /// </summary>
        [Display(Name = "Leave Type")]
        [Required(ErrorMessage = "{0} field is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "{1} must be a positive value.")]
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the leave type.
        /// </summary>
        public string? LeaveTypeName { get; set; } = null;


        /// <summary>
        /// Gets or sets the short code of the leave type.
        /// </summary>
        public string? LeaveShortCode { get; set; } = null;

        /// <summary>
        /// Maximum number of leave days allowed per year
        /// </summary>
        [Display(Name = "Yearly Leave Limit")]
        [Required(ErrorMessage = "{0} field is required.")]
        [HalfOrWholeDecimal]
        [Range(0.0, 365, ErrorMessage = "{0} must be between {1} and {2} days.")]
        public decimal YearlyLeaveLimit { get; set; }

        /// <summary>
        /// Company identifier this leave policy belongs to
        /// </summary>
        [Display(Name = "Company")]
        [Required(ErrorMessage = "{0} field is required.")]
        public Guid CompanyId { get; set; }

        /// <summary>
        /// Optional branch identifier if the policy is branch-specific
        /// </summary>
        [Display(Name = "Branch Id")]
        [Range(1, short.MaxValue, ErrorMessage = "{0} range must be between {1} and {2}.")]
        public short? BranchId { get; set; }

        /// <summary>
        /// Gender specification if the policy is gender-specific
        /// </summary>
        [Display(Name = "Gender")]
        [StringLength(10, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [RegularExpression(@"^(Male|Female|Other|)$", ErrorMessage = "{0} must be 'Male', 'Female' or 'Other'.")]
        public string? Gender { get; set; }

        /// <summary>
        /// Marital status specification if the policy applies to any marital status
        /// </summary>
        [Display(Name = "Marital Statuses")]
        public List<int>? MaritalStatusIds { get; set; }

        /// <summary>
        /// Indicates if leave credits are allocated on a monthly basis
        /// </summary>
        [Display(Name = "Monthly Credit Allocation")]
        public bool IsMonthlyCredit { get; set; }

        /// <summary>
        /// Monthly leave credit amount if IsMonthlyCredit is true
        /// </summary>
        [Display(Name = "Monthly Credit Amount")]
        [HalfOrWholeDecimal]
        public decimal? MonthlyCredit { get; set; }

        /// <summary>
        /// Type of carry forward allowed (e.g. percentage, fixed days)
        /// </summary>
        [Display(Name = "Carry Forward Type")]
        [Required(ErrorMessage = "{0} field is required.")]
        [StringLength(50, ErrorMessage = "{0} cannot exceed {1} characters.")]
        public string CarryForwardType { get; set; } = null!;

        /// <summary>
        /// Period after which carried forward leaves expire (in months)
        /// </summary>
        [Display(Name = "Carry Forward Expiry Period")]
        public short? CarryForwardExpiry { get; set; }

        /// <summary>
        /// Type of expiry calculation (e.g. from allocation date, calendar year)
        /// </summary>
        [Display(Name = "Expiry Type")]
        [Required(ErrorMessage = "{0} field is required.")]
        [StringLength(50, ErrorMessage = "{0} cannot exceed {1} characters.")]
        public string ExpiryType { get; set; } = null!;

        /// <summary>
        /// Period after which leaves expire (in days)
        /// </summary>
        [Display(Name = "Expiry Period")]
        [Range(1, 365, ErrorMessage = "{0} must be between {1} and {2} days.")]
        public short? ExpiryPeriod { get; set; }

        /// <summary>
        /// Allows employees to apply for leave on future dates if true
        /// </summary>
        [Display(Name = "Allow Future Date")]
        [Required(ErrorMessage = "{0} field is required.")]
        public bool AllowFutureDate { get; set; }

        /// <summary>
        /// Indicates if sandwich rule check is enabled for this leave policy
        /// </summary>
        [Display(Name = "Sandwich Check")]
        [Required(ErrorMessage = "{0} field is required.")]
        public bool IsSandwichCheck { get; set; }

        /// <summary>
        /// Grade identifier this leave policy applies to.
        /// </summary>
        [Display(Name = "Grade")]
        [Required(ErrorMessage = "{0} field is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "{0} must be a positive number.")]
        public long? GradeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the grade.
        /// </summary>
        public string? GradeName { get; set; } = null;

        /// <summary>
        /// Gets or sets the code for the grade.
        /// </summary>
        public string? GradeCode { get; set; } = null;

        /// <summary>
        /// Date from which the leave policy is effective.
        /// </summary>
        [Display(Name = "Effective From")]
        [Required(ErrorMessage = "{0} field is required.")]
        [Range(typeof(DateOnly), "2020-01-01", "2100-12-31", ErrorMessage = "{0} must be a valid date.")]
        public DateOnly EffectiveFrom { get; set; }

        /// <summary>
        /// Date until which the leave policy is effective (optional).
        /// </summary>
        [Display(Name = "Effective To")]
        [Range(typeof(DateOnly), "2020-01-01", "2100-12-31", ErrorMessage = "{0} must be a valid date.")]
        public DateOnly? EffectiveTo { get; set; }

        /// <summary>
        /// Indicates if manager approval is required for WFH requests.
        /// </summary>
        [Display(Name = "Requires Manager Approval")]
        [Required(ErrorMessage = "{0} field is required.")]
        public bool RequiresManagerApproval { get; set; }

        /// <summary>
        /// Indicates if this leave policy is currently active
        /// </summary>
        [Display(Name = "Is Active")]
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
