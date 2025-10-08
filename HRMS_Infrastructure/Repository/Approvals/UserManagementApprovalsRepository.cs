using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.Approvals;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Approvals
{
    public class UserManagementApprovalsRepository: IUserManagementApprovalRepository
    {
        private readonly HRMSDbContext _context;

        public UserManagementApprovalsRepository(HRMSDbContext context) {
            _context = context;
        }
    //    public async Task<List<PendingApprovalDto>> GetAllPendingApprovalsAsync(
    //Guid companyId,                 
    //string? searchText = null,
    //int? pageNo = null,
    //int? pageSize = null,
    //CancellationToken ct = default)
    //    {
    //        return await _context.PendingApprovals
    //            .FromSqlInterpolated(
    //                $@"SELECT * FROM fn_get_all_pending_approvals(
    //                {companyId}, {searchText}, {pageNo}, {pageSize}
    //           )")
    //            .ToListAsync(ct);
    //}
}
}
