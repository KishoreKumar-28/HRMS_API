using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.Entity;

public partial class CoreSkill
{
    public int SkillId { get; set; }

    public string SkillName { get; set; } = null!;

    public string Notes { get; set; } = null!;

    public int LevelOfProficiency { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public int UserId { get; set; }

    public bool? IsActive { get; set; }

    public int StatusId { get; set; }
    [JsonIgnore]
    public virtual User CreatedByNavigation { get; set; } = null!;
    [JsonIgnore]

    public virtual User? EditedByNavigation { get; set; }
    [JsonIgnore]

    public virtual Status Status { get; set; } = null!;
    [JsonIgnore]

    public virtual User User { get; set; } = null!;
}
