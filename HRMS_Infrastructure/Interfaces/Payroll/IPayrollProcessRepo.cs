using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.DTOs.StatutoryReport;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Payroll
{
    public interface IPayrollProcessRepo
    {
        Task RunPayroll(Guid companyId, short branchId, int month, int year, int currentUserId, short? departmentId = 0, decimal? professionalTax = null, CancellationToken ct =default);
        Task<SalarySlipDto> GetSalarySlipAsync(int userId, int month, int year);
        Task<List<User>> GetUserListAsync(Guid companyId, short branchId, short? departmentId=null, int? userId = null, CancellationToken ct = default);
        Task<List<PayrollRun>> GetPayrollFinalizedMonthList(int userId, int year, CancellationToken ct = default);
        Task<List<PayrollRun>> GetPayrollMonthList(int userId, int year, CancellationToken ct = default);
    }
}
