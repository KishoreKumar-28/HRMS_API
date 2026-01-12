using HRMS_Domain.Models.DTOs.Biometric;

namespace HRMS_Infrastructure.Interfaces.Biometric
{
    /// <summary>
    /// Provides biometric punch retrieval operations used for merging
    /// with web punches during attendance processing.
    /// </summary>
    public interface IBiometricRepository
    {
        Task<(DateTime? inTime, DateTime? outTime)> GetInOutAsync(
            Guid companyId,
            short? branchId,
            string employeeCode,
            DateOnly date,
            CancellationToken ct = default);

        Task<bool> HasCheckInAsync(
            Guid companyId,
            short? branchId,
            string employeeCode,
            DateOnly date,
            CancellationToken ct = default);

        Task<List<BiometricPunchDto>> GetLogsBetween(
            Guid companyId,
            short? branchId,
            string empCode,
            DateTime start,
            DateTime end,
            CancellationToken ct);
        Task<List<BiometricPunchDto>> GetBiometricLogsForEmployeeCodesAsync(
           Guid companyId,
           short? branchId,
           List<string> employeeCodes,
           DateTime start,
           DateTime end,
           CancellationToken ct);
    }
}
