using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ShiftChangeRequest
{
    public int RequestId { get; set; }

    public int UserId { get; set; }

    public short CurrentShiftId { get; set; }

    public short RequestedShiftId { get; set; }

    public DateOnly ShiftDate { get; set; }

    public string? Reason { get; set; }

    public string Status { get; set; } = null!;

    public int? ManagerId { get; set; }

    public string? ResponseRemarks { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public int AssignShiftId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public virtual AssignShift AssignShift { get; set; } = null!;

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Shift CurrentShift { get; set; } = null!;

    public virtual Shift RequestedShift { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
