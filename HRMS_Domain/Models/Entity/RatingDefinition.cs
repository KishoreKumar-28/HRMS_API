using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class RatingDefinition
{
    public short RatingId { get; set; }

    public string RatingName { get; set; } = null!;

    public short Score { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AnnualAttributeResponse> AnnualAttributeResponseEmployeeRatings { get; set; } = new List<AnnualAttributeResponse>();

    public virtual ICollection<AnnualAttributeResponse> AnnualAttributeResponseManagerRatings { get; set; } = new List<AnnualAttributeResponse>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<GoalKrareview> GoalKrareviews { get; set; } = new List<GoalKrareview>();
}
