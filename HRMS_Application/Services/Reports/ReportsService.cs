using HRMS_Application.Interfaces.Reports;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Models.DTOs.Response;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Biometric;

namespace HRMS_Application.Services.Reports
{
    /// <summary>
    /// Service implementation for generating various HRMS reports including biometric attendance logs.
    /// Provides functionality to retrieve, filter, and format biometric punch data for reporting purposes.
    /// Handles all validation, business logic, and error handling.
    /// </summary>
    public class ReportsService : IReportService
    {
        private readonly IBiometricRepository _biometricRepository;
        private readonly CurrentUserAccessor _me;
        private const int DefaultLookbackDays = 30;
        private const int MaxLookbackDays = 365;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsService"/> class.
        /// </summary>
        /// <param name="biometricRepository">Repository for accessing biometric data.</param>
        /// <exception cref="ArgumentNullException">Thrown when biometricRepository is null.</exception>
        public ReportsService(IBiometricRepository biometricRepository, CurrentUserAccessor me)
        {
            _biometricRepository = biometricRepository ?? throw new ArgumentNullException(nameof(biometricRepository));
            _me = me ?? throw new ArgumentNullException(nameof(me));
        }

        /// <inheritdoc />
        public async Task<BiometricReportResponse> GetBiometricReportAsync(
            List<string>? employeeCodes,
            DateTime? startDate,
            DateTime? endDate,
            CancellationToken ct = default)
        {
            AppLogger.Info($"GetBiometricReportAsync started with {employeeCodes?.Count ?? 0} employee codes");
            
            try
            {
                // Validate employee codes
                if (employeeCodes == null || !employeeCodes.Any())
                {
                    AppLogger.Info("GetBiometricReportAsync called with no employee codes");
                    return BiometricReportResponse.CreateFailure(
                        "At least one employee code is required.",
                        "employeeCodes parameter is required and must contain at least one value.");
                }

                // Remove null, empty, or whitespace-only employee codes
                var validEmployeeCodes = employeeCodes
                    .Where(code => !string.IsNullOrWhiteSpace(code))
                    .Select(code => code.Trim())
                    .Distinct()
                    .ToList();

                if (!validEmployeeCodes.Any())
                {
                    AppLogger.Info("GetBiometricReportAsync: All employee codes were invalid");
                    return BiometricReportResponse.CreateFailure(
                        "All provided employee codes are invalid.",
                        "Employee codes must not be null, empty, or whitespace.");
                }

                // Set default date range if not provided
                var windowStart = startDate ?? DateTime.UtcNow.Date.AddDays(-DefaultLookbackDays);
                var windowEnd = endDate ?? DateTime.UtcNow;

                // Validate date range
                if (windowStart > windowEnd)
                {
                    AppLogger.Info($"GetBiometricReportAsync: Invalid date range - Start: {windowStart}, End: {windowEnd}");
                    return BiometricReportResponse.CreateFailure(
                        "Start date cannot be after end date.",
                        $"Provided start date ({windowStart:yyyy-MM-dd}) is after end date ({windowEnd:yyyy-MM-dd}).");
                }

                // Validate maximum date range
                var dateRangeInDays = (windowEnd - windowStart).TotalDays;
                if (dateRangeInDays > MaxLookbackDays)
                {
                    AppLogger.Info($"GetBiometricReportAsync: Date range exceeds maximum allowed days ({MaxLookbackDays})");
                    return BiometricReportResponse.CreateFailure(
                        $"Date range cannot exceed {MaxLookbackDays} days.",
                        $"Requested date range is {dateRangeInDays:F0} days, but maximum allowed is {MaxLookbackDays} days.");
                }

                AppLogger.Info($"Fetching biometric logs for {validEmployeeCodes.Count} employees from {windowStart:yyyy-MM-dd} to {windowEnd:yyyy-MM-dd}");

                // Fetch biometric logs
                var logs = await _biometricRepository.GetBiometricLogsForEmployeeCodesAsync(
                                    _me.CompanyId(),
                                    (short?)_me.BranchId(),
                                    validEmployeeCodes,
                                    windowStart,
                                    windowEnd,
                                    ct);

                /*var logs = await _biometricRepository.GetBiometricLogsForEmployeeCodesAsync(
                    validEmployeeCodes,
                    windowStart,
                    windowEnd,
                    ct);*/

                if (logs == null || !logs.Any())
                {
                    AppLogger.Info("No biometric logs found for the specified criteria");
                    return BiometricReportResponse.CreateSuccess(
                        new List<BiometricPunchDto>(),
                        windowStart,
                        windowEnd,
                        validEmployeeCodes);
                }

                // Sort results for consistent reporting
                var sortedLogs = logs
                    .OrderBy(l => l.EmployeeCode)
                    .ThenBy(l => l.LogDate)
                    .ToList();

                AppLogger.Info($"GetBiometricReportAsync completed successfully. Retrieved {sortedLogs.Count} records");
                
                return BiometricReportResponse.CreateSuccess(
                    sortedLogs,
                    windowStart,
                    windowEnd,
                    validEmployeeCodes);
            }
            catch (OperationCanceledException)
            {
                AppLogger.Info("GetBiometricReportAsync was cancelled");
                return BiometricReportResponse.CreateFailure(
                    "Request was cancelled.",
                    "The operation was cancelled by the client.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetBiometricReportAsync: {ex.Message}", ex);
                return BiometricReportResponse.CreateFailure(
                    "An error occurred while generating the report.",
                    "Internal server error. Please contact support if the issue persists.");
            }
        }
    }
}
