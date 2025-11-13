namespace HRMS_Domain.Models.DTOs.Dashboard
{
    /// <summary>
    /// Represents the filter criteria for dashboard data requests.
    /// </summary>
    public class DashboardFilterRequestDto
    {
        /// <summary>
        /// Gets or sets the year for which dashboard data is requested.
        /// </summary>
        public int RequestedYear { get; set; }

        /// <summary>
        /// Gets or sets the year to compare with, if applicable.
        /// </summary>
        public int? CompareWithYear { get; set; }
    }
}
