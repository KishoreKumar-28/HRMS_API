using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VwWhatsNew
{
    public string? Section { get; set; }

    public Guid? CompanyId { get; set; }

    public short? BranchId { get; set; }

    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public string? ProfileImage { get; set; }

    public string? Designation { get; set; }

    public DateOnly? EventData { get; set; }

    public string? ExtraInfo { get; set; }

    public short? EventsOptionId { get; set; }

    public int? TemplateId { get; set; }
}
