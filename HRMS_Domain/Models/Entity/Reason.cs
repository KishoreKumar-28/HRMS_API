using System;
using System.Collections.Generic;
using System.Text.Json;

namespace HRMS_Domain.Models.Entity;

public partial class Reason
{
    public long ReasonId { get; set; }

    public string? TableName { get; set; }

    public long? RecordId { get; set; }

    public JsonDocument? OldValue { get; set; }

    public JsonDocument? NewValue { get; set; }

    public string? ReasonText { get; set; }

    public int? EditBy { get; set; }

    public DateTime? EditedAt { get; set; }
}
