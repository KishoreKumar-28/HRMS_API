using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    /// <summary>
    /// Data Transfer Object for leave type information.
    /// </summary>
    public class LeaveTypeDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the leave type.
        /// </summary>
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the leave type.
        /// </summary>
        [Display(Name = "Leave Type Name")]
        [Required(ErrorMessage = "{0} field is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Leave type name must be between {2} and {1} characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Leave type name can only contain alphabetic characters and spaces.")]
        public string LeaveTypeName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the short code for the leave type.
        /// </summary>
        [Display(Name = "Leave Short Code")]
        [Required(ErrorMessage = "{0} field is required.")]
        [StringLength(5, MinimumLength = 2, ErrorMessage = "Short code must be between {2} and {1} characters.")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Short code can only contain alphabetic characters.")]
        public string ShortCode { get; set; } = null!;

        /// <summary>
        /// Gets or sets a value indicating whether this is a paid leave type.
        /// </summary>
        [Display(Name = "IsPaidLeave")]
        [Required(ErrorMessage = "{0} field is required.")]
        public bool IsPaidLeave { get; set; }

        /// <summary>
        /// Gets or sets the company ID associated with this leave type.
        /// </summary>
        [Display(Name = "Company ID")]
        public Guid? CompanyId { get; set; } = Guid.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether this leave type is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user who created this leave type.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user who last edited this leave type.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time when this leave type was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when this leave type was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit identifier for tracking changes.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
