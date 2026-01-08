using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Request DTO for initiating an employee resignation process.
    /// </summary>
    public class InitiateResignationRequestDto
    {
        /// <summary>
        /// Gets or sets the employee identifier.
        /// </summary>
        [Required(ErrorMessage = "Employee ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be greater than 0")]
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the exit type identifier.
        /// </summary>
        [Required(ErrorMessage = "Exit type is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Exit type ID must be greater than 0")]
        public int ExitTypeId { get; set; }

        /// <summary>
        /// Gets or sets the exit reason identifier.
        /// </summary>
        [Required(ErrorMessage = "Exit reason is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Exit reason ID must be greater than 0")]
        public int ExitReasonId { get; set; }

        /// <summary>
        /// Gets or sets any additional remarks or comments from the employee.
        /// </summary>
        [MaxLength(1000, ErrorMessage = "Employee remarks cannot exceed 1000 characters")]
        public string? EmployeeRemarks { get; set; }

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

        /// <summary>
        /// Gets or sets the requested end date for employment by the employee.
        /// </summary>
        public DateOnly? RequestedEndDate { get; set; }
    }
}
