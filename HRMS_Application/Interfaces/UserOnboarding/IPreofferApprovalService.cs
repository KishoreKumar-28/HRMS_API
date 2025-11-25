using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IPreofferApprovalService
    {


        Task<List<PreofferApprovalDto>> GetPreofferApprovalsListAsync(
           long? preofferEmpDocId = null,
           long? preofferApprovalId = null,
           bool? isActive = null, Guid? companyId = null,
           CancellationToken ct = default);


        Task<PreofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default);

       
        Task<bool> ExistsAsync(long preofferEmpDocId, CancellationToken ct = default);

        Task<long> CreatePreofferApprovalAsync(PreofferApproval entity, CancellationToken ct = default);

        Task UpdatePreofferApprovalAsync(PreofferApproval entity, CancellationToken ct = default);
        Task<List<PreofferApprovalAllUsersDto>> GetPreofferApprovalsAllUsersListAsync(Guid companyId,
     int? pageNo = 1,
     int? pageSize = 10,
     string? sortOrder = "asc", CancellationToken ct = default);
        Task<List<PreofferDocApptovalGetDto>> GetPreofferApprovalUserAsync(int userId, string type, CancellationToken ct = default);
        Task<bool> UpadatePreofferApprovalBulkAsync(PreofferApprovalUpdateDto dto, CancellationToken ct);
    }
}
