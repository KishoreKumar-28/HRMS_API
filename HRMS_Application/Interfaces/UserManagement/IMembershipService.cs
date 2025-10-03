using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipDto>> GetMembershipListAsync(
            int? userId = null,
            int? membershipId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreateMembershipAsync(MembershipInDto dto, CancellationToken ct = default);

        Task<bool> UpdateMembershipAsync(MembershipInDto dto,CancellationToken ct = default);

        Task<bool> DeleteMembershipAsync(int membershipId, int deletedBy, CancellationToken ct = default);
        Task<PagedResult<MembershipDto>> GetMembershipDataListPagedAsync(string? searchText, int? userId, int? membershipId, bool? isActive, int? pageNo = null, int? pageSize = null, CancellationToken ct = default);
        Task<bool> UpdateMembershipStatus(int membershipId, int statusId, int userId, CancellationToken ct = default);
        Task<List<PendingApprovalDto>> GetPendingMembershipsAsync(CancellationToken ct = default);
    }
}
