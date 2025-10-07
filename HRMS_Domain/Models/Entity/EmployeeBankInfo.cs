using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeBankInfo
{
    public int BankInfoId { get; set; }

    public int UserId { get; set; }

    public DateTime EffectiveDate { get; set; }

    public string PaymentTransaction { get; set; } = null!;
    [Required]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "IFSC Code must be exactly 11 characters.")]
    [RegularExpression("^[A-Za-z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC Code format.")]
    public string Ifsccode { get; set; } = null!;

    public string BranchName { get; set; } = null!;

    public string BankAccountName { get; set; } = null!;

    public string BankAccountNo { get; set; } = null!;
    [Required]
    [StringLength(16, MinimumLength = 16, ErrorMessage = "Bank Account Number must be exactly 16 digits.")]
    [RegularExpression("^[0-9]{16}$", ErrorMessage = "Bank Account Number must contain only digits.")]
    public string AccountName { get; set; } = null!;

    public string AttachmentFilePath { get; set; } = null!;

    public int StatusId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public bool? IsActive { get; set; }

    public long? ReasonId { get; set; }

    public string? AttachmentFilePathName { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
