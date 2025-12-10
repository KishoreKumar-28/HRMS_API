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
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the reason for resignation provided by the employee.
        /// </summary>
        public string? ReasonForResignation { get; set; }

        /// <summary>
        /// Gets or sets any additional remarks or comments from the employee.
        /// </summary>
        public string? EmployeeRemarks { get; set; }

        /// <summary>
        /// Gets or sets the personal email address of the employee.
        /// </summary>
        public string PersonalEmail { get; set; } = null!;

        /// <summary>
        /// Gets or sets the personal contact number of the employee.
        /// </summary>
        public long PersonalNumber { get; set; }
    }
}
