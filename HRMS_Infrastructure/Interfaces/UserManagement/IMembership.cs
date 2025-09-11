using HRMS_Domain.Models.DTOs.UserManagement;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IMembership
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
