using HRMS_Application.Interfaces.Payroll;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Infrastructure.Interfaces.Payroll;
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

        Task<SalarySlipDto> IPayrollProcessService.GetSalarySlipAsync(int userId, int month, int year)
        {
          return _payrollProcessRepo.GetSalarySlipAsync(userId, month, year);
        }

        Task IPayrollProcessService.RunPayroll(Guid companyId, short branchId, int month, int year, int currentUserId, short? departmentId, CancellationToken ct)
        {
           return _payrollProcessRepo.RunPayroll(companyId, branchId, month, year, currentUserId, departmentId, ct);
        }
    }
}
