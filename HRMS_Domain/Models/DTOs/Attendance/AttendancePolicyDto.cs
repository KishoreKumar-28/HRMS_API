using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record AttendancePolicyDto(
         int PolicyId,
         string PolicyName,
         string? Description,
         decimal StandardWorkingHours,
         decimal MinWorkingHours,
         decimal MaxWorkingHours,
         decimal BreakTime,
         bool IsBreakDeductible,
         short GracePeriodMinutes,
         short MaxLateAllowedMinutes,
         short EarlyGoingAllowedMinutes,
         decimal OvertimeStartsAfter,
         decimal OvertimeMultiplier,
         decimal MaxOvertimeHours,
         decimal WeekendOvertimeMultiplier,
         decimal HolidayOvertimeMultiplier,
         decimal HalfDayThresholdHours,
         bool EnforceLateCheckinStrictly,
         bool EnforceEarlyCheckoutStrictly,
         bool IsLocationRestricted,
         bool IsAutoPresent,
         bool IsActive,
         DateOnly EffectiveFrom,
         DateOnly? EffectiveTo,
         int CreatedBy,
         int? EditedBy,
         DateTime CreatedAt,
         DateTime? EditedAt
     );
    public sealed class AttendancePolicyCreateDto
    {
        public string PolicyName { get; set; } = null!;
        public string? Description { get; set; }
        public decimal StandardWorkingHours { get; set; } = 8.00m;
        public decimal MinWorkingHours { get; set; } = 6.00m;
        public decimal MaxWorkingHours { get; set; } = 12.00m;
        public decimal BreakTime { get; set; } = 1.00m;
        public bool IsBreakDeductible { get; set; } = true;
        public short GracePeriodMinutes { get; set; } = 15;
        public short MaxLateAllowedMinutes { get; set; } = 60;
        public short EarlyGoingAllowedMinutes { get; set; } = 30;
        public decimal OvertimeStartsAfter { get; set; } = 8.00m;
        public decimal OvertimeMultiplier { get; set; } = 1.50m;
        public decimal MaxOvertimeHours { get; set; } = 4.00m;
        public decimal WeekendOvertimeMultiplier { get; set; } = 2.00m;
        public decimal HolidayOvertimeMultiplier { get; set; } = 2.50m;
        public decimal HalfDayThresholdHours { get; set; } = 4.00m;
        public DateOnly EffectiveFrom { get; set; }
        public DateOnly? EffectiveTo { get; set; }
        public bool EnforceLateCheckinStrictly { get; set; }
        public bool EnforceEarlyCheckoutStrictly { get; set; }
        public bool IsLocationRestricted { get; set; }
        public bool IsAutoPresent { get; set; }

    }
    public sealed class AttendancePolicyUpdateDto
    {
        public string PolicyName { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateOnly EffectiveFrom { get; set; }
        public DateOnly? EffectiveTo { get; set; }
    }
    public sealed record EmployeeAttendancePolicyDto(
       int MappingId,
       int UserId,
       string EmployeeCode,
       string EmployeeName,
       int PolicyId,
       string PolicyName,
       DateOnly EffectiveFrom,
       DateOnly? EffectiveTo,
       bool IsActive,
       int CreatedBy,
       int? EditedBy,
       DateTime CreatedAt,
       DateTime? EditedAt
   );
    public sealed class EmployeeAttendancePolicyCreateDto
    {
        public List<int> UserIds { get; set; } = new();
        public int PolicyId { get; set; }
        public DateOnly EffectiveFrom { get; set; }
        public DateOnly? EffectiveTo { get; set; }
    }
    public sealed class EmployeeAttendancePolicyUpdateDto
    {
        public int PolicyId { get; set; }
        public DateOnly EffectiveFrom { get; set; }
        public DateOnly? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
    }
    public record PolicyConfigDto(
    decimal MinWorkingHours,
    int MaxLateAllowedMinutes,
    int EarlyGoingAllowedMinutes,
    int GracePeriodMinutes,
    bool EnforceLateCheckinStrictly,
    bool EnforceEarlyCheckoutStrictly,
    bool IsLocationRestricted,
    bool IsAutoPresent,
    decimal HalfDayThresholdHours
);

}
