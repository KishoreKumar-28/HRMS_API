using DocumentFormat.OpenXml.Math;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.UserOnboarding
{
    public class SalaryCalculation
    {
        public SalaryCalculation() { }
        public SalaryBreakupResult CalculateSalaryBreakup(
    decimal annualCTC,
    decimal pfMonthly,
    decimal performancePay,
    decimal retentionPay,
    decimal medicalInsurance)
        {
            var pfAnnual = pfMonthly * 12;

            // Reduce deductible items
            var salaryPool = annualCTC - (pfAnnual + performancePay + retentionPay + medicalInsurance);

            // Breakup distribution logic (example ratios based on standard HR method)
            var basic = salaryPool * 0.40m;            // 40%
            var hra = basic * 0.60m;                   // 60% of basic
            var conveyance = 19200m;                   // Fixed yearly
            var medicalAllowance = 15000m;             // Fixed yearly
            decimal gratuity = Math.Round(basic * 0.05m, 2);
            var reduction = (basic + hra + conveyance + medicalAllowance+ gratuity+1800);
            decimal specialAllowance = 0;
            if (reduction > salaryPool)
                specialAllowance = 0;
            else
                specialAllowance = salaryPool - (basic + hra + conveyance + medicalAllowance + gratuity + 1800);

            return new SalaryBreakupResult
            {
                AnnualCTC = annualCTC,
                CTCForSalary = salaryPool,
                PFEmployerAnnual = pfAnnual,
                PerformanceLinkedPay = performancePay,
                RetentionPay = retentionPay,
                MedicalInsuranceAmount = medicalInsurance,

                Basic = Math.Round(basic),
                HRA = Math.Round(hra),
                Conveyance = conveyance,
                MedicalAllowance = medicalAllowance,
                SpecialAllowance = Math.Round(specialAllowance),
                Gratuity = gratuity
            };
        }

        public ESISalaryBreakupResult CalculateESISalaryMonthlyBreakup(
       decimal annualCTC,
       decimal pfMonthly,
       decimal performancePay,
       decimal retentionPay,
       decimal medicalInsurance)
        {
            // Annual deduction components
            decimal annualPF = pfMonthly * 12;
            decimal annualInsurance = medicalInsurance;

            // Calculative CTC
            decimal calculativeCTC = annualCTC - (annualPF + performancePay + retentionPay + annualInsurance);

            // Fixed components
            decimal conveyanceMonthly = 1600m;
            decimal medicalMonthly = 1250m;

            var conveyance = 19200m;                   // Fixed yearly
            var medicalAllowance = 15000m;             // Fixed yearly

            // Basic 40% of calculative CTC
            decimal basicAnnual = calculativeCTC * 0.40m;
            decimal monthlyBasic = Math.Round(basicAnnual / 12, 2);

            // HRA 60% of basic
            decimal hraAnnual = basicAnnual * 0.60m;
            decimal monthlyHRA = Math.Round(hraAnnual / 12, 2);

            // Gratuity = 4.81% of basic annual
            decimal gratuity = Math.Round(basicAnnual * 0.05m, 2);

            // Monthly Gross Calculation (placeholder before ESI & Special Allowance)
            decimal grossWithoutSpecial = monthlyBasic + monthlyHRA + conveyanceMonthly + medicalMonthly;

            // ESI Employer = 3.25% of monthly gross
            decimal employerESI = Math.Round(grossWithoutSpecial * 0.0325m, 2);
           // decimal specialAllowanceAnnual = calculativeCTC - (basicAnnual + hraAnnual+(conveyanceMonthly * 12) +(medicalMonthly * 12));

            var reduction = (basicAnnual + hraAnnual + conveyance + medicalAllowance + gratuity + 1800);
            decimal specialAllowanceAnnual = 0;
            if (reduction > calculativeCTC)
                specialAllowanceAnnual = 0;
            else
                specialAllowanceAnnual = calculativeCTC - reduction;


            // Remaining goes to Special Allowance to ensure total annual matches calculative CTC
            decimal monthlySpecialAllowance =
                Math.Round((specialAllowanceAnnual / 12), 2);

            decimal monthlyGross = grossWithoutSpecial + monthlySpecialAllowance + employerESI;
            decimal annualGross = Math.Round(monthlyGross * 12, 2);

            return new ESISalaryBreakupResult
            {
                AnnualCTC = annualCTC,
                CTCForSalary = calculativeCTC,
                PFEmployerAnnual = annualPF,
                PerformanceLinkedPay = performancePay,
                RetentionPay = retentionPay,
                MedicalInsuranceAmount = medicalInsurance,

                Basic = basicAnnual,
                HRA = hraAnnual,
                Conveyance = conveyance,
                MedicalAllowance = medicalAllowance,
                SpecialAllowance = specialAllowanceAnnual,
                EmployerPF = pfMonthly,
                EmployerESI = employerESI,
                Gratuity = gratuity,
                
            };
        }


    }
}
