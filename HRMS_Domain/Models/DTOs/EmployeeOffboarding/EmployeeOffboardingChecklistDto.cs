using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for employee offboarding checklist information.
    /// </summary>
    public class EmployeeOffboardingChecklistDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the checklist item.
        /// </summary>
        public long ChecklistId { get; set; }

        /// <summary>
        /// Gets or sets the employee clearance identifier.
        /// </summary>
        public long EmployeeClearanceId { get; set; }

        /// <summary>
        /// Gets or sets the label for the checklist item.
        /// </summary>
        [Required(ErrorMessage = "Item label is required.")]
        [StringLength(200, ErrorMessage = "Item label cannot exceed 200 characters.")]
        public string ItemLabel { get; set; } = null!;

        /// <summary>
        /// Gets or sets a value indicating whether this item is checked.
        /// </summary>
        public bool? IsChecked { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last updated this item.
        /// </summary>
        public int? UpdatedBy { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this item was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this checklist item is active.
        /// </summary>
        public bool IsActive { get; set; }
    }
}
