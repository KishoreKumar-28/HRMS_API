using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;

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
        public IQueryable<Membership> GetMembershipDataQueryable(
    string? searchText = null,
    int? userId = null,
    int? membershipId = null,
    bool? isActive = null)
        {
            var query = _hRMSDbContext.Memberships
                .Include(m => m.User)                  // user navigation property
                .Include(m => m.CreatedByNavigation)   // created by
                .Include(m => m.EditedByNavigation)    // edited by
                .Include(m => m.StatusNavigation)      // status details
                .AsQueryable();
           
            query = query
        .Where(m => m.IsMember == true);

            if (userId.HasValue)
                query = query.Where(m => m.UserId == userId.Value);

            if (membershipId.HasValue)
                query = query.Where(m => m.MembershipId == membershipId.Value);

            if (isActive.HasValue)
                query = query.Where(m => m.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(m =>
                    (m.User != null && !string.IsNullOrEmpty(m.User.UserName) && EF.Functions.ILike(m.User.UserName, $"%{searchText}%")) ||
                    (m.User != null && !string.IsNullOrEmpty(m.User.EmployeeCode) && EF.Functions.ILike(m.User.EmployeeCode, $"%{searchText}%")) ||
                    (m.User != null && !string.IsNullOrEmpty(m.User.Email) && EF.Functions.ILike(m.User.Email, $"%{searchText}%")) ||
                    (!string.IsNullOrEmpty(m.MembershipNo) && EF.Functions.ILike(m.MembershipNo, $"%{searchText}%")) ||
                    (!string.IsNullOrEmpty(m.Category) && EF.Functions.ILike(m.Category, $"%{searchText}%")) ||
                    (!string.IsNullOrEmpty(m.SubCategory) && EF.Functions.ILike(m.SubCategory, $"%{searchText}%"))
                );
            }

            return query;
        }
        public async Task<IEnumerable<Membership>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.Memberships
                .Where(p => p.UserId == userId && p.IsActive == true) 
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .Include(p=>p.StatusNavigation)
                .ToListAsync(ct);
        }
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _hRMSDbContext.SaveChangesAsync(ct);
        }
        public IQueryable<Membership> GetPendingLanguageDataQueryable()
        {
            var query = _hRMSDbContext.Memberships
                .AsNoTracking()
                .Include(l => l.User)
                .Include(l => l.CreatedByNavigation)
                .Include(l => l.EditedByNavigation)
                .Include(l => l.StatusNavigation)              
                .AsQueryable();

            return query;
        }

        public async Task<bool> IsDuplicateMembershipAsync(MembershipInDto dto, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(dto.MembershipNo))
            {
                // If the input is null/empty, check for null/empty in DB
                return await _hRMSDbContext.Memberships
                    .AsNoTracking()
                    .AnyAsync(m =>
                        m.IsActive == true &&
                        m.UserId == dto.UserId &&
                        (m.MembershipNo == null || m.MembershipNo == string.Empty),
                        ct);
            }

            // For non-null values, use case-insensitive comparison without wildcards for exact match
            var trimmedMembershipNo = dto.MembershipNo.Trim();
            
            return await _hRMSDbContext.Memberships
                .AsNoTracking()
                .AnyAsync(m =>
                    m.IsActive == true &&
                    m.UserId == dto.UserId &&
                    m.MembershipNo != null &&
                    EF.Functions.ILike(m.MembershipNo, trimmedMembershipNo),
                    ct);
        }
    }
}
