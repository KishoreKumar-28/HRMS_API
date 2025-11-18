using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Domain.Utilities.JWT;

namespace HRMS_Application.Interfaces.Dashboard
{
    /// <summary>
    /// Provides dashboard-related data for the current user.
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Retrieves dashboard data for the specified user.
        /// </summary>
        /// <param name="user">The accessor containing current user information.</param>
        /// <param name="ct">A cancellation token for the async operation.</param>
        /// <returns>A <see cref="DashboardResponseDto"/> containing dashboard information.</returns>
        Task<DashboardResponseDto> GetDashboardAsync(CurrentUserAccessor user, CancellationToken ct);

        /// <summary>
        /// Retrieves dashboard data for the specified user and year.
        /// </summary>
        /// <param name="user">The accessor containing current user information.</param>
        /// <param name="ct">A cancellation token for the async operation.</param>
        /// <param name="year">The year to filter dashboard data.</param>
        /// <returns>A <see cref="DashboardResponseDto"/> containing dashboard information for the specified year.</returns>
        Task<DashboardResponseDto> GetDashboardAsync(CurrentUserAccessor user, CancellationToken ct, int year);

        /// <summary>
        /// Retrieves filtered dashboard data based on the specified criteria.
        /// </summary>
        /// <param name="user">The accessor containing current user information.</param>
        /// <param name="filter">The filter criteria to apply to the dashboard data. Must not be null.</param>
        /// <param name="ct">A cancellation token for the async operation.</param>
        /// <returns>A <see cref="YearlyDashboardComparisonDto"/> containing the filtered dashboard information.</returns>
        Task<YearlyDashboardComparisonDto> GetFilteredDashboardDataAsync(CurrentUserAccessor user, DashboardFilterRequestDto filter, CancellationToken ct);
    }
}
