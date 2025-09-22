using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class LanguageDatum
{
    public int LanguageDataId { get; set; }

    public int UserId { get; set; }

    public short LanguageId { get; set; }

    public bool? Read { get; set; }

    public bool? Write { get; set; }

    public bool? Speak { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public int? StatusId { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual Status? Status { get; set; }

    public virtual User User { get; set; } = null!;
}
