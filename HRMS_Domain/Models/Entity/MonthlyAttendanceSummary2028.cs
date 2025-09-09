using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MonthlyAttendanceSummary2028
{
    public long SummaryId { get; set; }

    public int UserId { get; set; }

    public short Year { get; set; }

    public short Month { get; set; }

    public DateOnly SummaryDate { get; set; }

    public short? TotalWorkingDays { get; set; }

    public short PresentDays { get; set; }

    public short AbsentDays { get; set; }

    public short HalfDays { get; set; }

    public short LeaveDays { get; set; }

    public short HolidayDays { get; set; }

    public short WeekendDays { get; set; }

    public decimal TotalWorkedHours { get; set; }

    public decimal RegularHours { get; set; }

    public decimal OvertimeHours { get; set; }

    public short LateDays { get; set; }

    public short EarlyLeaveDays { get; set; }

    public int TotalLateMinutes { get; set; }

    public int TotalEarlyLeaveMinutes { get; set; }

    public decimal CompliancePercentage { get; set; }

    public bool IsLocked { get; set; }

    public int? LockedBy { get; set; }

    public DateTime? LockedAt { get; set; }

    public bool IsApproved { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }
}
