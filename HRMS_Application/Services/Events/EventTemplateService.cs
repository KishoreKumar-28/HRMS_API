using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Event;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace HRMS_Application.Services.Events
{
    public class EventTemplateService : IEventTemplateService
    {
        private readonly IEventTemplateRepository _repository;
        private readonly IEventsOptionRepository _repo;

        public EventTemplateService(IEventTemplateRepository repository, IEventsOptionRepository repo)
        {
            _repository = repository;
            _repo = repo;
        }

        public async Task<int> AddEventTemplateAsync(EventTemplateDto dto, CancellationToken ct = default)
        {
            if (dto.CompanyId == Guid.Empty || string.IsNullOrWhiteSpace(dto.TemplateName) || string.IsNullOrWhiteSpace(dto.TemplateImageUrl))
                throw new ValidationException("CompanyId, TemplateName, and TemplateImageUrl are required.");

            var eventOption = await _repo.GetByIdAsync(dto.EventsOptionId, ct)
                ?? throw new KeyNotFoundException($"EventOption with ID {dto.EventsOptionId} not found.");

            if (eventOption.EventOptionName.Equals("On leave today", StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("Templates cannot be created for 'On leave today' events.");

            var entity = new EventTemplate
            {
                CompanyId = dto.CompanyId,
                EventsOptionId = dto.EventsOptionId,
                TemplateName = dto.TemplateName.Trim(),
                TemplateImageUrl = dto.TemplateImageUrl,
                TemplateDescription = dto.TemplateDescription,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repository.AddAsync(entity, ct);
            return entity.TemplateId;
        }

        public async Task UpdateEventTemplateAsync(EventTemplateDto dto, CancellationToken ct = default)
        {
            if (!dto.TemplateId.HasValue || dto.TemplateId.Value <= 0)
                throw new ValidationException("TemplateId is required.");

            var entity = await _repository.GetByIdAsync(dto.TemplateId.Value, ct)
                ?? throw new KeyNotFoundException("EventTemplate not found.");

            entity.TemplateName = entity.TemplateName;
            entity.TemplateImageUrl = dto.TemplateImageUrl;
            entity.TemplateDescription = dto.TemplateDescription;
            entity.EditedBy = dto.CreatedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(entity, ct);
        }

        public async Task<IEnumerable<EventTemplateGetDto>> GetEventTemplatesAsync(Guid companyId, short eventsOptionId, int? templateId = null, CancellationToken ct = default)
        {
            if (templateId.HasValue)
            {
                var entity = await _repository.GetByIdAsync(templateId.Value, ct);
                if (entity == null) return Enumerable.Empty<EventTemplateGetDto>();

                return new List<EventTemplateGetDto>
                {
                    new EventTemplateGetDto
                    {
                        TemplateId = entity.TemplateId,
                        CompanyId = entity.CompanyId,
                        EventsOptionId = entity.EventsOptionId,
                        EventOptionName = entity.EventsOption.EventOptionName,
                        TemplateName = entity.TemplateName,
                        TemplateImageUrl = entity.TemplateImageUrl,
                        TemplateDescription = entity.TemplateDescription,
                        CreatedBy = entity.CreatedBy,
                        CreatedName = entity.CreatedByNavigation.UserName,
                        EditedBy = entity.EditedBy,
                        EditedName = entity.EditedByNavigation?.UserName,
                        CreatedDate = entity.CreatedAt,
                        EditedDate = entity.EditedAt,
                        IsActive = entity.IsActive
                    }
                };
            }

            var entities = await _repository.GetAllAsync(companyId, eventsOptionId, ct);
            return entities.Select(e => new EventTemplateGetDto
            {
                TemplateId = e.TemplateId,
                CompanyId = e.CompanyId,
                EventsOptionId = e.EventsOptionId,
                EventOptionName = e.EventsOption.EventOptionName,
                TemplateName = e.TemplateName,
                TemplateImageUrl = e.TemplateImageUrl,
                TemplateDescription = e.TemplateDescription,
                CreatedBy = e.CreatedBy,
                CreatedName = e.CreatedByNavigation.UserName,
                EditedBy = e.EditedBy,
                EditedName = e.EditedByNavigation?.UserName,
                CreatedDate = e.CreatedAt,
                EditedDate = e.EditedAt,
                IsActive = e.IsActive
            }).ToList();
        }

        public async Task DeleteEventTemplateAsync(Guid companyId, int templateId, int userId, CancellationToken ct = default)
        {
            if (companyId == Guid.Empty || templateId <= 0)
                throw new ValidationException("CompanyId and TemplateId are required.");

            var entity = await _repository.GetByIdAsync(templateId, ct)
                ?? throw new KeyNotFoundException("EventTemplate not found.");

            if (entity.CompanyId != companyId)
                throw new InvalidOperationException("EventTemplate does not belong to the given company.");

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repository.DeleteAsync(entity, ct);
        }

    }
}
