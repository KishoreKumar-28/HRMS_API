using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class City
{
    public short CityId { get; set; }

    public string CityName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public short? StateId { get; set; }

    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual ICollection<CandidateScreening> CandidateScreenings { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<ContactAddress> ContactAddressCities { get; set; } = new List<ContactAddress>();

    public virtual ICollection<ContactAddress> ContactAddressPermanentCities { get; set; } = new List<ContactAddress>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual State? State { get; set; }
}
