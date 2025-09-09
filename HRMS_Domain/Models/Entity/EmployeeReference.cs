using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeReference
{
    public int ReferenceId { get; set; }

    public int UserId { get; set; }

    public string ReferrerName { get; set; } = null!;

    public string CompanyCollegeName { get; set; } = null!;

    public string Designation { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string PhoneNo { get; set; } = null!;

    public int StatusId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public long? ReasonId { get; set; }
    [JsonIgnore]
    public virtual User CreatedByNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual User? EditedByNavigation { get; set; }
    [JsonIgnore]
    public virtual Status Status { get; set; } = null!;
    [JsonIgnore]
    public virtual User User { get; set; } = null!;
}
