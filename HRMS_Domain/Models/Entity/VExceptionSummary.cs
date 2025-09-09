using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VExceptionSummary
{
    public DateOnly? AttendanceDate { get; set; }

    public string? UserName { get; set; }

    public string? EmployeeCode { get; set; }

    public string? ExceptionTypeName { get; set; }

    public string? Severity { get; set; }

    public string? Status { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }
}
