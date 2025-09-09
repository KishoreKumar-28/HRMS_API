using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ExceptionTypeMaster
{
    public int ExceptionTypeId { get; set; }

    public string ExceptionTypeCode { get; set; } = null!;

    public string ExceptionTypeName { get; set; } = null!;

    public string? Description { get; set; }

    public string Severity { get; set; } = null!;

    public bool IsAutoResolvable { get; set; }

    public bool RequiresApproval { get; set; }

    public bool NotificationRequired { get; set; }

    public string? DisplayColor { get; set; }

    public short DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AttendanceException> AttendanceExceptions { get; set; } = new List<AttendanceException>();
}
