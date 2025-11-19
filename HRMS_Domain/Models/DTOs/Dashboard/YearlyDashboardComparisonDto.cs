namespace HRMS_Domain.Models.DTOs.Dashboard
{
    /// <summary>
    /// Represents a yearly dashboard comparison, including current and optional comparison data.
    /// </summary>
    public class YearlyDashboardComparisonDto
    {
        /// <summary>
        /// Gets or sets the base year for the dashboard (e.g., 2025).
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Gets or sets the dashboard data for the current year.
        /// </summary>
        public DashboardResponseDto CurrentData { get; set; } = new();

        /// <summary>
        /// Gets or sets the optional comparison year (e.g., 2024).
        /// </summary>
        public int? YearCompared { get; set; }

        /// <summary>
        /// Gets or sets the optional dashboard data for the comparison year.
        /// </summary>
        public DashboardResponseDto? ComparisonData { get; set; }
    }
}
