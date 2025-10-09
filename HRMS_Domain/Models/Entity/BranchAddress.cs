using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class BranchAddress
{
    public short BranchAddressId { get; set; }

    public string? FlatNo { get; set; }

    public string? BlockName { get; set; }

    public string? Address { get; set; }

    public short? CityId { get; set; }

    public short? StateId { get; set; }

    public short? CountryId { get; set; }

    public long? Pincode { get; set; }

    public short BranchId { get; set; }

    public Guid CompanyId { get; set; }

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual City? City { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Country? Country { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual State? State { get; set; }
}
