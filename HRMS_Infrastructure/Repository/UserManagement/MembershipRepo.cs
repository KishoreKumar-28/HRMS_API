using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class MembershipRepo : IMembership
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public MembershipRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<Membership>> GetListAsync(
            int? userId = null, int? membershipId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = _hRMSDbContext.Memberships.AsQueryable();

            if (userId.HasValue) query = query.Where(m => m.UserId == userId);
            if (membershipId.HasValue) query = query.Where(m => m.MembershipId == membershipId);
            if (isActive.HasValue) query = query.Where(m => m.IsActive == isActive);

            return await query.ToListAsync(ct);
        }

        public async Task<Membership?> GetByIdAsync(int membershipId, CancellationToken ct = default)
            => await _hRMSDbContext.Memberships.FirstOrDefaultAsync(m => m.MembershipId == membershipId, ct);

        public async Task AddAsync(Membership entity, CancellationToken ct = default)
        {
            _hRMSDbContext.Memberships.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Membership entity, CancellationToken ct = default)
        {
            _hRMSDbContext.Memberships.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

    }
}
