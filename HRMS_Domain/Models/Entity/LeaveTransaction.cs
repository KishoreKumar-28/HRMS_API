using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class LeaveTransaction
{
    public long LeaveTransactionId { get; set; }

    public int UserId { get; set; }

    public short LeaveTypeId { get; set; }

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public short NumberOfDays { get; set; }

    public string LeaveReason { get; set; } = null!;

    public string? LeaveDetail { get; set; }

    public bool IsApproved { get; set; }

    public int? ApprovedBy { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? ReasonId { get; set; }
}
