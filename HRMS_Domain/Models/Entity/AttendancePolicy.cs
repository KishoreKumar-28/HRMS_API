using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendancePolicy
{
    public int PolicyId { get; set; }

    public string PolicyName { get; set; } = null!;

    public string? Description { get; set; }

    public Guid CompanyId { get; set; }

    public short? BranchId { get; set; }

    public decimal StandardWorkingHours { get; set; }

    public decimal MinWorkingHours { get; set; }

    public decimal MaxWorkingHours { get; set; }

    public decimal BreakTime { get; set; }

    public bool IsBreakDeductible { get; set; }

    public short GracePeriodMinutes { get; set; }

    public short MaxLateAllowedMinutes { get; set; }

    public short EarlyGoingAllowedMinutes { get; set; }

    public decimal OvertimeStartsAfter { get; set; }

    public decimal OvertimeMultiplier { get; set; }

    public decimal MaxOvertimeHours { get; set; }

    public decimal WeekendOvertimeMultiplier { get; set; }

    public decimal HolidayOvertimeMultiplier { get; set; }

    public decimal HalfDayThresholdHours { get; set; }

    public bool IsActive { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public bool EnforceLateCheckinStrictly { get; set; }

    public bool EnforceEarlyCheckoutStrictly { get; set; }

    public bool IsLocationRestricted { get; set; }

    public bool IsAutoPresent { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EmployeeAttendancePolicy> EmployeeAttendancePolicies { get; set; } = new List<EmployeeAttendancePolicy>();
}
