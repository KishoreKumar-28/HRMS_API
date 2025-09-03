using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Country
{
    public short CountryId { get; set; }

    public string CountryName { get; set; } = null!;

    public bool? IsActive { get; set; } = true;

    public int AddedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }
}
