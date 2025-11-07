using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.Masters
{
    /// <summary>
    /// Data Transfer Object for employee type information.
    /// </summary>
    public class EmployeeTypeDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the employee type.
        /// </summary>
        public int EmpTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the employee type.
        /// </summary>
        [Display(Name = "Employee Type Name")]
        [Required(ErrorMessage = "{0} field is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Employee type name must be between {2} and {1} characters.")]
        [RegularExpression(@"^[a-zA-Z\s-]+$", ErrorMessage = "Employee type name can only contain alphabetic characters, spaces and hyphens.")]
        public string EmpTypeName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the company ID associated with this leave type.
        /// </summary>
        [Display(Name = "Company ID")]
        public Guid? CompanyId { get; set; } = Guid.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether this employee type is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user who created this employee type.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user who last edited this employee type.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time when this employee type was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when this employee type was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit identifier for tracking changes.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
