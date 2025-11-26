using HRMS_Domain.Models.DTOs.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IPreofferEmployeeDetailService
    {
        ESISalaryBreakupResult CalculateESISalaryBreakup(decimal annualCTC, decimal pfMonthly, decimal performancePay, decimal retentionPay, decimal medicalInsurance);
        SalaryBreakupResult CalculateSalaryBreakup(decimal annualCTC, decimal pfMonthly, decimal performancePay, decimal retentionPay, decimal medicalInsurance);
    }
}
