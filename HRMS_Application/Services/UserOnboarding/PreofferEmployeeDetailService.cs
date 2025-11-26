using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.UserOnboarding;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserOnboarding
{
    public class PreofferEmployeeDetailService:IPreofferEmployeeDetailService
    {
        private readonly IPreofferEmployeeDetail _preofferEmployeeDetail;
        public PreofferEmployeeDetailService(IPreofferEmployeeDetail preofferEmployeeDetail)
        {
          _preofferEmployeeDetail = preofferEmployeeDetail;
        }

        public SalaryBreakupResult CalculateSalaryBreakup(
    decimal annualCTC,
    decimal pfMonthly,
    decimal performancePay,
    decimal retentionPay,
    decimal medicalInsurance)
        {
            SalaryCalculation salaryCalculation = new SalaryCalculation();
            return salaryCalculation.CalculateSalaryBreakup(annualCTC, pfMonthly, performancePay, retentionPay, medicalInsurance);
        }

        public ESISalaryBreakupResult CalculateESISalaryBreakup(
      decimal annualCTC,
      decimal pfMonthly,
      decimal performancePay,
      decimal retentionPay,
      decimal medicalInsurance)
        {
            SalaryCalculation salaryCalculation = new SalaryCalculation();
            return salaryCalculation.CalculateESISalaryMonthlyBreakup(annualCTC, pfMonthly, performancePay, retentionPay, medicalInsurance);
        }
    }
}
