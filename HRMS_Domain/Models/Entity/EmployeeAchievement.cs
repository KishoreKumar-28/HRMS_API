using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeAchievement
{
    public int AchievementId { get; set; }

    public int UserId { get; set; }

    public bool AchievementApplicable { get; set; }

    public string Achievement { get; set; } = null!;

    public int AchievementTypeId { get; set; }

    public string? Notes { get; set; }

    public int StatusId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool? IsAchievement { get; set; }

    public long? ReasonId { get; set; }

    public bool? IsActive { get; set; }

    [JsonIgnore]
    public virtual AchievementType AchievementType { get; set; } = null!;
    [JsonIgnore]
    public virtual User CreatedByNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual User? EditedByNavigation { get; set; }
    [JsonIgnore]
    public virtual Status Status { get; set; } = null!;
    [JsonIgnore]
    public virtual User User { get; set; } = null!;
}
