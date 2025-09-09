using System;
using System.Collections.Generic;

namespace HRMS_API.Models.Entity;

public partial class LeaveTransaction
{
    public long Leavetransactionid { get; set; }

    public int Userid { get; set; }

    public short Leavetypeid { get; set; }

    public DateOnly Fromdate { get; set; }

    public DateOnly Todate { get; set; }

    public short Numberofdays { get; set; }

    public string Leavereason { get; set; } = null!;

    public string? Leavedetail { get; set; }

    public bool Isapproved { get; set; }

    public int? Approvedby { get; set; }

    public bool Isactive { get; set; }

    public int Createdby { get; set; }

    public int? Editedby { get; set; }

    public DateTime Createdat { get; set; }

    public DateTime? Updatedat { get; set; }

    public long? Reasonid { get; set; }
}
