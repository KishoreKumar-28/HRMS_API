using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System.Text.Json;

namespace HRMS_Application.Services.UserManagement
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembership _membership;
        private readonly IAuditRepository _audit;

        public MembershipService(IMembership membership, IAuditRepository audit)
        {
            _membership = membership;
            _audit = audit;
        }

        public async Task<IEnumerable<MembershipDto>> GetMembershipListAsync(
             int? userId = null, int? membershipId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var entities = await _membership.GetListAsync(userId, membershipId, isActive, ct);

            return entities.Select(m => new MembershipDto
            {
                MembershipId = m.MembershipId,
                UserId = m.UserId,
                Name = m.Name,
                MembershipNo = m.MembershipNo,
                Category = m.Category,
                SubCategory = m.SubCategory,
                Status = m.Status,
                MembershipFrom = m.MembershipFrom,
                MembershipTenureYears = m.MembershipTenureYears,
                MembershipTenureMonths = m.MembershipTenureMonths,
                Notes = m.Notes,
                IsActive = m.IsActive,
                CreatedBy = m.CreatedBy,
                EditedBy = m.EditedBy,
                CreatedAt = m.CreatedAt,
                EditedAt = m.EditedAt,
                ReasonId = m.ReasonId
            });
        }

        public async Task<bool> CreateMembershipAsync(MembershipInDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

            var entity = new Membership
            {
                UserId = dto.UserId,
                Name = dto.Name,
                MembershipNo = dto.MembershipNo,
                Category = dto.Category,
                SubCategory = dto.SubCategory,
                Status = dto.Status,
                MembershipFrom = dto.MembershipFrom,
                MembershipTenureYears = dto.MembershipTenureYears,
                MembershipTenureMonths = dto.MembershipTenureMonths,
                Notes = dto.Notes,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _membership.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Membership,
                entity.MembershipId.ToString(),
                null,
                JsonSerializer.Serialize(entity),
                "Created new membership",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _membership.UpdateAsync(entity, ct);

            AppLogger.Info($"MembershipService.CreateMembershipAsync | User={userId} Membership={entity.MembershipId}");

            return true;
        }

        public async Task<bool> UpdateMembershipAsync(MembershipInDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.MembershipId, nameof(dto.MembershipId));
            Guard.Positive(userId, nameof(userId));

            var entity = await _membership.GetByIdAsync(dto.MembershipId, ct)
                         ?? throw new KeyNotFoundException($"Membership {dto.MembershipId} not found.");

            var oldValue = JsonSerializer.Serialize(entity);

            entity.Name = dto.Name;
            entity.MembershipNo = dto.MembershipNo;
            entity.Category = dto.Category;
            entity.SubCategory = dto.SubCategory;
            entity.Status = dto.Status;
            entity.MembershipFrom = dto.MembershipFrom;
            entity.MembershipTenureYears = dto.MembershipTenureYears;
            entity.MembershipTenureMonths = dto.MembershipTenureMonths;
            entity.Notes = dto.Notes;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _membership.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Membership,
                entity.MembershipId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity),
                "Updated membership",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _membership.UpdateAsync(entity, ct);

            AppLogger.Info($"MembershipService.UpdateMembershipAsync | Id={dto.MembershipId}");

            return true;
        }

        public async Task<bool> DeleteMembershipAsync(int membershipId, int deletedBy, CancellationToken ct = default)
        {
            Guard.Positive(membershipId, nameof(membershipId));
            Guard.Positive(deletedBy, nameof(deletedBy));

            var entity = await _membership.GetByIdAsync(membershipId, ct)
                         ?? throw new KeyNotFoundException($"Membership {membershipId} not found.");

            var oldValue = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _membership.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Membership,
                entity.MembershipId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity),
                "Soft deleted membership",
                deletedBy,
                ct);

            entity.ReasonId = auditId;
            await _membership.UpdateAsync(entity, ct);

            AppLogger.Warn($"MembershipService.DeleteMembershipAsync | Id={membershipId} User={deletedBy}");

            return true;
        }
    }
}
