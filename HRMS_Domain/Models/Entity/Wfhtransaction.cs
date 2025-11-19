using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class WfhTransaction
{
    public long WfhTransactionId { get; set; }

    public int EmpId { get; set; }

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public decimal NumberOfDays { get; set; }

    public string WfhReason { get; set; } = null!;

    public string? Remarks { get; set; }

    public int Status { get; set; }

    public int? StatusChangedBy { get; set; }

    public bool IsMedical { get; set; }

    public string? WfhReasonDocument { get; set; }

    public string? EmergencyContact { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public bool? IsRead { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual User Emp { get; set; } = null!;

    public virtual User? StatusChangedByNavigation { get; set; }
}
