using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for offboard exit type information.
    /// </summary>
    public class OffboardExitTypeDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the exit type.
        /// </summary>
        public int ExitTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the exit type.
        /// </summary>
        [Required(ErrorMessage = "Exit type name is required.")]
        [StringLength(100, ErrorMessage = "Exit type name cannot exceed 100 characters.")]
        public string ExitTypeName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the short code for the exit type.
        /// </summary>
        [Required(ErrorMessage = "Short code is required.")]
        [StringLength(10, ErrorMessage = "Short code cannot exceed 10 characters.")]
        public string ShortCode { get; set; } = null!;

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this exit type is active.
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
