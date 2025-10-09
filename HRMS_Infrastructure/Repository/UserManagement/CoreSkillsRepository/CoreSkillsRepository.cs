using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.CoreSkillsRepository;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

namespace HRMS_Infrastructure.Repository.UserManagement.CoreSkillsRepository
{
    public sealed class CoreSkillsRepository : ICoreSkillsRepository
    {
        private readonly HRMSDbContext _db;
        public CoreSkillsRepository(HRMSDbContext db) => _db = db;

        public async Task<CoreSkill?> GetByIdAsync(int skillId, CancellationToken ct = default)
            => await _db.CoreSkills.FirstOrDefaultAsync(c => c.SkillId == skillId && c.IsActive == true, ct);

        public async Task<Status?> GetStatusById(int statusId, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive, ct);
        }
        public async Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusAction == action && s.IsActive == true, ct);
        }

        public async Task AddAsync(CoreSkill entity, CancellationToken ct = default)
        {
            _db.CoreSkills.Add(entity);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(CoreSkill entity, CancellationToken ct = default)
        {
            _db.CoreSkills.Update(entity);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<bool> CoreSkillExistsAsync(int userId, string skillName, CancellationToken ct)
        {
            var query = _db.CoreSkills
                .Where(x => x.UserId == userId && x.SkillName.ToLower() == skillName.ToLower() && x.IsActive == true);
            
            return await query.AnyAsync(ct);
        }

        public async Task<(IEnumerable<CoreSkill> Skills, int TotalCount)> GetCoreSkillsAsync(
       int userId,
       int? skillId = null,
       int? targetUserId = null,
       string? searchText = null,
       int? pageNo = 1,
       int? pageSize = 10,
       Guid? companyId = null,
       short? branchId = null,
       CancellationToken cancellationToken = default)
        {
            var query = _db.CoreSkills
                .AsNoTracking()
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c => c.IsActive == true);

            if (targetUserId.HasValue && targetUserId.Value > 0)
            {
                query = query.Where(c => c.CreatedBy == targetUserId.Value);
            }
            else
            {                
                query = query.Where(c => c.CreatedBy == userId);
            }

            if (skillId.HasValue && skillId.Value > 0)
                query = query.Where(c => c.SkillId == skillId.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lowered = searchText.ToLower();
                query = query.Where(c =>
                    c.SkillName.ToLower().Contains(lowered) ||
                    c.Notes.ToLower().Contains(lowered));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var skills = await query
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.EditedAt)
                .Skip((pageNo.Value - 1) * pageSize.Value)
                .Take(pageSize.Value)
                .ToListAsync(cancellationToken);

            return (skills, totalCount);
        }

    }
}
