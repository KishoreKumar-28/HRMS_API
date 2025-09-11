using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;

namespace HRMS_Application.Services.UserManagement
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembership _membership;

        public MembershipService(IMembership membership)
        {
            _membership = membership;
        }

        public async Task<IEnumerable<MembershipDto>> GetMembershipListAsync(
            int? userId = null,
            int? membershipId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            return await _membership.GetMembershipListAsync(userId, membershipId, isActive, ct);
        }

        public async Task<bool> CreateMembershipAsync(MembershipInDto dto, CancellationToken ct = default)
        {
            return await _membership.CreateMembershipAsync(dto, ct);
        }

        public async Task<bool> UpdateMembershipAsync(MembershipInDto dto, CancellationToken ct = default)
        {
            return await _membership.UpdateMembershipAsync(dto, ct);
        }

        public async Task<bool> DeleteMembershipAsync(int membershipId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _membership.DeleteMembershipAsync(membershipId, deletedBy, reasonText, ct);
        }
    }
}
