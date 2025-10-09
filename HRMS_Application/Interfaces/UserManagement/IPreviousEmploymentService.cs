using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IPreviousEmploymentService
    {
        Task<PagedResult<PreviousEmploymentDto>> GetPreviousEmploymentsAsync(
    int loggedInUserId,
    int? userId = null,
    int? previousEmploymentId = null,
    int? roleId = null,
    int? designationId = null,
    bool? isActive = null,
    string? searchText = null,
    int pageNo = 1,
    int pageSize = 10,
    Guid? companyId = null,
    short? branchId = null,
    CancellationToken ct = default);

        Task<bool> CreatePreviousEmploymentAsync(PreviousEmploymentInDto dto, int userIdFromToken, CancellationToken ct = default);

        Task<bool> UpdatePreviousEmploymentAsync(PreviousEmploymentUpdateDto dto, int userIdFromToken, CancellationToken ct = default);

        Task<bool> DeletePreviousEmploymentAsync(int id, int deletedBy, string reasonText, CancellationToken ct = default);
        Task UpdatePreviousEmploymentStatus(
     int employmentId,
     int statusId,
     int userId,
     CancellationToken cancellationToken = default);
        Task<List<PendingApprovalDto>> GetPendingPreviousEmploymentsAsync(CancellationToken ct = default);
    }
}
