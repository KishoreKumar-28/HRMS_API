using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeBankInfo
{
    public int BankInfoId { get; set; }

    public int UserId { get; set; }

    public DateTime EffectiveDate { get; set; }

    public string PaymentTransaction { get; set; } = null!;

    public string Ifsccode { get; set; } = null!;

    public string BranchName { get; set; } = null!;

    public string BankAccountName { get; set; } = null!;

    public string BankAccountNo { get; set; } = null!;

    public string AccountName { get; set; } = null!;

    public string AttachmentFilePath { get; set; } = null!;

    public int StatusId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public bool? IsActive { get; set; }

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
