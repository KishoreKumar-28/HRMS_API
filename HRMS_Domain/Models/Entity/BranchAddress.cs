using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.Entity;

public partial class BranchAddress
{
    public short BranchAddressId { get; set; }

    public short? FlatNo { get; set; }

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
    [JsonIgnore]
    public virtual Branch Branch { get; set; } = null!;
    [JsonIgnore]
    public virtual City? City { get; set; }
    [JsonIgnore]
    public virtual Company Company { get; set; } = null!;
    [JsonIgnore]
    public virtual Country? Country { get; set; }
    [JsonIgnore]
    public virtual User? CreatedByNavigation { get; set; }
    [JsonIgnore]
    public virtual User? EditedByNavigation { get; set; }
    [JsonIgnore]
    public virtual State? State { get; set; }
}
