using System;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record UserReportDetailDto(
        int UserId,
        string EmployeeCode,
        string UserName,
        DateOnly? DateOfBirth,
        DateOnly? DateOfJoining,
        string Grade,
        string BranchName,
        string SubFunction,
        string DesignationName,
        string DepartmentName
    );
}
