using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CompanyConfig
{
    public Guid CompanyId { get; set; }

    public short AttendanceSource { get; set; }

    public string? LogoUrl { get; set; }

    public string? BannerUrl { get; set; }

    public string? BackdropUrl { get; set; }

    public string? FaviconUrl { get; set; }

    public string? PrimaryColor { get; set; }

    public string? SecondaryColor { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }
}
