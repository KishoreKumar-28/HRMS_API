using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

public class AssignShiftDto
{
    [Required]
    public List<int> UserIds { get; set; } = new();

    [Required]
    public short ShiftId { get; set; }

    [Required]
    public DateTime FromDate { get; set; }

    [Required]
    public DateTime ToDate { get; set; }

}

public class AssignShiftExcelDto
{
    [Required(ErrorMessage = "EmployeeCode is required.")]
    [StringLength(50)]
    public string EmployeeCode { get; set; }

    [Required(ErrorMessage = "ShiftName is required.")]
    [StringLength(100)]
    public string ShiftName { get; set; }

    [Required]
    public DateTime FromDate { get; set; }

    [Required]
    public DateTime ToDate { get; set; }
}

public class UploadExcelDto
{
    [Required(ErrorMessage = "Excel file is required.")]
    public IFormFile File { get; set; }
}

public class UpdateAssignShiftDto
{

    [Required]
    public List<int> UserIds { get; set; } = new();

    [Required]
    public short ShiftId { get; set; }
    [Required]
    public DateTime FromDate { get; set; }
    [Required]
    public DateTime ToDate { get; set; }
}

public class AssignShiftResponseDto
{
    public int AssignShiftId { get; set; }
    public int UserId { get; set; }
    public short ShiftId { get; set; }
    //public int EmployeeId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string? ShiftName { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeName { get; set; }
}


public class AssignShiftListResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public IEnumerable<AssignShiftResponseDto> Data { get; set; }
}
public class GetAssignShiftsRequestDto
{
    public int? AssignShiftId { get; set; }
    public string? SearchTerm { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
