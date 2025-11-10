using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Event;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Events
{
    public class EventsOptionService : IEventsOptionService
    {
        private readonly IEventsOptionRepository _repository;
        private readonly IAuditRepository _auditRepository;

        public EventsOptionService(IEventsOptionRepository repository, IAuditRepository auditRepository)
        {
            _repository = repository;
            _auditRepository = auditRepository;
        }

        public async Task AddEventsOptionAsync(string eventOptionName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(eventOptionName))
                throw new ValidationException("EventOptionName are required.");

            var entity = new EventsOption
            {
                EventOptionName = eventOptionName.Trim(),
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repository.AddAsync(entity, ct);

            var newValue = entity;
            var auditId = await _auditRepository.AddAsync(TableConstants.EventsOption, entity.EventsOptionId.ToString(), null, newValue, "Created EventsOption", userId, ct);

            entity.EventAuditLog = auditId;

            await _repository.UpdateAsync(entity, ct);
        }

        public async Task UpdateEventsOptionAsync(
        short eventsOptionsId,
        string eventOptionName,
        string reasonToEdit,
        int userId,
        CancellationToken ct = default)
        {
            if (eventsOptionsId <= 0 || string.IsNullOrWhiteSpace(eventOptionName))
                throw new ValidationException("EventsOptionId and EventOptionName are required.");

            var entity = await _repository.GetByIdAsync(eventsOptionsId, ct)
                ?? throw new KeyNotFoundException("EventsOption not found.");
           
            
            var oldValue = (new
            {
                entity.EventsOptionId,
                entity.EventOptionName,
                entity.CreatedAt,
                entity.EditedAt,
                entity.IsActive,
                CreatedByName = entity.CreatedByNavigation?.UserName,
                EditedByName = entity.EditedByNavigation?.UserName
            });

            entity.EventOptionName = eventOptionName.Trim();
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            var newValue = (new
            {
                entity.EventsOptionId,
                entity.EventOptionName,
                entity.CreatedAt,
                entity.EditedAt,
                entity.IsActive,
                CreatedByName = entity.CreatedByNavigation?.UserName,
                EditedByName = entity.EditedByNavigation?.UserName
            });

            var auditId = await _auditRepository.AddAsync(
                TableConstants.EventsOption,
                entity.EventsOptionId.ToString(),
                oldValue,
                newValue,
                reasonToEdit ?? "Updated EventsOption",
                userId,
                ct);

            entity.EventAuditLog = auditId;

            
            await _repository.UpdateAsync(entity, ct);
        }


        public async Task<IEnumerable<EventsOptionGetDto>> GetEventsOptionsAsync(
     short? eventsOptionId = null,
     CancellationToken ct = default)
        {
            if (eventsOptionId.HasValue && eventsOptionId.Value > 0)
            {
                var entity = await _repository.GetByIdAsync(eventsOptionId.Value, ct);
                if (entity == null)
                    return Enumerable.Empty<EventsOptionGetDto>();

                return new List<EventsOptionGetDto>
        {
            new EventsOptionGetDto
            {
                EventsOptionId = entity.EventsOptionId,
                EventOptionName = entity.EventOptionName,
                CreatedAt = entity.CreatedAt,
                EditedAt = entity.EditedAt,
                IsActive = entity.IsActive,
                CreatedByName = entity.CreatedByNavigation.UserName,
                EditedByName = entity.EditedByNavigation?.UserName
            }
        };
            }
            else
            {
                var entities = await _repository.GetAllAsync();
                return entities.Select(e => new EventsOptionGetDto
                {
                    EventsOptionId = e.EventsOptionId,
                    EventOptionName = e.EventOptionName,
                    CreatedAt = e.CreatedAt,
                    EditedAt = e.EditedAt,
                    IsActive = e.IsActive,
                    CreatedByName = e.CreatedByNavigation.UserName,
                    EditedByName = e.EditedByNavigation?.UserName
                }).ToList();
            }
        }


        public async Task DeleteEventsOptionAsync(short eventsOptionId, int userId, string reason, CancellationToken ct = default)
        {
            if (eventsOptionId <= 0)
                throw new ValidationException("EventsOptionId are required.");

            var entity = await _repository.GetByIdAsync(eventsOptionId, ct)
                ?? throw new KeyNotFoundException("EventsOption not found.");

            
            var oldValue = entity;
            
            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            var newValue = entity;

            var auditId = await _auditRepository.AddAsync(
                TableConstants.EventsOption,
                entity.EventsOptionId.ToString(),
                oldValue,
                newValue,
                reason ?? "Deleted EventsOption (soft delete)",
                userId,
                ct);

            entity.EventAuditLog = auditId;

            await _repository.DeleteAsync(entity, ct);
        }
        

    }
}
