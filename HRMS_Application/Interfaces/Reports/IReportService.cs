using HRMS_Domain.Models.DTOs.Response;

namespace HRMS_Application.Interfaces.Reports
{
    /// <summary>
    /// Provides services for generating various HRMS reports including biometric attendance logs.
    /// </summary>
    public interface IReportService
    {
        /// <summary>
        /// Retrieves biometric punch logs for specified employees within a date range.
        /// Performs validation, data retrieval, and formatting in a single service call.
        /// </summary>
        /// <param name="employeeCodes">List of employee codes to filter. If null or empty, validation error will be returned.</param>
        /// <param name="startDate">Start date for the report (UTC). Defaults to 30 days ago if not provided.</param>
        /// <param name="endDate">End date for the report (UTC). Defaults to current date/time if not provided.</param>
        /// <param name="ct">Cancellation token for async operations.</param>
        /// <returns>
        /// A <see cref="BiometricReportResponse"/> containing:
        /// - Success status
        /// - Validation or error messages
        /// - Metadata (total records, date range, etc.)
        /// - Biometric punch data ordered by employee code and timestamp
        /// </returns>
        Task<BiometricReportResponse> GetBiometricReportAsync(
            List<string>? employeeCodes,
            DateTime? startDate,
            DateTime? endDate,
            CancellationToken ct = default);
    }
}
