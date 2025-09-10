using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.Entity;

public partial class Holiday
{
    public short HolidayId { get; set; }

    public int Year { get; set; }

    public string HolidayType { get; set; } = null!;

    public string HolidayName { get; set; } = null!;

    public DateOnly Date { get; set; }

    public short CompanyId { get; set; }

    public short? BranchId { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    [JsonIgnore]
    public virtual Branch Branch { get; set; } = null!;
    [JsonIgnore]
    public virtual Company Company { get; set; } = null!;
    [JsonIgnore]
    public virtual User CreatedByNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual User? EditedByNavigation { get; set; }
}
