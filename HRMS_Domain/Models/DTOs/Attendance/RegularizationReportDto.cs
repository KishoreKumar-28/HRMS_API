using System;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record RegularizationReportDto(
        string WorkforceId,
        string WorkforceName,
        DateOnly? DateOfBirth,
        string HubLocation,
        string Grade,
        string SubFunction,
        string Designation,
        int PendingWithEmployeeCount,
        int PendingWithAppraiserCount,
        int ApprovedCount,
        int RejectedCount
    );
}
