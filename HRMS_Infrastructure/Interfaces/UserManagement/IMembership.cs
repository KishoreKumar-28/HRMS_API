using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IMembership
    {
        Task<IEnumerable<Membership>> GetListAsync(
            int? userId = null, int? membershipId = null, bool? isActive = null, CancellationToken ct = default);

        Task<Membership?> GetByIdAsync(int membershipId, CancellationToken ct = default);
        Task AddAsync(Membership entity, CancellationToken ct = default);

        Task UpdateAsync(Membership entity, CancellationToken ct = default);
        IQueryable<Membership> GetMembershipDataQueryable(string? searchText = null, int? userId = null, int? membershipId = null, bool? isActive = null);
        Task<IEnumerable<Membership>> GetByUserIdAsync(int userId, CancellationToken ct = default);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        IQueryable<Membership> GetPendingLanguageDataQueryable();
        Task<bool> IsDuplicateMembershipAsync(MembershipInDto dto, CancellationToken ct = default);
    }
}
