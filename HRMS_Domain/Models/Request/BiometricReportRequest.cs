namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Request model for biometric report generation.
    /// </summary>
    public class BiometricReportRequest
    {
        /// <summary>
        /// Gets or sets the list of employee codes to filter.
        /// </summary>
        public List<string> EmployeeCodes { get; set; } = new();

        /// <summary>
        /// Gets or sets the start date for the report (UTC).
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date for the report (UTC).
        /// </summary>
        public DateTime? EndDate { get; set; }
    }
}
