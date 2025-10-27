using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Interviewmode
{
    public int Interviewmodeid { get; set; }

    public string Interviewmodename { get; set; } = null!;

    public int Createdby { get; set; }

    public int? Editedby { get; set; }

    public DateTime Createdat { get; set; }

    public DateTime? Editedat { get; set; }

    public bool Isactive { get; set; }

    public int? Reasonid { get; set; }
}
