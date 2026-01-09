using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.CompanyConfiguration;

namespace HRMS_Application.Interfaces.CompanyConfiguration
{
    public interface ICompanyConfigService
    {
        /// <summary>
        /// Gets the company configuration for a given company.
        /// </summary>
        Task<CompanyConfigDto?> GetAsync(Guid companyId, CancellationToken ct);

        /// <summary>
        /// Returns the effective attendance source for a company.
        /// Safe for scheduler and background jobs.
        /// </summary>
        Task<AttendanceSource> GetAttendanceSourceAsync(Guid companyId, CancellationToken ct);

        /// <summary>
        /// Creates or updates company configuration with audit logging.
        /// </summary>
        Task UpsertAsync(
            CompanyConfigUpsertDto dto,
            int actorUserId,
            CancellationToken ct);
    }
}
