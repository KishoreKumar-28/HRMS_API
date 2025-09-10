using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Membership
{
    public int Membershipid { get; set; }

    public bool? Ismember { get; set; }

    public string? Name { get; set; }

    public string? Membershipno { get; set; }

    public string? Category { get; set; }

    public string? Subcategory { get; set; }

    public bool? Status { get; set; }

    public DateTime? Membershipfrom { get; set; }

    public int? Membershiptenureyears { get; set; }

    public int? Membershiptenuremonths { get; set; }

    public string? Notes { get; set; }

    public DateTime? Createdat { get; set; }

    public DateTime? Editedat { get; set; }

    public int? Createdby { get; set; }

    public int? Editedby { get; set; }

    public long? Reasonid { get; set; }

    public int? Userid { get; set; }

    public bool? Isactive { get; set; }
}
