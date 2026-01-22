using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for offboarding checklist template information.
    /// </summary>
    public class OffboardingChecklistTemplateDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the template item.
        /// </summary>
        public long TemplateId { get; set; }

        /// <summary>
        /// Gets or sets the clearance type identifier.
        /// </summary>
        public int ClearanceTypeId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the label for the checklist item.
        /// </summary>
        [Required(ErrorMessage = "Item label is required.")]
        [StringLength(200, ErrorMessage = "Item label cannot exceed 200 characters.")]
        public string ItemLabel { get; set; } = null!;

        /// <summary>
        /// Gets or sets the display order for the checklist item.
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this template item is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created this record.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last edited this record.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this record was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit log identifier associated with this record.
        /// </summary>
        public long? AuditId { get; set; }

        /// <summary>
        /// Gets or sets the clearance type name (display only).
        /// </summary>
        public string? ClearanceTypeName { get; set; }
    }
}
