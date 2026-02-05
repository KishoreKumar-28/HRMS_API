using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Payroll
{
    public interface ISalaryBreakUpService
    {
        Task<bool> AddSalaryBreakUpAsync(CreateSalaryBreakUpIn salaryBreakUp, int loggedUserId, CancellationToken ct = default);
        Task<PagedResult<SalaryBreakupDto>> GetSalaryBreakupListAsync(Guid companyId, int branchId, short? departmentId = null, List<int>? userIds = null, int? pageNo = 1, int? pageSize = 20, CancellationToken ct = default);
        Task<BulkUploadResultDto> SalaryBreakupBulkExcelUploadAsync(CreateSalaryBreakBulkInDto dto, int loggedUserId, Guid companyId, short branchId, CancellationToken ct = default);
    }
}
