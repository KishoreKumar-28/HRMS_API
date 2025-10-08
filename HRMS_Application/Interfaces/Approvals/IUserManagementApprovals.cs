using HRMS_Domain.Models.DTOs.Approvals;
using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Approvals
{
    public interface IUserManagementApprovals
    {
        Task UpdateChecklistStatusAsync(UpdateChecklistStatusRequest request, int UserId, CancellationToken ct = default);
     //   Task<List<PendingApprovalDto>> GetAllPendingApprovalsAsync(
     //Guid companyId,
     //string? searchText = null,
     //int? pageNo = null,
     //int? pageSize = null,
     //CancellationToken ct = default);
    }
}
