using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Payroll
{
    public interface ISalaryBreakUpRepo
    {
        Task<long> AddAsync(SalaryBreakUp entity, CancellationToken ct = default);
        Task<PagedResult<SalaryBreakupDto>> GetSalaryBreakupListAsync(Guid companyId, int branchId, short? departmentId = null, List<int>? userIds = null, int? pageNo = 1, int? pageSize = 20, CancellationToken ct = default);
        Task<PagedResult<SalaryBreakupDto>> GetSalaryBreakupListAsync(Guid companyId, int branchId, int salaryMonth, int salaryYear, short? departmentId = null, List<int>? userIds = null, int pageNo = 1, int pageSize = 20, CancellationToken ct = default);
        Task<List<User>> GetUserListAsync(Guid companyId, short branchId, short? departmentId = null, int? userId = null, CancellationToken ct = default);
        Task<bool> HasConflictingActiveSalaryBreakupAsync(int userId, int newMonth, int newYear, CancellationToken ct = default);
        Task<bool> IsDuplicateSalaryBreakUpAsync(int userId, int effectiveFromMonth, int effectiveFromYear, CancellationToken ct = default);
        Task<BulkUploadResultDto> SalaryBreakupBulkExcelUploadAsync(CreateSalaryBreakBulkInDto dtos, int loggedUserId, Guid companyId, short branchId, CancellationToken ct = default);
        Task UpdateAsync(SalaryBreakUp entity, CancellationToken ct = default);
    }
}
