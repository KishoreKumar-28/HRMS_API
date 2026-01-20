using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for clearance type information.
    /// </summary>
    public class ClearanceTypeDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the clearance type.
        /// </summary>
        public int ClearanceTypeId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the clearance type.
        /// </summary>
        [Required(ErrorMessage = "Clearance name is required.")]
        [StringLength(100, ErrorMessage = "Clearance name cannot exceed 100 characters.")]
        public string ClearanceName { get; set; } = null!;

        /// <summary>
        /// Gets or sets a value indicating whether this clearance type is active.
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
    }
}
