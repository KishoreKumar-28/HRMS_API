using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class State
{
    public short StateId { get; set; }

    public string StateName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public short? CountryId { get; set; }

    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual ICollection<CandidateScreening> CandidateScreenings { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual ICollection<ContactAddress> ContactAddressPermanentStates { get; set; } = new List<ContactAddress>();

    public virtual ICollection<ContactAddress> ContactAddressStates { get; set; } = new List<ContactAddress>();

    public virtual Country? Country { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }
}
