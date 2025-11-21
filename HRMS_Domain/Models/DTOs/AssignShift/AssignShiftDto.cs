using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

public class AssignShiftDto
{
    [Required]
    public List<int> UserIds { get; set; } = new();

    [Required]
    public short ShiftId { get; set; }

    [Required]
    public List<DateOnly> ShiftDates { get; set; } = new();  
}


public class AssignShiftExcelDto
{
    [Required(ErrorMessage = "EmployeeCode is required.")]
    [StringLength(50)]
    public string? EmployeeCode { get; set; }

    [Required(ErrorMessage = "ShiftName is required.")]
    [StringLength(100)]
    public string? ShiftName { get; set; }

    [Required]
    public List<DateOnly> ShiftDates { get; set; } = new(); 
}


public class UploadExcelDto
{
    [Required(ErrorMessage = "Excel file is required.")]
    public IFormFile? File { get; set; }
}

public class UpdateAssignShiftDto
{
    [Required]
    public List<int> UserIds { get; set; } = new();

    [Required]
    public short ShiftId { get; set; }

    [Required]
    public List<DateOnly> ShiftDates { get; set; } = new(); 
}


//public class AssignShiftResponseDto
//{
//    public int AssignShiftId { get; set; }
//    public int UserId { get; set; }
//    public short ShiftId { get; set; }
//    public DateOnly ShiftDate { get; set; }
//    public string? ShiftName { get; set; }
//    public string? EmployeeCode { get; set; }
//    public string? EmployeeName { get; set; }
//    public decimal? StartTime { get; set; }
//    public decimal? EndTime { get; set; }
//}
public class AssignShiftResponseDto
{
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    //public short ShiftId { get; set; }
    public int? AssignedShiftCount { get; set; }

    public List<AssignShiftDetailsDto> Shifts { get; set; } = new();
}

public class AssignShiftDetailsDto
{
    public DateOnly ShiftDate { get; set; }
    public string Day => ShiftDate.DayOfWeek.ToString();
    public short ShiftId { get; set; }
    public string ShiftName { get; set; } = string.Empty;
    public TimeOnly? ShiftStart { get; set; }
    public TimeOnly? ShiftEnd { get; set; }
}


public class AssignShiftListResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public IEnumerable<AssignShiftResponseDto> Data { get; set; }
}

public class GetAssignShiftsRequestDto
{
    public int? AssignShiftId { get; set; }
    public string? SearchTerm { get; set; }
    public List<DateOnly>? ShiftDates { get; set; } 
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ReportingUserDto
{
    public int UserId { get; set; }
    public string? EmployeeCode { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
}
public class ShiftAssignmentResultDto
{
    public int AssignedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> SkippedDetails { get; set; } = new();
    public List<DateOnly> AssignedDates { get; set; } = new();  
}

// Supporting DTOs
public class UserBasicInfoDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
}

public class UserCompanyBranchDto
{
    public int UserId { get; set; }
    public Guid CompanyId { get; set; }
    public short? BranchId { get; set; }
}
public class ExistingShiftDto
{
    public int UserId { get; set; }
    public DateOnly ShiftDate { get; set; }
}
public class AuditAssignShiftDto
{
    public int UserId { get; set; }
    public string? TableName { get; set; }
    public short ShiftId { get; set; }
    public string ShiftName { get; set; } = string.Empty;
    public DateOnly ShiftDate { get; set; }
    public string Action { get; set; } = string.Empty; 
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
