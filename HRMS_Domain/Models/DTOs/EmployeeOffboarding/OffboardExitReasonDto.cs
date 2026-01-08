using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for offboard exit reason information.
    /// </summary>
    public class OffboardExitReasonDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the exit reason.
        /// </summary>
        public int ExitReasonId { get; set; }

        /// <summary>
        /// Gets or sets the name of the exit reason.
        /// </summary>
        [Required(ErrorMessage = "Exit reason name is required.")]
        [StringLength(100, ErrorMessage = "Exit reason name cannot exceed 100 characters.")]
        public string ExitReasonName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the exit type identifier that this reason belongs to.
        /// </summary>
        [Required(ErrorMessage = "Exit type ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Exit type ID must be a positive number.")]
        public int ExitTypeId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this exit reason is active.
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
