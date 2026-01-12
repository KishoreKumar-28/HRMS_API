using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PreofferEmployeeDetail
{
    public long PreofferEmpDetailId { get; set; }

    public int TempUserId { get; set; }

    public DateTime Doj { get; set; }

    public DateTime OfferDate { get; set; }

    public short OfferValidity { get; set; }

    public int BandId { get; set; }

    public long GradeId { get; set; }

    public int CostCenterId { get; set; }

    public int EmpTypId { get; set; }

    public short? ProbationPeriod { get; set; }

    public short? TranineePeriod { get; set; }

    public DateTime? EndDate { get; set; }

    public string? AnnualCtc { get; set; }

    public string? Basic { get; set; }

    public string? Hra { get; set; }

    public string? Conveyance { get; set; }

    public string? MedicalAllowance { get; set; }

    public string? SpecialAllowance { get; set; }

    public string? ProvidentFund { get; set; }

    public string? Esi { get; set; }

    public string? Gratuity { get; set; }

    public string? PerformanceLinkedPay { get; set; }

    public string? RetentionPay { get; set; }

    public string? HealthInsurance { get; set; }

    public string? GrossSalary { get; set; }

    public string? CandidateName { get; set; }

    public bool? HasEsi { get; set; }

    public string? PayFrequency { get; set; }

    public string? SplitMethod { get; set; }

    public int? PreofferStatusId { get; set; }

    public int? PostofferStatusId { get; set; }

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public string? PreOfferUrl { get; set; }

    public string? PostOfferUrl { get; set; }

    public virtual EmployeeGrade Grade { get; set; } = null!;

    public virtual TempUser TempUser { get; set; } = null!;
}
