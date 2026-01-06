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

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }


            achievement.StatusId = status.StatusId;

            _context.EmployeeAchievements.Add(achievement);
            await _context.SaveChangesAsync(cancellationToken);


            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<EmployeeAchievement?> GetEmployeeAchievementById(int achievementId, CancellationToken cancellationToken = default)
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

            
            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == StatusConstants.Pending && s.IsActive == true, cancellationToken);

            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            achievement.StatusId = status.StatusId;

            _context.EmployeeAchievements.Update(achievement);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task SoftDeleteUserCourses(int userId, CancellationToken cancellationToken = default)
        {
            var employeeAchievements = await _context.EmployeeAchievements
                .Where(c => c.UserId == userId && c.IsActive == true)
                .ToListAsync(cancellationToken);

            if (!employeeAchievements.Any()) return;

            foreach (var course in employeeAchievements)
            {
                course.IsActive = false;
                course.EditedAt = DateTime.UtcNow;
            }

            _context.EmployeeAchievements.UpdateRange(employeeAchievements);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> EmployeeAchievementExistsAsync(int userId, string achievementName, CancellationToken ct)
        {
            var query = _context.EmployeeAchievements
                .Where(x => x.UserId == userId && EF.Functions.ILike(x.Achievement, achievementName) && x.IsActive == true);
          
            return await query.AnyAsync(ct);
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

        // HR use and own use
        public async Task<(IEnumerable<EmployeeAchievement> Items, int TotalCount)> GetEmployeeAchievementsAsync(
    int userId,
    int? achievementId = null,
    int? targetUserId = null,
    string? searchText = null,
    int? pageNo = 1,
    int? pageSize = 10,
    Guid? companyId = null,
    short? branchId = null,
    CancellationToken cancellationToken = default)
        {
            var query = _context.EmployeeAchievements
                .AsNoTracking()
                .Include(a => a.CreatedByNavigation)
                .Include(a => a.EditedByNavigation)
                .Include(a => a.AchievementType)
                .Include(a => a.User)
                .Include(a => a.Status)
                .Where(a => a.IsActive == true);

            // HR can pass targetUserId; otherwise restrict to caller
            if (targetUserId.HasValue && targetUserId.Value > 0)
            {
                query = query.Where(a => a.UserId == targetUserId.Value);
            }
            else
            {
                query = query.Where(a => a.UserId == userId);
            }

            if (achievementId.HasValue && achievementId.Value > 0)
                query = query.Where(a => a.AchievementId == achievementId.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(a =>
                    EF.Functions.ILike(a.Achievement, $"%{searchText}%") ||
                    EF.Functions.ILike(a.Notes, $"%{searchText}%") ||
                    EF.Functions.ILike(a.AchievementType.TypeName, $"%{searchText}%"));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.EditedAt)
                .Skip((pageNo.Value - 1) * pageSize.Value)
                .Take(pageSize.Value)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

    }
}
