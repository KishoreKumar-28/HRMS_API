using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MrfstatusHistory
{
    public int HistoryId { get; set; }

    public int StatusId { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ActionDate { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? ReasonId { get; set; }

    public bool IsActive { get; set; }

    public int? Mrfid { get; set; }

    public string? Reason { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Mrfmaster? Mrf { get; set; }

    public virtual Status Status { get; set; } = null!;
}
