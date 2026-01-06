using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.CompanyConfiguration
{
    public interface ICompanyConfigService
    {
        Task<CompanyConfig?> GetAsync(Guid companyId, CancellationToken ct);
        Task<AttendanceSource> GetAttendanceSourceAsync(Guid companyId, CancellationToken ct);
        Task UpsertAsync(CompanyConfig config, int actorUserId, CancellationToken ct);
    }
}
