using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeFamily
{
    public int FamilyId { get; set; }

    public int UserId { get; set; }

    public string MemberName { get; set; } = null!;

    public string Relationship { get; set; } = null!;

    public DateTime? DateOfBirth { get; set; }

    public string? Occupation { get; set; }

    public decimal? IncomePerAnnum { get; set; }

    public bool? NomineeForPf { get; set; }

    public decimal? PfsharePercentage { get; set; }

    public bool? NomineeForGratuity { get; set; }

    public decimal? GratuitySharePercentage { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int StatusId { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
