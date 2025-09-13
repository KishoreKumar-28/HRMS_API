using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Company
{
    public Guid CompanyId { get; set; }

    public string Name { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();

    public virtual ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();
}
