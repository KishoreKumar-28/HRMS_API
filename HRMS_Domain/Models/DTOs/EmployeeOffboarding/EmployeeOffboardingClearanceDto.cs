using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for employee offboarding clearance information.
    /// </summary>
    public class EmployeeOffboardingClearanceDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the employee clearance.
        /// </summary>
        public long EmployeeClearanceId { get; set; }

        /// <summary>
        /// Gets or sets the offboarding identifier.
        /// </summary>
        public long OffboardId { get; set; }

        /// <summary>
        /// Gets or sets the clearance type identifier.
        /// </summary>
        public int ClearanceTypeId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the clearance type name.
        /// </summary>
        public string? ClearanceTypeName { get; set; }

        /// <summary>
        /// Gets or sets the status of the clearance.
        /// </summary>
        [Required(ErrorMessage = "Status is required.")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        public string Status { get; set; } = null!;

        /// <summary>
        /// Gets or sets the timestamp when the clearance was completed.
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who completed the clearance.
        /// </summary>
        public int? CompletedBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this clearance record is active.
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
