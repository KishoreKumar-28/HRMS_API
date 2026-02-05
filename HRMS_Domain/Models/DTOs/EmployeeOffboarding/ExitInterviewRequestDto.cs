namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for submitting exit interview remarks.
    /// </summary>
    public class ExitInterviewRequestDto
    {
        /// <summary>
        /// Gets or sets the identifier of the HR user conducting the exit interview.
        /// </summary>
        public int HrUserId { get; set; }

        /// <summary>
        /// Gets or sets the remarks or feedback captured during the exit interview.
        /// </summary>
        public string Remarks { get; set; } = string.Empty;
    }
}
