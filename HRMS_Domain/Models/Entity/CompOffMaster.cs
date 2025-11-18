using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CompOffMaster
{
    public long CompOffId { get; set; }

    public int UserId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public DateOnly WorkDate { get; set; }

    public decimal WorkedHours { get; set; }

    public decimal RequiredHours { get; set; }

    public int StatusId { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public string? Remarks { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool? IsRead { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual AttendanceStatusMaster Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
