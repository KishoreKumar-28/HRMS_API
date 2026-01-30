using System;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record LeaveBalanceReportDto(
        int UserId,
        string WorkforceId,
        string WorkforceName,
        DateOnly? DateOfJoin,
        string HubLocation,
        string Grade,
        string SubFunction,
        string Designation,
        string LeaveType,
        decimal Opening,
        decimal LeaveAvailed,
        decimal Closing
    );
}
