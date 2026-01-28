using HRMS_Domain.Models.DTOs.Payroll;
using HRMS_Domain.Models.DTOs.Payslip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Payroll
{
    public interface IPayrollProcessService
    {
        Task RunPayroll(Guid companyId, short branchId, int month, int year, int currentUserId, short? departmentId = 0, decimal? professionalTax = null, CancellationToken ct = default);
        Task<SalarySlipDto> GetSalarySlipAsync(int userId, int month, int year);
        Task<List<PayrollMonthDto>> GetPayrollMonthsAsync(int userId,int year, CancellationToken ct = default);
        Task<List<PayrollFinalizedMonthDto>> GetPayrollFinalizedMonthsAsync(int userId,int year, CancellationToken ct = default);
    }
}
