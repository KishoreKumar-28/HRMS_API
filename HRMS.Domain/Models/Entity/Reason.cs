using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Reason
{
    public long ReasonId { get; set; }

    public string? TableName { get; set; }

    public long? RecordId { get; set; }

    public string? ColumnName { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? ReasonText { get; set; }

    public int? EditBy { get; set; }

    public DateTime? EditedAt { get; set; }
}
