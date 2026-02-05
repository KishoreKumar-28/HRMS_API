using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Payroll
{
    public class PayrollMonthDto
    {
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime InitiatedDate { get; set; }
    }
    public class PayrollFinalizedMonthDto
    {
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int Year { get; set; }
    }

    public class  PayrollRunInDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal? ProfessionalTax { get; set; }
        public IFormFile? File { get; set; }
    }
    public class  IncomeTaxDeductionMonthDto
    {
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? Email { get; set; }
        public decimal? TaxDeductionAmount { get; set; }
    }
}
