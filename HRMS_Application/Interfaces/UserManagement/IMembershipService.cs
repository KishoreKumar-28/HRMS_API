using HRMS_Domain.Models.DTOs.UserManagement;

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

        Task<bool> UpdateMembershipAsync(MembershipInDto dto, CancellationToken ct = default);

        Task<bool> DeleteMembershipAsync(int membershipId, int deletedBy, string reasonText, CancellationToken ct = default);
    }
}
