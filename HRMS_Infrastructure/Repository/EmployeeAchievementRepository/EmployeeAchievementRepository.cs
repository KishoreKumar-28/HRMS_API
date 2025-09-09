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

        public async Task AddEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            var employeeAchievement = new EmployeeAchievement
            {
                AchievementApplicable = dto.AchievementApplicable,
                Achievement = dto.Achievement,
                AchievementTypeId = dto.AchievementTypeId,
                Notes = dto.Notes,
                StatusId = status.StatusId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                UserId = userId,
                IsActive = true                
            };

            _context.EmployeeAchievements.Add(employeeAchievement);
            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(employeeAchievement);

            var reason = new Reason
            {
                TableName = TableConstants.EmployeeAchievement,
                RecordId = employeeAchievement.AchievementId,
                OldValue = null,
                NewValue = newValueJson,
                ReasonText = "New Employee Achievement Added",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            employeeAchievement.ReasonId = reason.ReasonId;
            _context.EmployeeAchievements.Update(employeeAchievement);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var existingAchievement = await _context.EmployeeAchievements
                .FirstOrDefaultAsync(e => e.AchievementId == dto.AchievementId && e.IsActive == true, cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

            if (existingAchievement == null)
            {
                throw new Exception("Existing Achievement not found");
            }

            if (existingAchievement.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own Existing Achievement.");
            }

            var oldValueJson = JsonSerializer.Serialize(existingAchievement);

            existingAchievement.AchievementApplicable = dto.AchievementApplicable;
            existingAchievement.Achievement = dto.Achievement;
            existingAchievement.AchievementTypeId = dto.AchievementTypeId;
            existingAchievement.Notes = dto.Notes;
            existingAchievement.StatusId = status.StatusId;
            existingAchievement.EditedBy = userId;
            existingAchievement.EditedAt = DateTime.UtcNow;

            _context.EmployeeAchievements.Update(existingAchievement);
            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(existingAchievement);

            var reason = new Reason
            {
                TableName = TableConstants.EmployeeAchievement,
                RecordId = existingAchievement.AchievementId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "Employee Achievement Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            existingAchievement.ReasonId = reason.RecordId;
            _context.EmployeeAchievements.Update(existingAchievement);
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
                        join reason in _context.Reasons on achievement.ReasonId equals reason.RecordId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()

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
                            ReasonText = reason != null ? reason.ReasonText : null
                        };

            if (achievementId.HasValue && achievementId.Value > 0)
            {
                query = query.Where(a => a.AchievementId == achievementId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task DeleteEmployeeAchievement(int achievementId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var existingAchievement = await _context.EmployeeAchievements
                .FirstOrDefaultAsync(e => e.AchievementId == achievementId && e.IsActive == true, cancellationToken);

            if (existingAchievement == null)
            {
                throw new Exception("Existing Achievement not found");
            }

            if (existingAchievement.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only delete your own Existing Achievement.");
            }

            var oldValueJson = JsonSerializer.Serialize(existingAchievement);

            existingAchievement.IsActive = false;
            existingAchievement.EditedBy = userId;
            existingAchievement.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(existingAchievement);

            var reason = new Reason
            {
                TableName = TableConstants.EmployeeAchievement,
                RecordId = existingAchievement.AchievementId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "Employee Achievement Deleted",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            existingAchievement.ReasonId = reason.ReasonId;
            _context.EmployeeAchievements.Update(existingAchievement);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
    }
}
