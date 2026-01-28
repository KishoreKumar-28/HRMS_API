using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeOffboardStateHistory
{
    public long HistoryId { get; set; }

    public long OffboardId { get; set; }

    public string FromStatus { get; set; } = null!;

    public string ToStatus { get; set; } = null!;

    public string? Remarks { get; set; }

    public string ChangedBy { get; set; } = null!;

    public DateTime ChangedAt { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public virtual EmployeeOffboard Offboard { get; set; } = null!;
}
