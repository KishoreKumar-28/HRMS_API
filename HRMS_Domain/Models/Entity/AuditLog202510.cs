using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AuditLog202510
{
    public long AuditId { get; set; }

    public string? TableName { get; set; }

    public string? RecordId { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? AuditInfo { get; set; }

    public int? EditBy { get; set; }

    public DateTime EditedAt { get; set; }
}
