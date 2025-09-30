using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class TempWhatsNew
{
    public string? Section { get; set; }

    public int? Userid { get; set; }

    public string? Username { get; set; }

    public string? Profileimage { get; set; }

    public string? Designation { get; set; }

    public DateOnly? Eventdata { get; set; }

    public string? ExtraInfo { get; set; }
}
