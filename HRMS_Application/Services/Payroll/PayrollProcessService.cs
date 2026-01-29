using HRMS_Application.Interfaces.Payroll;
using HRMS_Domain.Models.DTOs.Payroll;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Infrastructure.Interfaces.Payroll;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Payroll
{
    public class PayrollProcessService:IPayrollProcessService
    {
        private readonly IPayrollProcessRepo _payrollProcessRepo;
        public PayrollProcessService(IPayrollProcessRepo payrollProcessRepo) 
        {
            _payrollProcessRepo=payrollProcessRepo;
        }

        public async Task<SalarySlipDto> GetSalarySlipAsync(int userId, int month, int year)
        {
          return await _payrollProcessRepo.GetSalarySlipAsync(userId, month, year);
        }

        public async Task RunPayroll(Guid companyId, short branchId, int month, int year, int currentUserId, short? departmentId, decimal? professionalTax, CancellationToken ct)
        {
            await _payrollProcessRepo.RunPayroll(companyId, branchId, month, year, currentUserId, departmentId, professionalTax, ct);
        }

        public async Task<List<PayrollMonthDto>> GetPayrollMonthsAsync(int userId, int year, CancellationToken ct =default)
        {
            List<PayrollMonthDto> payrollMonths = new List<PayrollMonthDto>();
            var result= await _payrollProcessRepo.GetPayrollMonthList(userId, year,ct);
            foreach(var item in result)
            {
                payrollMonths.Add(new PayrollMonthDto
                {
                    Month = item.Month,
                    MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(item.Month),
                    Year = item.Year,
                    Status = item.Status,
                    InitiatedDate = item.CreatedAt
                });
            }
            return payrollMonths;
        }
        public async Task<List<PayrollFinalizedMonthDto>> GetPayrollFinalizedMonthsAsync(int userId, int year, CancellationToken ct = default)
        {
            List<PayrollFinalizedMonthDto> payrollMonths = new List<PayrollFinalizedMonthDto>();
            var result = await _payrollProcessRepo.GetPayrollFinalizedMonthList(userId, year, ct);
            foreach (var item in result)
            {
                payrollMonths.Add(new PayrollFinalizedMonthDto
                {
                    Month = item.Month,
                    MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(item.Month),
                    Year = item.Year
                });
            }
            return payrollMonths;
        }
    }
}
