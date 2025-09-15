using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceRegularization
{
    public long RegularizationId { get; set; }

    public int UserId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public int RegularizationTypeId { get; set; }

    public DateTime? RequestedCheckIn { get; set; }

    public DateTime? RequestedCheckOut { get; set; }

    public int? RequestedStatusId { get; set; }

    public string? Remarks { get; set; }

    public string ApprovalStatus { get; set; } = null!;

    public int? ApproverId { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual RegularizationTypeMaster RegularizationType { get; set; } = null!;

    public virtual AttendanceStatusMaster? RequestedStatus { get; set; }

    public virtual User User { get; set; } = null!;
}
