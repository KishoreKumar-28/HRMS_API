using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceRegularization
{
    public long RegularizationId { get; set; }

    public long AttendanceId { get; set; }

    public int UserId { get; set; }

    public int RegularizationTypeId { get; set; }

    public int StatusId { get; set; }

    public string? Remarks { get; set; }

    public int? ReviewerUserId { get; set; }

    public string? ReviewerComments { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public bool? IsRead { get; set; }

    public virtual DailyAttendance Attendance { get; set; } = null!;

    public virtual RegularizationTypeMaster RegularizationType { get; set; } = null!;

    public virtual User? ReviewerUser { get; set; }

    public virtual AttendanceStatusMaster Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
