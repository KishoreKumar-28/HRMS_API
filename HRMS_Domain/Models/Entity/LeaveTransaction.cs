using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class LeaveTransaction
{
    public long LeaveTransactionId { get; set; }

    public int EmpId { get; set; }

    public int LeaveTypeId { get; set; }

    public DateOnly FromDate { get; set; }

    public int FromLeaveDayPart { get; set; }

    public DateOnly ToDate { get; set; }

    public int? ToLeaveDayPart { get; set; }

    public decimal NumberOfDays { get; set; }

    public string LeaveReason { get; set; } = null!;

    public string? Remarks { get; set; }

    public int LeaveStatus { get; set; }

    public int? StatusChangedBy { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public bool IsMedicalLeave { get; set; }

    public string? LeaveDocument { get; set; }

    public string? EmergencyContact { get; set; }

    public bool? IsRead { get; set; }

    public string? EmployeeContactNumber { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual User Emp { get; set; } = null!;

    public virtual LeaveType LeaveType { get; set; } = null!;

    public virtual User? StatusChangedByNavigation { get; set; }
}
