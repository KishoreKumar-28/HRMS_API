using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VPunchAnalysis
{
    public DateOnly? PunchDate { get; set; }

    public string? UserName { get; set; }

    public string? EmployeeCode { get; set; }

    public string? PunchTypeName { get; set; }

    public string? PunchModeName { get; set; }

    public string? DeviceTypeName { get; set; }

    public DateTime? PunchDateTime { get; set; }

    public bool? IsValidPunch { get; set; }

    public string? LocationName { get; set; }

    public bool? IsLocationValid { get; set; }
}
