using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Payslip
{
    public class PayrollCalculationResult
    {
        public int UserId { get; set; }
        public decimal Gross { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }
        public decimal PayDays { get; set; }
        public decimal LOPDays { get; set; }
        public decimal TotalDays { get; set; }
        public decimal MonthlyBasic { get; set; }
        public List<PayrollComponent> Earnings { get; set; } = new();
        public List<PayrollComponent> Deductions { get; set; } = new();
    }
    public class PayrollComponent
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Amount { get; set; }
    }
    public class SalarySlipDto
    {
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string MonthYear { get; set; }
        public string Designation { get; set; }
        public string Grade { get; set; }
        public string DOJ { get; set; }
        public string DOB { get; set; }
        public decimal Gross { get; set; }
        public decimal NetPay { get; set; }
        public decimal PayDays { get; set; }
        public decimal LOPDays { get; set; }
        public decimal TotalDays { get; set; }
        public decimal MonthlyBasic { get; set; }   
        public decimal MonthlyHRA { get; set; }
        public decimal MonthlyConveyance { get; set; }
        public decimal MonthlyMedicalAllowance { get; set; }
        public decimal MonthlySpecialAllowance { get; set; }
       
        public string BankAccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string BankName { get; set; }
        public string PFNo { get; set; }
        public string ESINo { get; set; }
        public string UAN { get; set; }
        public List<PayrollComponent> CTCMonth { get; set; }
        public List<PayrollComponent> Earnings { get; set; }
        public List<PayrollComponent> Deductions { get; set; }
    }
}
