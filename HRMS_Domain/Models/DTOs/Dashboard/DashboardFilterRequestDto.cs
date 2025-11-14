using System.ComponentModel.DataAnnotations;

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
        [Required]
        [Range(2020, 2100, ErrorMessage = "RequestedYear must be between {1} and {2}.")]
        public int RequestedYear { get; set; }

        /// <summary>
        /// Gets or sets the year to compare with, if applicable.
        /// </summary>
        [Range(2020, 2100, ErrorMessage = "CompareWithYear must be between {1} and {2}.")]
        public int? CompareWithYear { get; set; }
    }
}
