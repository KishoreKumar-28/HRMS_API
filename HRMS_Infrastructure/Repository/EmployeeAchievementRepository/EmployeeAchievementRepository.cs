using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmploymentAchievementRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.EmployeeAchievementRepository
{
    public class EmployeeAchievementRepository : IEmployeeAchievementRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeAchievementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }


            achievement.StatusId = status.StatusId;

            _context.EmployeeAchievements.Add(achievement);
            await _context.SaveChangesAsync(cancellationToken);


            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<EmployeeAchievement> GetEmployeeAchievementById(int achievementId, CancellationToken cancellationToken = default)
        {
            return await _context.EmployeeAchievements
                .FirstOrDefaultAsync(e => e.AchievementId == achievementId && e.IsActive == true, cancellationToken);
        }

        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);
        }

        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }

        public async Task UpdateEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            
            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            achievement.StatusId = status.StatusId;

            _context.EmployeeAchievements.Update(achievement);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task <IEnumerable<EmployeeArchievementGetDto>> GetEmployeeAchievements(int userId, int? achievementId = null, CancellationToken cancellationToken = default)
        {
            var query = from achievement in _context.EmployeeAchievements
                        join createdBy in _context.Users on achievement.CreatedBy equals createdBy.UserId
                        join user in _context.Users on achievement.UserId equals user.UserId
                        join status in _context.Statuses on achievement.StatusId equals status.StatusId
                        join achievementType in _context.AchievementTypes on achievement.AchievementTypeId equals achievementType.AchievementTypeId
                        join editedBy in _context.Users on achievement.EditedBy equals editedBy.UserId into editedByGroup
                        from editedBy in editedByGroup.DefaultIfEmpty()
                       
                       

                        where achievement.IsActive == true && achievement.UserId == userId
                        select new EmployeeArchievementGetDto
                        {
                            AchievementId = achievement.AchievementId,
                            AchievementApplicable = achievement.AchievementApplicable,
                            Achievement = achievement.Achievement,
                            AchievementTypeId = achievement.AchievementTypeId,
                            AchievementTypeName = achievementType.TypeName,
                            Notes = achievement.Notes,
                            CreatedAt = achievement.CreatedAt,
                            EditedAt = achievement.EditedAt,
                            IsActive = achievement.IsActive,
                            StatusId = achievement.StatusId,
                            StatusName = status.StatusAction,
                            CreatedByName = createdBy.UserName,
                            EditedByName = editedBy != null ? editedBy.UserName : null,
                            UserName = user.UserName,
                            
                        };

            if (achievementId.HasValue && achievementId.Value > 0)
            {
                query = query.Where(a => a.AchievementId == achievementId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task DeleteEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            if (achievement == null)
                throw new ArgumentNullException(nameof(achievement));

            _context.EmployeeAchievements.Update(achievement);
            await _context.SaveChangesAsync(cancellationToken);


            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task UpdateEmployeeAchievement(int achievementId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            if(achievementId <= 0 || statusId <= 0)
            {
                throw new ArgumentNullException(nameof(achievementId));
            }

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<EmployeeAchievement>>GetEmployeeAchievementsByStatus(int? achievementId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses
                .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive == true, cancellationToken);

            if (status == null)
            {
                throw new ArgumentException($"Invalid StatusId: {statusId}. Allowed values must exist in Statuses table.");
            }

            if (status.StatusAction == "Pending")
            {
                // custom logic for pending if required
            }
            else if (status.StatusAction == "Approved")
            {
                // custom logic for approved if required
            }

            else if (status.StatusAction == "Rejected")
            {
                // custom logic for rejected if required
            }

            IQueryable<EmployeeAchievement> query = _context.EmployeeAchievements
               .Where(c => c.IsActive == true && c.StatusId == statusId);

            if (achievementId.HasValue && achievementId.Value > 0)
            {
                query = query.Where(c => c.AchievementId == achievementId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }
    }
}
