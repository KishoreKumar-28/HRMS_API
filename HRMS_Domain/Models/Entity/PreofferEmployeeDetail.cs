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

    public decimal? AnnualCtc { get; set; }

    public decimal? Basic { get; set; }

    public decimal? Hra { get; set; }

    public decimal? Conveyance { get; set; }

    public decimal? MedicalAllowance { get; set; }

    public decimal? SpecialAllowance { get; set; }

    public decimal? ProvidentFund { get; set; }

    public decimal? Esi { get; set; }

    public decimal? Gratuity { get; set; }

    public decimal? PerformanceLinkedPay { get; set; }

    public decimal? RetentionPay { get; set; }

    public decimal? HealthInsurance { get; set; }

    public decimal? GrossSalary { get; set; }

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
