using DocumentFormat.OpenXml.Office2016.Drawing.Command;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Payslip
{
    public class CreateSalaryBreakUpIn
    {
        public int UserId { get; set; }
        public int? TempUserId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public decimal AnnualCtc { get; set; }
        public decimal pfMonthly { get; set; }
        public decimal esiMonthly { get; set; }
        public decimal pfEmployeeMonthly { get; set; }
        public decimal esiEmployeeMonthly { get; set; }
        public decimal RetentionPay { get; set; }
        public decimal PerformanceLinkedPay { get; set; }
        public decimal HealthInsurance { get; set; }
        public short FinancialYearStartMonth { get; set; }   // 1–12
        public short EffectiveFromMonth { get; set; }        // 1–12
        public int EffectiveFromYear { get; set; }
        public bool IsEsiApplicable { get; set; }=false;

    }

    public class CreateSalaryBreakBulkInDto
    {
        public IFormFile? file { get; set; }
        public short FinancialYearStartMonth { get; set; }
        public short EffectiveFromMonth { get; set; }
        public int EffectiveFromYear { get; set; }
    }

    public class SalaryBreakUpBulkExcelUploadDto
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }
        public string AnnualCTC { get; set; }
        public string PFMonthly { get; set; }
        public string ESIMonthly { get; set; }
        public string EmployeePFMonthly { get; set; }
        public string EmployeeESIMonthly { get; set; }
        public string RetentionPay { get; set; }
        public string PerformanceLinkedPay { get; set; }
        public string HealthInsurance { get; set; }
        public bool IsEsiApplicable { get; set; }
    }
    public class BulkUploadResultDto
    {
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> Errors { get; set; } = new();
    }
    public class CreateSalaryBreakUpDto
    {
        public int UserId { get; set; }
        public int? TempUserId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;

        public string? AnnualCtc { get; set; }
        public string? Basic { get; set; }
        public string? Hra { get; set; }
        public string? Conveyance { get; set; }
        public string? MedicalAllowance { get; set; }
        public string? SpecialAllowance { get; set; }
        public string? ProvidentFund { get; set; }
        public string? Esi { get; set; }
        public string? ProvidentFundEmployee { get; set; }
        public string? EsiEmployee { get; set; }
        public string? Gratuity { get; set; }
        public string? PerformanceLinkedPay { get; set; }
        public string? RetentionPay { get; set; }
        public string? HealthInsurance { get; set; }
        public string? GrossSalary { get; set; }

        // Payroll time model
        public short FinancialYearStartMonth { get; set; }   // 1–12
        public short EffectiveFromMonth { get; set; }        // 1–12
        public int EffectiveFromYear { get; set; }
    }

    public record SalaryBreakUpRequest(
             int? Page = 1,
             int? PageSize = 20,
             short? DepartmentId = null,
             List<int>? UserId = null          
         );

    public class SalaryBreakupDto
    {
        public long SalaryBreakUpId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";

        public string CompanyName { get; set; } = "";
        public string BranchName { get; set; } = "";
        public int BranchId { get; set; }
        public string DepartmentName { get; set; } = "";
        public int DepartmentId { get; set; }
        public string? AnnualCtc { get; set; }
        public string? Basic { get; set; }
        public string? Hra { get; set; }
        public string? Conveyance { get; set; }
        public string? MedicalAllowance { get; set; }
        public string? SpecialAllowance { get; set; }
        public string? ProvidentFund { get; set; }
        public string? Esi { get; set; }
        public string? Gratuity { get; set; }
        public string? GrossSalary { get; set; }
        public short EffectiveFromMonth { get; set; }
        public int EffectiveFromYear { get; set; }

        public string? ProvidentFundEmployee { get; set; }
    }

}
