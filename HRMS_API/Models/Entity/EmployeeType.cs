using System;
using System.Collections.Generic;

namespace HRMS_API.Models.Entity;

public partial class EmployeeType
{
    public short Emptypeid { get; set; }

    public string Emptypename { get; set; } = null!;

    public bool Isactive { get; set; }

    public int Createdby { get; set; }

    public int? Editedby { get; set; }

    public DateTime Createdat { get; set; }

    public DateTime? Updatedat { get; set; }

    public long? Reasonid { get; set; }
}
