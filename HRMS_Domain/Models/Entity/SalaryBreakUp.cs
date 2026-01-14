using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class SalaryBreakUp
{
    public long SalaryBreakUpId { get; set; }

    public int UserId { get; set; }

    public int? TempUserId { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public string? AnnualCtc { get; set; }

    public string? Basic { get; set; }

    public string? Hra { get; set; }

    public string? Conveyance { get; set; }

    public string? MedicalAllowance { get; set; }

    public string? SpecialAllowance { get; set; }

    public string? ProvidentFund { get; set; }

    public string? Esi { get; set; }

    public string? ProvidentFundEmployee { get; set; }

    public string? Esiemployee { get; set; }

    public string? Gratuity { get; set; }

    public string? PerformanceLinkedPay { get; set; }

    public string? RetentionPay { get; set; }

    public string? HealthInsurance { get; set; }

    public string? GrossSalary { get; set; }

    public string? FinancialYear { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public bool? IsActive { get; set; }

    public short FinancialYearStartMonth { get; set; }

    public short EffectiveFromMonth { get; set; }

    public int EffectiveFromYear { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual TempUser? TempUser { get; set; }

    public virtual User User { get; set; } = null!;
}
