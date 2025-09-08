using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ExceptionLog
{
    public long Id { get; set; }

    public string? Message { get; set; }

    public string? Source { get; set; }

    public string? StackTrace { get; set; }

    public DateTime? CreatedAt { get; set; }
}
