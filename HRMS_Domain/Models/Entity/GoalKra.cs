using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class GoalKra
{
    public int Kraid { get; set; }

    public int GoalId { get; set; }

    public int UserId { get; set; }

    public int StatusId { get; set; }

    public string KraTitle { get; set; } = null!;

    public decimal WeightagePercent { get; set; }

    public string KpiDescription { get; set; } = null!;

    public string? MeasurementCriteria { get; set; }

    public string? Remarks { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual QuarterlyGoal Goal { get; set; } = null!;

    public virtual ICollection<GoalKrareview> GoalKrareviews { get; set; } = new List<GoalKrareview>();

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
