using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Language
{
    public short LanguageId { get; set; }

    public string LanguageName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<LanguageDatum> LanguageData { get; set; } = new List<LanguageDatum>();
}
