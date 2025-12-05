using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    public class PreofferEmployeeDetailDto
    {
        public long PreofferEmpDetailId { get; set; }

        public int TempUserId { get; set; }

        public DateTime Doj { get; set; }

        public DateTime OfferDate { get; set; }

        public short OfferValidity { get; set; }

        public int BandId { get; set; }
        public string BandName { get; set; }=string.Empty;

        public long GradeId { get; set; }
        public string GradeName { get; set; }=string.Empty;
        public int CostCenterId { get; set; }
        public string CostCenterName { get; set; }=string.Empty;

        public int EmpTypId { get; set; }
        public string EmpTypName { get; set; }=string.Empty;
        public short ProbationPeriod { get; set; }

        public short TranineePeriod { get; set; }

        public DateTime EndDate { get; set; }

        public decimal AnnualCtc { get; set; }

        public decimal Basic { get; set; }

        public decimal HRA { get; set; }

        public decimal Conveyance { get; set; }

        public decimal MedicalAllowance { get; set; }

        public decimal SpecialAllowance { get; set; }

        public decimal ProvidentFund { get; set; }

        public decimal Esi { get; set; }

        public decimal Gratuity { get; set; }

        public decimal PerformanceLinkedPay { get; set; }

        public decimal RetentionPay { get; set; }

        public decimal HealthInsurance { get; set; }

        public decimal GrossSalary { get; set; }

        public string CandidateName { get; set; } = string.Empty;

        public bool HasEsi { get; set; }

        public string? PayFrequency { get; set; }

        public string? SplitMethod { get; set; }
        public decimal MonthlyBasic => Math.Round(Basic / 12);
        public decimal MonthlyHRA => Math.Round(HRA / 12);
        public decimal MonthlyConveyance => Math.Round(Conveyance / 12);
        public decimal MonthlyMedicalAllowance => Math.Round(MedicalAllowance / 12);
        public decimal MonthlySpecialAllowance => Math.Round(SpecialAllowance / 12);
        public decimal EmployerPF { get; set; }
        public decimal EmployerESI { get; set; }
        public int? PreofferStatusId { get; set; }
        public int? PostofferStatusId { get; set; }
        public string? PreofferStatusName { get; set; }
        public string? PostofferStatusName { get; set; }
    }

    public class PreofferEmployeeDetailCreateDto
    {
        public int TempUserId { get; set; }
        public DateTime Doj { get; set; }
        public DateTime OfferDate { get; set; }
        public short OfferValidity { get; set; }
        public int BandId { get; set; }
        public long GradeId { get; set; }
        public int CostCenterId { get; set; }
        public int EmpTypId { get; set; }
        public short ProbationPeriod { get; set; }
        public short TranineePeriod { get; set; }
        public DateTime EndDate { get; set; } = DateTime.MinValue;
        public decimal AnnualCtc { get; set; }
        public decimal PerformanceLinkedPay { get; set; }
        public decimal RetentionPay { get; set; }
        public decimal HealthInsurance { get; set; }
       
        public string? CandidateName { get; set; }
        public bool? HasEsi { get; set; }
        public string? PayFrequency { get; set; }
        public string? SplitMethod { get; set; }
        public int? PreofferStatusId { get; set; }
        public int? PostofferStatusId { get; set; }
        public decimal Basic { get; set; }
        public decimal HRA { get; set; }
        public decimal Conveyance { get; set; }
        public decimal MedicalAllowance { get; set; }
        public decimal SpecialAllowance { get; set; }
        public decimal ProvidentFund { get; set; }
        public decimal Esi { get; set; }
        public decimal Gratuity { get; set; }
        public decimal GrossSalary { get; set; }
    }
    public class PreofferEmployeeDetailUpdateDto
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
        public short ProbationPeriod { get; set; }
        public short TranineePeriod { get; set; }
        public DateTime EndDate { get; set; } = DateTime.MinValue;
        public decimal AnnualCtc { get; set; }
        public decimal PerformanceLinkedPay { get; set; }
        public decimal RetentionPay { get; set; }
        public decimal HealthInsurance { get; set; }
        public string? CandidateName { get; set; }
        public bool? HasEsi { get; set; }
        public string? PayFrequency { get; set; }
        public string? SplitMethod { get; set; }
        public int? PreofferStatusId { get; set; }
        public int? PostofferStatusId { get; set; }
        public decimal Basic { get; set; }
        public decimal HRA { get; set; }
        public decimal Conveyance { get; set; }
        public decimal MedicalAllowance { get; set; }
        public decimal SpecialAllowance { get; set; }
        public decimal ProvidentFund { get; set; }
        public decimal Esi { get; set; }
        public decimal Gratuity { get; set; }
        public decimal GrossSalary { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
    public class PreofferEmployeeDetailAuditDto
    {
        public long PreofferEmpDetailId { get; set; }
        public int TempUserId { get; set; }

        // Core Business Fields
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

        // CTC Components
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

        // Candidate Details
        public string? CandidateName { get; set; }
        public bool? HasEsi { get; set; }
        public string? PayFrequency { get; set; }
        public string? SplitMethod { get; set; }

        // Status
        public int? PreofferStatusId { get; set; }
        public int? PostofferStatusId { get; set; }
        public bool? IsActive { get; set; }

        // Audit Metadata
        public int? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? EditedBy { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }

        // Optional: For Change Tracking
        public object? OldValue { get; set; }
        public object? NewValue { get; set; }
        public string? ChangedField { get; set; }
    }
    public class JoiningInfoDto
    {
        public string CandidateName { get; set; }
        public string Gender { get; set; }
        public string PositionName { get; set; }
        public string MRFNumber { get; set; }
        public DateTime Doj { get; set; }
        public DateTime OfferReleaseDate { get; set; }
    }
    public class JoiningQueryResult
    {
        public string CandidateName { get; set; }
        public string Gender { get; set; }
        public string PositionName { get; set; }
        public string MRFNumber { get; set; }
        public DateTime Doj { get; set; }
        public DateTime OfferDate { get; set; }
    }

    /// <summary>
    /// DTO for listing Pre-Offer/Post-Offer letters with filtering support
    /// </summary>
    public class PreofferLetterListDto
    {
        public int CandidateId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public int TempUserId { get; set; }
        public string TempUserEmployeeCode { get; set; } = string.Empty;
        public int? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string PositionName { get; set; } = string.Empty;
        public DateTime Doj { get; set; }
        public int? PreofferStatusId { get; set; }
        public string? PreofferStatusName { get; set; }
        public int? PostofferStatusId { get; set; }
        public string? PostofferStatusName { get; set; }
        public string? PreOfferUrl { get; set; }
        public string? PostOfferUrl { get; set; }
    }
}
