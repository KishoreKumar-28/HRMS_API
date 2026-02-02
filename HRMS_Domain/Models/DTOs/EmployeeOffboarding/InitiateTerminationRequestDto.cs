using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Request payload for initiating employee termination in the offboarding module.
    /// </summary>
    public class InitiateTerminationRequestDto
    {
        /// <summary>
        /// Employee ID to be terminated.
        /// </summary>
        public int EmpId { get; set; }

        /// <summary>
        /// Exit type ID (should correspond to Termination).
        /// </summary>
        public int ExitTypeId { get; set; }

        /// <summary>
        /// Termination reason ID.
        /// </summary>
        public int ExitReasonId { get; set; }

        /// <summary>
        /// Effective date of termination.
        /// </summary>
        public DateOnly EffectiveDate { get; set; }

        /// <summary>
        /// Additional remarks for termination.
        /// </summary>
        public string? Remarks { get; set; }

        /// <summary>
        /// Gets or sets the personal email address of the employee.
        /// </summary>
        [Required(ErrorMessage = "Personal email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        [MaxLength(100, ErrorMessage = "Email address cannot exceed 100 characters")]
        public string PersonalEmail { get; set; } = null!;

        /// <summary>
        /// Gets or sets the personal contact number of the employee.
        /// </summary>
        [Required(ErrorMessage = "Personal contact number is required")]
        [Range(1000000000, 9999999999999999, ErrorMessage = "Personal contact number must be between 10 and 16 digits")]
        public long PersonalNumber { get; set; }
    }
}
