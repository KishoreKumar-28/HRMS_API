using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.StatutoryReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.StatutoryReport
{
    public interface IStatutoryReportService
    {
        Task<StatutoryReportDto> GetStatutoryReportAsync(StatutoryRequestDto req,CancellationToken ct);
    }
}
