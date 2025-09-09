using System;
using System.Collections.Generic;

namespace HRMS_API.Models.Entity;

public partial class LeaveType
{
    public short Leavetypeid { get; set; }

    public string Leavetypename { get; set; } = null!;

    public short Leavelimit { get; set; }

    public bool Isactive { get; set; }

    public int Createdby { get; set; }

    public int? Editedby { get; set; }

    public DateTime Createdat { get; set; }

    public DateTime? Updatedat { get; set; }

    public long? Reasonid { get; set; }
}
