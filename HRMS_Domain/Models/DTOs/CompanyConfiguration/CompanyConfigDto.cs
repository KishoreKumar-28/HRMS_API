using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.CompanyConfiguration
{
    public sealed record CompanyConfigDto(
        Guid CompanyId,
        AttendanceSource AttendanceSource,
        string? LogoUrl,
        string? BannerUrl,
        string? BackdropUrl,
        string? FaviconUrl
    );
}
