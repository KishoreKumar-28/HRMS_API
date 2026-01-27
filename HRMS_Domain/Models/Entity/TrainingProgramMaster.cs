using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class TrainingProgramMaster
{
    public int TrainingProgramId { get; set; }

    public Guid CompanyId { get; set; }

    public string ProgramName { get; set; } = null!;

    public string? ProgramType { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AnnualTrainingNeed> AnnualTrainingNeeds { get; set; } = new List<AnnualTrainingNeed>();

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }
}
