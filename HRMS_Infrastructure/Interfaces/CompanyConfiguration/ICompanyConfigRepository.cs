using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.CompanyConfiguration
{
    public interface ICompanyConfigRepository
    {
        /// <summary>
        /// Gets the raw company configuration entity.
        /// </summary>
        Task<CompanyConfig?> GetAsync(Guid companyId, CancellationToken ct);

        /// <summary>
        /// Returns attendance source for a company with a safe default.
        /// Used by attendance, scheduler, and background jobs.
        /// </summary>
        Task<AttendanceSource> GetAttendanceSourceAsync(Guid companyId, CancellationToken ct);

        /// <summary>
        /// Creates or updates company configuration with audit support.
        /// </summary>
        Task UpsertAsync(
            CompanyConfig entity,
            int userId,
            CancellationToken ct);
    }
}
