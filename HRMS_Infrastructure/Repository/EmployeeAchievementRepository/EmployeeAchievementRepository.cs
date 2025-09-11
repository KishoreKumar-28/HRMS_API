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

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeAchievement,
                RecordId = employeeAchievement.AchievementId,
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "New Employee Achievement Added",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            employeeAchievement.ReasonId = reason.AuditId;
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

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeAchievement,
                RecordId = existingAchievement.AchievementId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Employee Achievement Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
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
                        join reason in _context.AuditLogs on achievement.ReasonId equals reason.RecordId into reasonGroup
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
                            ReasonText = reason != null ? reason.AuditInfo : null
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

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeAchievement,
                RecordId = existingAchievement.AchievementId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Employee Achievement Deleted",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            existingAchievement.ReasonId = reason.AuditId;
            _context.EmployeeAchievements.Update(existingAchievement);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task UpdateEmployeeAchievement(int achievementId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var employeeAchievement = await _context.EmployeeAchievements
                .FirstOrDefaultAsync(e => e.AchievementId == achievementId && e.IsActive == true, cancellationToken);

            if (employeeAchievement == null)
            {
                throw new Exception("Employee Achievement not found");
            }

            var newStatus = await _context.Statuses
               .FirstOrDefaultAsync(x => x.StatusId == statusId, cancellationToken);

            if (newStatus == null)
            {
                throw new ArgumentException($"Status ID '{statusId}' not found in the database.");
            }

            var pendingStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            var approvedStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Approved", cancellationToken);
            var rejectedStatus = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Rejected", cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
            {
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            }

            if(employeeAchievement.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {

            }
            else if (employeeAchievement.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // reject → approve                
            }
            else if (employeeAchievement.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The Employee Achievement is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {employeeAchievement.StatusId} to {newStatus.StatusId}.");
            }

            var oldValue = JsonSerializer.Serialize(employeeAchievement);

            employeeAchievement.StatusId = newStatus.StatusId;
            employeeAchievement.EditedBy = userId;
            employeeAchievement.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(employeeAchievement);

            var reason = new AuditLog
            {
                TableName = TableConstants.EmployeeAchievement,
                RecordId = employeeAchievement.AchievementId,
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = $"{newStatus.StatusAction} Employee Achievement",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };
            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            employeeAchievement.ReasonId = reason.AuditId;
            _context.EmployeeAchievements.Update(employeeAchievement);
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
