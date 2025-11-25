using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    public class SalaryBreakupResult
    {
        public decimal AnnualCTC { get; set; }
        public decimal CTCForSalary { get; set; }
        public decimal PFEmployerAnnual { get; set; }
        public decimal PerformanceLinkedPay { get; set; }
        public decimal RetentionPay { get; set; }
        public decimal MedicalInsuranceAmount { get; set; }

        public decimal Basic { get; set; }
        public decimal HRA { get; set; }
        public decimal Conveyance { get; set; }
        public decimal MedicalAllowance { get; set; }
        public decimal SpecialAllowance { get; set; }
        public decimal Gratuity { get; set; }
        public decimal MonthlyBasic => Math.Round(Basic / 12);
        public decimal MonthlyHRA => Math.Round(HRA / 12);
        public decimal MonthlyConveyance => Math.Round(Conveyance / 12);
        public decimal MonthlyMedicalAllowance => Math.Round(MedicalAllowance / 12);
        public decimal MonthlySpecialAllowance => Math.Round(SpecialAllowance / 12);
    }

    //public class SalaryBreakupWithESIResult
    //{
    //    public decimal MonthlyBasic { get; set; }
    //    public decimal MonthlyHRA { get; set; }
    //    public decimal MonthlyConveyance { get; set; }
    //    public decimal MonthlyMedical { get; set; }
    //    public decimal MonthlySpecialAllowance { get; set; }
    //    public decimal EmployerPF { get; set; }
    //    public decimal EmployerESI { get; set; }
    //    public decimal Gratuity { get; set; }
    //    public decimal Insurance { get; set; }
    //    public decimal MonthlyGross { get; set; }
    //    public decimal AnnualGross { get; set; }
    //    public decimal AnnualCTC { get; set; }
    //}
    public class ESISalaryBreakupResult
    {
        public decimal AnnualCTC { get; set; }
        public decimal CTCForSalary { get; set; }
        public decimal PFEmployerAnnual { get; set; }
        public decimal PerformanceLinkedPay { get; set; }
        public decimal RetentionPay { get; set; }
        public decimal MedicalInsuranceAmount { get; set; }

        public decimal Basic { get; set; }
        public decimal HRA { get; set; }
        public decimal Conveyance { get; set; }
        public decimal MedicalAllowance { get; set; }
        public decimal SpecialAllowance { get; set; }
        public decimal Gratuity { get; set; }
        public decimal MonthlyBasic => Math.Round(Basic / 12);
        public decimal MonthlyHRA => Math.Round(HRA / 12);
        public decimal MonthlyConveyance => Math.Round(Conveyance / 12);
        public decimal MonthlyMedicalAllowance => Math.Round(MedicalAllowance / 12);
        public decimal MonthlySpecialAllowance => Math.Round(SpecialAllowance / 12);
        public decimal EmployerPF { get; set; }
        public decimal EmployerESI { get; set; }
    }

}
