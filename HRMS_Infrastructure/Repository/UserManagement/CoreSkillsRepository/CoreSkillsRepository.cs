using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.CoreSkillsRepository;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.UserManagement.CoreSkillsRepository
{
    public sealed class CoreSkillsRepository : ICoreSkillsRepository
    {
        private readonly HRMSDbContext _db;
        public CoreSkillsRepository(HRMSDbContext db) => _db = db;

        public async Task<CoreSkill?> GetByIdAsync(int skillId, CancellationToken ct = default)
            => await _db.CoreSkills.FirstOrDefaultAsync(c => c.SkillId == skillId && c.IsActive == true, ct);

        public async Task<IEnumerable<CoreSkill>> GetByUserAsync(int userId, int? skillId = null, CancellationToken ct = default)
        {
            var query = _db.CoreSkills.Where(c => c.UserId == userId && c.IsActive == true);
            if (skillId.HasValue && skillId > 0)
                query = query.Where(c => c.SkillId == skillId.Value);

            return await query.ToListAsync(ct);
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

        public IQueryable<CoreSkill> GetByStatusQueryable(
            int? statusId,
            int? skillId,
            int userId,
            int? targetUserId)
        {
            var query = _db.CoreSkills
                .AsNoTracking()
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c => c.IsActive == true);

            if (statusId.HasValue && statusId > 0)
                query = query.Where(c => c.StatusId == statusId.Value);

            if (skillId.HasValue && skillId > 0)
                query = query.Where(c => c.SkillId == skillId.Value);

            if (targetUserId.HasValue && targetUserId > 0)
                query = query.Where(c => c.CreatedBy == targetUserId.Value);

            return query;
        }
    }
}
