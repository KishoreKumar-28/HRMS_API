using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;

namespace HRMS_Application.Services.Attendance
{
    public sealed class EmployeeAttendancePolicyService : IEmployeeAttendancePolicyService
    {
        private readonly IEmployeeAttendancePolicyRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public EmployeeAttendancePolicyService(
            IEmployeeAttendancePolicyRepository repo,
            IAuditRepository audit,
            HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<EmployeeAttendancePolicyDto>> ListAsync(
            int userId, bool? isActive, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Listing EmployeePolicies for User={userId}, Active={isActive}");
            var list = await _repo.ListAsync(userId, isActive, ct);
            return list.Select(Map).ToList();
        }

        public async Task<EmployeeAttendancePolicyDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null : Map(entity);
        }

        public async Task<EmployeeAttendancePolicyDto> CreateAsync(
            EmployeeAttendancePolicyCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.UserId, nameof(dto.UserId));
            Guard.Positive(dto.PolicyId, nameof(dto.PolicyId));
            Guard.Reason(reasonText);

            var entity = new EmployeeAttendancePolicy
            {
                UserId = dto.UserId,
                PolicyId = dto.PolicyId,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            AppLogger.Info($"[Service] Creating EmployeePolicy for User={dto.UserId}, Policy={dto.PolicyId}, By={createdBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                null, entity, $"[CREATE] {reasonText}", createdBy, ct);

            await tx.CommitAsync(ct);

            return Map(entity);
        }

        public async Task<EmployeeAttendancePolicyDto> UpdateAsync(
            int id, EmployeeAttendancePolicyUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("EmployeePolicy not found.");
            var old = new { entity.PolicyId, entity.EffectiveFrom, entity.EffectiveTo, entity.IsActive };

            entity.PolicyId = dto.PolicyId;
            entity.EffectiveFrom = dto.EffectiveFrom;
            entity.EffectiveTo = dto.EffectiveTo;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            AppLogger.Info($"[Service] Updating EmployeePolicy Id={id}, By={editedBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                old, entity, $"[UPDATE] {reasonText}", editedBy, ct);

            await tx.CommitAsync(ct);

            return Map(entity);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("EmployeePolicy not found.");
            if (!entity.IsActive) return;

            var old = new { entity.MappingId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            AppLogger.Warn($"[Service] Deleting EmployeePolicy Id={id}, By={editedBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                old, new { entity.MappingId, entity.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);

            await tx.CommitAsync(ct);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"[Service] Activating EmployeePolicy Id={id}, Active={active}, By={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("EmployeePolicy not found.");
            var old = new { entity.MappingId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                old, new { entity.MappingId, entity.IsActive },
                $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);

            await tx.CommitAsync(ct);
        }


        private static EmployeeAttendancePolicyDto Map(EmployeeAttendancePolicy e) =>
            new EmployeeAttendancePolicyDto(
                e.MappingId, e.UserId, e.PolicyId,
                e.EffectiveFrom, e.EffectiveTo,
                e.IsActive, e.CreatedBy, e.EditedBy,
                e.CreatedAt, e.EditedAt
            );
    }
}
