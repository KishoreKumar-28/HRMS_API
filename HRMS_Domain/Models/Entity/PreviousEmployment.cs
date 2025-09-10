using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PreviousEmployment
{
    public int Id { get; set; }

    public string CompanyName { get; set; } = null!;

    public DateTime FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public short? RoleId { get; set; }

    public short? DesignationId { get; set; }

    public double? Salary { get; set; }

    public string? FunctionalArea { get; set; }

    public string? Location { get; set; }

    public string? Others { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public int? UserId { get; set; }

    public long? ReasonId { get; set; }

    public bool IsActive { get; set; }

    public int StatusId { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Designation? Designation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual Role? Role { get; set; }

    public virtual Status Status { get; set; } = null!;

    public virtual User? User { get; set; }
}
