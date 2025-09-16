using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MasterMetum
{
    public short MasterId { get; set; }

    public string MasterName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }
    public string? ColumnId { get; set; } = null!;
    public string ColumnName { get; set; } = null!;

    public string EndpointName { get; set; } = null!;

    public string? ColumnId { get; set; }
}
