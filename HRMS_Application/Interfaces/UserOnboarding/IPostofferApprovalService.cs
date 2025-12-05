using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IPostofferApprovalService
    {
        Task<List<PostofferApprovalDto>> GetPostofferApprovalsListAsync(
           long? PostofferEmpDocId = null,
           long? PostofferApprovalId = null,
           bool? isActive = null, Guid? companyId = null,
           CancellationToken ct = default);


        Task<PostofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default);


        Task<bool> ExistsAsync(long PostofferEmpDocId, CancellationToken ct = default);

        Task<long> CreatePostofferApprovalAsync(PostofferApproval entity, CancellationToken ct = default);

        Task UpdatePostofferApprovalAsync(PostofferApproval entity, CancellationToken ct = default);
        Task<PagedResult<PostofferApprovalAllUsersDto>> GetPostofferApprovalsAllUsersListAsync(Guid companyId, string type, string? searchText = null,
     int? pageNo = 1,
     int? pageSize = 10,
     string? sortOrder = "asc", CancellationToken ct = default);
        Task<List<PostofferDocApptovalGetDto>> GetPostofferApprovalUserAsync(int userId, string type, CancellationToken ct = default);
        Task<bool> UpadatePostofferApprovalBulkAsync(PostofferApprovalUpdateDto dto, CancellationToken ct);
        Task<string> CheckEmployeeDocumentStatus(Guid companyId, int userId, string type, CancellationToken ct = default);
        Task<string> CheckEmployeePreApprovalDocumentStatus(Guid companyId, int userId, string type, CancellationToken ct = default);
    }
}
