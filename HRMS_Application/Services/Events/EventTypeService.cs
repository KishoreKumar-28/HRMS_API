using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Event;
using System.Text.Json;

namespace HRMS_Application.Services.Events
{
    public class EventTypeService : IEventTypeService
    {
        private readonly IEventTypeRepo _repository;
        private readonly IEventAuditLogRepo _auditRepo;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public EventTypeService(IEventTypeRepo repository, IEventAuditLogRepo auditRepo)
        {
            _repository = repository;
            _auditRepo = auditRepo;
        }

        public async Task<short> CreateEventType(EventTypeDto dto, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = new EventType
            {
                CompanyId = companyId,
                EventName = dto.EventName,
                EventAuditLog = dto.EventAuditLog,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                IsActive = true
            };

            var newId = await _repository.AddAsync(entity, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "EventType",
                EntityId = newId,
                Action = "CREATE",
                Changes = JsonSerializer.Serialize(dto, JsonOpts),
                UserId = userId,
                CompanyId = companyId,
            }, cancellationToken);

            AppLogger.Info($"[Service] EventType {newId} created by User={userId}, Company={companyId}");
            return newId;
        }

        public async Task UpdateEventType(short id, EventTypeDto dto, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null || entity.CompanyId != companyId)
                throw new KeyNotFoundException("EventType not found for this company");

            var oldData = JsonSerializer.Serialize(entity, JsonOpts);

            entity.EventName = dto.EventName;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = userId;
            entity.IsActive = dto.IsActive;

            await _repository.UpdateAsync(entity, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "EventType",
                EntityId = entity.EventTypeId,
                Action = "UPDATE",
                Changes = JsonSerializer.Serialize(new { Old = oldData, New = dto }, JsonOpts),
                UserId = userId,
                CompanyId = companyId,
            }, cancellationToken);

            AppLogger.Info($"[Service] EventType {id} updated by User={userId}, Company={companyId}");
        }

        public async Task<EventTypeDto?> GetEventTypeById(short id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null || entity.CompanyId != companyId)
                return null;

            AppLogger.Info($"[Service] EventType {id} retrieved for Company={companyId}");

            return new EventTypeDto
            {
                EventTypeId = entity.EventTypeId,
                CompanyId = entity.CompanyId,
                EventName = entity.EventName,
                EventAuditLog = entity.EventAuditLog,
                CreatedAt = entity.CreatedAt,
                EditedAt = entity.EditedAt,
                CreatedBy = entity.CreatedBy,
                EditedBy = entity.EditedBy,
                IsActive = entity.IsActive
            };
        }

        public async Task<IEnumerable<EventTypeDto>> GetAllEventTypes(Guid companyId, CancellationToken cancellationToken = default)
        {
            var entities = await _repository.GetAllAsync(companyId, cancellationToken);

            AppLogger.Info($"[Service] All EventTypes retrieved (Count={entities.Count()}) for Company={companyId}");

            return entities.Select(entity => new EventTypeDto
            {
                EventTypeId = entity.EventTypeId,
                CompanyId = entity.CompanyId,
                EventName = entity.EventName,
                EventAuditLog = entity.EventAuditLog,
                CreatedAt = entity.CreatedAt,
                EditedAt = entity.EditedAt,
                CreatedBy = entity.CreatedBy,
                EditedBy = entity.EditedBy,
                IsActive = entity.IsActive
            });
        }

        public async Task DeleteEventType(short id, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null || entity.CompanyId != companyId)
                throw new KeyNotFoundException("EventType not found for this company");

            var oldData = JsonSerializer.Serialize(entity, JsonOpts);

            await _repository.DeleteAsync(entity, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "EventType",
                EntityId = id,
                Action = "DELETE",
                Changes = JsonSerializer.Serialize(new { Old = oldData }, JsonOpts),
                UserId = userId,
                CompanyId = companyId,
            }, cancellationToken);

            AppLogger.Info($"[Service] EventType {id} deleted by User={userId}, Company={companyId}");
        }
    }
}
