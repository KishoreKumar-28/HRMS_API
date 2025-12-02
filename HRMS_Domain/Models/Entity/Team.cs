using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Team
{
    public short TeamId { get; set; }

    public string TeamName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public Guid CompanyId { get; set; }

    public short DepartmentId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Department Department { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<Mrfmaster> Mrfmasters { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
