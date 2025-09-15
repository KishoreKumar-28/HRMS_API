using HRMS_Application.Interfaces.EmployeeReferenceService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.EmployeeReferenceRepository;
using HRMS_Infrastructure.Interfaces.Audit;
using System.Text.Json;

namespace HRMS_Application.Services.EmployeeReferenceService
{
    public sealed class EmployeeReferenceService : IEmployeeReferenceService
    {
        private readonly IEmployeeReferenceRepository _repo;
        private readonly IAuditRepository _audit;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public EmployeeReferenceService(IEmployeeReferenceRepository repo, IAuditRepository audit)
        {
            _repo = repo;
            _audit = audit;
        }

        public async Task AddEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct)
                               ?? throw new InvalidOperationException("Pending status not found.");

            var entity = new EmployeeReference
            {
                UserId = userId,
                ReferrerName = dto.ReferrerName,
                CompanyCollegeName = dto.CompanyCollegeName,
                Designation = dto.Designation,
                Address = dto.Address,
                PhoneNo = dto.PhoneNo,
                StatusId = pendingStatus.StatusId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            await _repo.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                null,
                JsonSerializer.Serialize(entity, _jsonOptions),
                "New Employee Reference Added",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeReferenceService.Add | User={userId} Referrer={dto.ReferrerName}");
        }

        public async Task UpdateEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.ReferenceId, nameof(dto.ReferenceId));

            var entity = await _repo.GetByIdAsync((int)dto.ReferenceId, ct)
                         ?? throw new KeyNotFoundException("Employee reference not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only update your own references.");

            var oldValue = JsonSerializer.Serialize(entity, _jsonOptions);

            entity.ReferrerName = dto.ReferrerName;
            entity.CompanyCollegeName = dto.CompanyCollegeName;
            entity.Designation = dto.Designation;
            entity.Address = dto.Address;
            entity.PhoneNo = dto.PhoneNo;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, _jsonOptions),
                "Employee Reference Updated",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeReferenceService.Update | Id={dto.ReferenceId} User={userId}");
        }

        public async Task DeleteEmployeeReference(int referenceId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(referenceId, nameof(referenceId));

            var entity = await _repo.GetByIdAsync(referenceId, ct)
                         ?? throw new KeyNotFoundException("Employee reference not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own references.");

            var oldValue = JsonSerializer.Serialize(entity, _jsonOptions);

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, _jsonOptions),
                "Employee Reference Deleted (Soft Delete)",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Warn($"EmployeeReferenceService.Delete | Id={referenceId} User={userId}");
        }

        public async Task UpdateEmployeeReferenceStatus(int referenceId, int statusId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(referenceId, nameof(referenceId));
            Guard.Positive(statusId, nameof(statusId));

            var entity = await _repo.GetByIdAsync(referenceId, ct)
                         ?? throw new KeyNotFoundException("Employee reference not found.");

            var oldValue = JsonSerializer.Serialize(entity, _jsonOptions);

            entity.StatusId = statusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, _jsonOptions),
                $"Employee Reference Status Updated to {statusId}",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeReferenceService.UpdateStatus | Id={referenceId} Status={statusId} User={userId}");
        }

        public async Task<IEnumerable<EmployeeReferenceGetDto>> GetEmployeeReferences(int userId, int? referenceId, CancellationToken ct = default)
        {
            var entities = await _repo.GetByUserAsync(userId, referenceId, ct);

            return entities.Select(e => new EmployeeReferenceGetDto
            {
                ReferenceId = e.ReferenceId,
                ReferrerName = e.ReferrerName,
                CompanyCollegeName = e.CompanyCollegeName,
                Designation = e.Designation,
                Address = e.Address,
                PhoneNo = e.PhoneNo,
                StatusId = e.StatusId,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt,
                EditedAt = e.EditedAt
            });
        }

        public Task<IEnumerable<EmployeeReference>> GetEmployeeReferenceByStatus(int? referenceId, int statusId, int userId, CancellationToken ct = default)
        {
            return _repo.GetByStatusAsync(statusId, referenceId, userId, ct);
        }
    }
}
