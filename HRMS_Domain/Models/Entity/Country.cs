using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Country
{
    public short CountryId { get; set; }

    public string CountryName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual ICollection<CandidateScreening> CandidateScreenings { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<ContactAddress> ContactAddressCountries { get; set; } = new List<ContactAddress>();

    public virtual ICollection<ContactAddress> ContactAddressPermanentCountries { get; set; } = new List<ContactAddress>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<State> States { get; set; } = new List<State>();
}
