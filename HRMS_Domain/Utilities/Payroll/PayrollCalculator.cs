using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.DTOs.StatutoryReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Payroll
{
    public class PayrollCalculator
    {
        public PayrollCalculationResult Calculate(
            SalaryBreakupDto salary,
            EmployeeStatutoryDetail stat, decimal? professionalTax=null, decimal? incomeTax=null)
        {
            int totalDays = (int)stat.TotalDays;
            decimal payDays = stat.NumberOfDaysToPaid;
            decimal lopDays = stat.TotalLOP;

            // ---------------- Monthly Components ----------------
            decimal basicMonthly = Round(ToDecimal(salary.Basic) / 12);
            decimal hraMonthly = Round(ToDecimal(salary.Hra) / 12);
            decimal convMonthly = Round(ToDecimal(salary.Conveyance) / 12);
            decimal medicalMonthly = Round(ToDecimal(salary.MedicalAllowance) / 12);
            decimal specialMonthly = Round(ToDecimal(salary.SpecialAllowance) / 12);

            decimal monthlyGross =
                basicMonthly + hraMonthly + convMonthly + medicalMonthly + specialMonthly;

            // ---------------- Earned After LOP ----------------
            decimal earnedGross = Round((monthlyGross / totalDays) * payDays);

            decimal earnedBasic = Round((basicMonthly / totalDays) * payDays);

            // ---------------- Deductions ----------------
            //decimal pf = Round(earnedBasic * 0.12m);
            decimal pf= Round(ToDecimal(salary.ProvidentFund) / 12);
            decimal employeePF = 0;
            if (Convert.ToDecimal(salary.ProvidentFundEmployee) > 0)
            {
                employeePF = Round(ToDecimal(salary.ProvidentFundEmployee) / 12);
            }
            decimal esi = earnedGross <= 21000
                ? Round(earnedGross * 0.0075m)
                : 0;

            //decimal pt = earnedGross > 15000 ? 200 : 0; // TEMP slab
            if(professionalTax==null)
                professionalTax=0;
            decimal pt = (decimal)professionalTax;
            decimal it = (decimal)incomeTax;
            // ---------------- Result ----------------
            var result = new PayrollCalculationResult
            {
                UserId = salary.UserId,
                Gross = earnedGross,
                PayDays = payDays,
                LOPDays = lopDays,
                TotalDays = totalDays,

            };

            // ---------------- Earnings ----------------
            result.Earnings.Add(new PayrollComponent { Code = "BASIC", Name = "Basic", Amount = earnedBasic });
            result.Earnings.Add(new PayrollComponent { Code = "HRA", Name = "House Rent Allowance", Amount = hraMonthly });
            result.Earnings.Add(new PayrollComponent { Code = "CONV", Name = "Conveyance", Amount = convMonthly });
            result.Earnings.Add(new PayrollComponent { Code = "MED", Name = "Medical Allowance", Amount = medicalMonthly });
            result.Earnings.Add(new PayrollComponent { Code = "SPL", Name = "Special Allowance", Amount = specialMonthly });

            // ---------------- Deductions ----------------
            result.Deductions.Add(new PayrollComponent { Code = "PF", Name = "Provident Fund", Amount = pf });
            result.Deductions.Add(new PayrollComponent { Code = "EPF", Name = "Employee Provident Fund", Amount = employeePF });
            result.Deductions.Add(new PayrollComponent { Code = "ESI", Name = "ESI", Amount = esi });
            result.Deductions.Add(new PayrollComponent { Code = "PT", Name = "Professional Tax", Amount = pt });
            result.Deductions.Add(new PayrollComponent { Code = "IT", Name = "Income Tax", Amount = it });

            result.TotalEarnings = result.Earnings.Sum(x => x.Amount);
            result.TotalDeductions = result.Deductions.Sum(x => x.Amount);
            result.NetPay = Round(result.Gross - result.TotalDeductions);

            return result;
        }

        private static decimal Round(decimal value)
            => Math.Round(value, 2, MidpointRounding.AwayFromZero);

        private static decimal ToDecimal(string? v)
            => string.IsNullOrWhiteSpace(v) ? 0 : Convert.ToDecimal(v);
    }


}
