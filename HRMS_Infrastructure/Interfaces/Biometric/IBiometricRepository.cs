using HRMS_Domain.Models.DTOs.Biometric;

namespace HRMS_Infrastructure.Interfaces.Biometric
{
    /// <summary>
    /// Provides biometric punch retrieval operations used for merging
    /// with web punches during attendance processing.
    /// </summary>
    public interface IBiometricRepository
    {
        /// <summary>
        /// Returns the earliest IN punch and the latest OUT punch for the employee
        /// on the specified date, based on biometric device logs.
        /// </summary>
        /// <param name="employeeCode">Unique biometric employee code.</param>
        /// <param name="date">Attendance date being evaluated.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// A tuple containing <c>InTime</c> and <c>OutTime</c>.
        /// Returns <c>null</c> values if no biometric logs exist.
        /// </returns>
        Task<(DateTime? inTime, DateTime? outTime)> GetInOutAsync(
            string employeeCode,
            DateOnly date,
            CancellationToken ct = default);

        /// <summary>
        /// Determines whether the employee has at least one biometric Check-In
        /// punch for the specified date.
        /// </summary>
        Task<bool> HasCheckInAsync(
            string employeeCode,
            DateOnly date,
            CancellationToken ct = default);

        /// <summary>
        /// Retrieves all biometric punches for an employee within the given
        /// date-time window.
        /// </summary>
        /// <param name="empCode">Biometric employee code.</param>
        /// <param name="start">Start of the window (inclusive).</param>
        /// <param name="end">End of the window (inclusive).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// A list of biometric punch logs ordered by timestamp.
        /// </returns>
        Task<List<BiometricPunchDto>> GetLogsBetween(
            string empCode,
            DateTime start,
            DateTime end,
            CancellationToken ct);
        Task<List<BiometricPunchDto>> GetBiometricLogsForEmployeeCodesAsync(List<string> empCodes, DateTime windowStartUtc, DateTime windowEndUtc, CancellationToken ct);

    }
}
