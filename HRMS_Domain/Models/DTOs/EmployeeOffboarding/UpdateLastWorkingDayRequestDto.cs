using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Request DTO to update an employee's last working day (LWD) for an offboarding record.
    /// </summary>
    public class UpdateLastWorkingDayRequestDto
    {
        /// <summary>
        /// Gets or sets the employee's last working day.
        /// </summary>
        [Required(ErrorMessage = "Employment end date (LWD) is required.")]
        public DateOnly EmploymentEndDate { get; set; }
    }
}
