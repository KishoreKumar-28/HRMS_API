using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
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
        string? FaviconUrl,
        string? PrimaryColor,
        string? SecondaryColor)
    {
        public static CompanyConfigDto From(CompanyConfig e) =>
            new(
                e.CompanyId,
                (AttendanceSource)e.AttendanceSource,
                e.LogoUrl,
                e.BannerUrl,
                e.BackdropUrl,
                e.FaviconUrl,
                e.PrimaryColor,
                e.SecondaryColor
            );
    }

    public sealed record CompanyConfigUpsertDto(
        Guid CompanyId,
        AttendanceSource AttendanceSource,
        string? LogoUrl,
        string? BannerUrl,
        string? BackdropUrl,
        string? FaviconUrl,
        string? PrimaryColor,
        string? SecondaryColor);
}
