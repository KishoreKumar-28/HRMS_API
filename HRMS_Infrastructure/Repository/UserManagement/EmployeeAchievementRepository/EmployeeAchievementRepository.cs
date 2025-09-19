using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.EmploymentAchievementRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement.EmployeeAchievementRepository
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

        public async Task<(IEnumerable<EmployeeAchievement> Items, int TotalCount)> GetEmployeeAchievements(int userId, int? achievementId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _context.EmployeeAchievements.Include(e => e.CreatedByNavigation).Include(e => e.EditedByNavigation).Include(e => e.Status).Include(e => e.AchievementType)
            .Where(a => a.IsActive == true && a.UserId == userId);

            if (achievementId.HasValue && achievementId.Value > 0)
                query = query.Where(a => a.AchievementId == achievementId.Value);

            if (achievementId.HasValue && achievementId.Value > 0)
            {
                query = query.Where(a => a.AchievementId == achievementId.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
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
