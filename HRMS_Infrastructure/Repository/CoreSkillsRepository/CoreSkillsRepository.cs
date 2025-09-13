using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CoreSkillsRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.CoreSkillsRepository
{
    public class CoreSkillsRepository : ICoreSkillsRepository
    {
        private readonly HRMSDbContext _context;

        public CoreSkillsRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddCoreSkill(CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            var coreSkill = new HRMS_Domain.Models.Entity.CoreSkill
            {
               SkillName = dto.SkillName,
               Notes = dto.Notes,
               LevelOfProficiency = dto.LevelOfProficiency,
               CreatedBy = userId,
               CreatedAt = DateTime.UtcNow,
               UserId = userId,
               IsActive = true, 
               StatusId = status.StatusId
            };
            _context.CoreSkills.Add(coreSkill);
            await _context.SaveChangesAsync(cancellationToken);

            var newValueJson = JsonSerializer.Serialize(coreSkill);

            var reason = new AuditLog
            {
                TableName = TableConstants.CoreSkills,
                RecordId = coreSkill.SkillId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "New Core Skill Added",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            coreSkill.ReasonId = reason.AuditId;
            _context.CoreSkills.Update(coreSkill);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

        }

        public async Task UpdateCoreSkill(CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var coreSkills = await _context.CoreSkills
                .FirstOrDefaultAsync(c => c.SkillId == dto.SkillId && c.IsActive == true, cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

            if (coreSkills == null)
            {
                throw new Exception("Core Skill not found");
            }

            if (coreSkills.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own Core Skills.");
            }

            var oldValueJson = JsonSerializer.Serialize(coreSkills);

            coreSkills.SkillName = dto.SkillName;
            coreSkills.Notes = dto.Notes;
            coreSkills.LevelOfProficiency = dto.LevelOfProficiency;
            coreSkills.StatusId = status.StatusId;
            coreSkills.EditedBy = userId;
            coreSkills.EditedAt = DateTime.UtcNow;

            _context.CoreSkills.Update(coreSkills);

            var newValue = JsonSerializer.Serialize(coreSkills);

            var reason = new AuditLog
            {
                TableName = TableConstants.CoreSkills,
                RecordId = coreSkills.SkillId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValue,
                AuditInfo = "Core Skill Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            coreSkills.ReasonId = reason.AuditId;
            _context.CoreSkills.Update(coreSkills);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

        }

        public async Task<IEnumerable<CoreSkillsGetDto>> GetCoreSkills(int userId, int? skillId = null, CancellationToken cancellationToken = default)
        {
            var query = from skill in _context.CoreSkills
                        join createdBy in _context.Users on skill.CreatedBy equals createdBy.UserId
                        join user in _context.Users on skill.UserId equals user.UserId
                        join status in _context.Statuses on skill.StatusId equals status.StatusId
                        join editedBy in _context.Users on skill.EditedBy equals editedBy.UserId into editedByGroup
                        from editedBy in editedByGroup.DefaultIfEmpty()

                        where skill.IsActive == true && skill.UserId == userId
                        select new CoreSkillsGetDto
                        {
                            SkillId = skill.SkillId,
                            SkillName = skill.SkillName,
                            Notes = skill.Notes,
                            LevelOfProficiency = skill.LevelOfProficiency,
                            CreatedAt = skill.CreatedAt,
                            EditedAt = skill.EditedAt,
                            IsActive = skill.IsActive,
                            StatusId = skill.StatusId,
                            StatusName = status.StatusAction,
                            CreatedByName = createdBy.UserName,
                            EditedByName = editedBy != null ? editedBy.UserName : null,
                            UserName = user.UserName
                        };

            if(skillId.HasValue && skillId.Value > 0)
            {
                query = query.Where(s => s.SkillId == skillId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task DeleteCoreSkill(int skillId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var coreSkills = await _context.CoreSkills.FirstOrDefaultAsync(c => c.SkillId == skillId && c.IsActive == true, cancellationToken);

            if(coreSkills == null)
            {
                throw new KeyNotFoundException("Core skills not found.");
            }

            if (coreSkills.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only delete your own Core Skill courses.");
            }

            var oldValue = JsonSerializer.Serialize(coreSkills);
            coreSkills.IsActive = false;
            coreSkills.EditedBy = userId;
            coreSkills.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(coreSkills);
            var reason = new AuditLog
            {
                TableName = TableConstants.CoreSkills,
                RecordId = coreSkills.SkillId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Core Skills Deleted (Soft Delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            coreSkills.ReasonId = reason.AuditId;
            _context.CoreSkills.Update(coreSkills);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task UpdateCoreSkillStatus(int skillId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var coreSkill = await _context.CoreSkills
                .FirstOrDefaultAsync(c => c.SkillId == skillId && c.IsActive == true, cancellationToken);

            if (coreSkill == null)
            {
                throw new KeyNotFoundException("Core Skill not found.");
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

            if (coreSkill.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // pending → approved/rejected
            }
            else if (coreSkill.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // rejected → approved
            }
            else if (coreSkill.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The core skill is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {coreSkill.StatusId} to {newStatus.StatusId}.");
            }

            var oldValue = JsonSerializer.Serialize(coreSkill);

            coreSkill.StatusId = newStatus.StatusId;
            coreSkill.EditedBy = userId;
            coreSkill.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(coreSkill);

            var reason = new AuditLog
            {
                TableName = TableConstants.CoreSkills,
                RecordId = coreSkill.SkillId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = $"{newStatus.StatusAction} Core Skill", 
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            coreSkill.ReasonId = reason.AuditId;
            _context.CoreSkills.Update(coreSkill);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use 
        public async Task<IEnumerable<CoreSkill>>GetCoreSkillByStatus(int? skillId, int statusId, int userId, CancellationToken cancellationToken = default)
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

            IQueryable<CoreSkill> query = _context.CoreSkills
                .Where(c => c.IsActive == true && c.StatusId == statusId);

            if(skillId.HasValue && skillId.Value > 0)
            {
                query = query.Where(c => c.SkillId == skillId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }
    }
}
