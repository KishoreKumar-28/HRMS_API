namespace HRMS_Domain.Models.DTOs.Masters
{
    /// <summary>
    /// Data Transfer Object representing a marital status.
    /// </summary>
    public class MaritalStatusMasterDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the marital status.
        /// </summary>
        public int MaritalStatusId { get; set; }

        /// <summary>
        /// Gets or sets the name of the marital status.
        /// </summary>
        public string MaritalStatusName { get; set; } = null!;

        /// <summary>
        /// Gets or sets a value indicating whether the entity is currently active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created the entity.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last edited the item.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the object was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the entity was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier associated with the audit record.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
