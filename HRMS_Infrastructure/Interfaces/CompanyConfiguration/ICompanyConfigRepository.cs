using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.CompanyConfiguration
{
    public interface ICompanyConfigRepository
    {
        Task<CompanyConfig?> GetAsync(Guid companyId, CancellationToken ct);
        Task<AttendanceSource> GetAttendanceSourceAsync(Guid companyId, CancellationToken ct);
        Task UpsertAsync(CompanyConfig config, CancellationToken ct);
    }
}
