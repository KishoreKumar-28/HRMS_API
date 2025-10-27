using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Event;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace HRMS_Application.Services.Events
{
    public class EventService : IEventService
    {
        private readonly IEventRepo _repo;
        private readonly IEventAuditLogRepo _auditRepo;
        private readonly CurrentUserAccessor _currentUser;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public EventService(IEventRepo repo, IEventAuditLogRepo auditRepo, CurrentUserAccessor currentUser)
        {
            _repo = repo;
            _auditRepo = auditRepo;
            _currentUser = currentUser;
        }

        public async Task<List<int>> CreateEvent(EventDto dto, int userId, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(dto, nameof(dto));

            var roles = _currentUser.Roles;
            bool isSuperAdmin = roles.Contains("Super Admin");

            List<Guid> companyIds = new();
            List<short> branchIds = new();

            if (isSuperAdmin)
            {
                if (dto.CompanyIds == null || dto.BranchIds == null
                    || !dto.CompanyIds.Any() || !dto.BranchIds.Any())
                {
                    throw new ValidationException("CompanyIds and BranchIds are required for Super Admin users and cannot be empty.");
                }

                companyIds = dto.CompanyIds;
                branchIds = dto.BranchIds;
            }
            else
            {
                var userCompany = _currentUser.CompanyId();
                companyIds.Add(userCompany);

                if (dto.BranchIds != null && dto.BranchIds.Any())
                {
                    branchIds.AddRange(dto.BranchIds);
                }
                else
                {
                    branchIds.Add((short)_currentUser.BranchId());
                }
            }

            var createdEventIds = new List<int>();

            foreach (var compId in companyIds)
            {
                foreach (var brId in branchIds)
                {
                    var entity = new Event
                    {
                        CompanyId = compId,
                        BranchId = brId,
                        UserId = userId,
                        Title = dto.Title,
                        Description = dto.Description,
                        CreatedBy = userId,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true,
                        MediaUrl = dto.MediaUrl
                    };

                    await _repo.AddEvent(entity, cancellationToken);

                    // Audit log for the created event
                    await _auditRepo.AddAsync(new EventAuditLog
                    {
                        EntityType = "Event",
                        EntityId = entity.EventId,
                        Action = "CREATE",
                        Changes = JsonSerializer.Serialize(dto, JsonOpts),
                        UserId = userId,
                        CompanyId = compId,
                        BranchId = brId
                    }, cancellationToken);

                    AppLogger.Info($"[Service] Event {entity.EventId} created by User={userId} for Company={compId}, Branch={brId}");

                    createdEventIds.Add(entity.EventId);
                }
            }

            return createdEventIds;
        }

        public async Task UpdateEvent(int eventId, EventDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _repo.GetEventById(eventId, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("Event not found");

            var currentCompanyId = _currentUser.CompanyId();
            if (existing.CompanyId != currentCompanyId)
                throw new UnauthorizedAccessException("You cannot update events outside your company");

            var oldData = JsonSerializer.Serialize(existing, JsonOpts);

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.MediaUrl = dto.MediaUrl;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdateEvent(existing, cancellationToken);

            // Audit log for the updated event
            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "Event",
                EntityId = existing.EventId,
                Action = "UPDATE",
                Changes = JsonSerializer.Serialize(new { Old = oldData, New = dto }, JsonOpts),
                UserId = userId,
                CompanyId = existing.CompanyId,
                BranchId = (short)existing.BranchId!
            }, cancellationToken);

            AppLogger.Info($"[Service] Event {eventId} updated by User={userId}");
        }

        public async Task DeleteEvent(int eventId, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _repo.GetEventById(eventId, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("Event not found");

            var currentCompanyId = _currentUser.CompanyId();
            if (existing.CompanyId != currentCompanyId)
                throw new UnauthorizedAccessException("You cannot delete events outside your company");

            var oldData = JsonSerializer.Serialize(existing, JsonOpts);

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdateEvent(existing, cancellationToken);

            // Audit log for the deleted event
            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "Event",
                EntityId = existing.EventId,
                Action = "DELETE",
                Changes = JsonSerializer.Serialize(new { Old = oldData }, JsonOpts),
                UserId = userId,
                CompanyId = existing.CompanyId,
                BranchId = (short)existing.BranchId!
            }, cancellationToken);

            AppLogger.Info($"[Service] Event {eventId} deleted by User={userId}");
        }

        public async Task<EventDto?> GetEventById(int eventId, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetEventById(eventId, cancellationToken);
            if (entity == null) return null;

            var currentCompanyId = _currentUser.CompanyId();
            if (entity.CompanyId != currentCompanyId)
                throw new UnauthorizedAccessException("You cannot access events outside your company");

            AppLogger.Info($"[Service] Event {eventId} retrieved");

            return new EventDto
            {
                EventId = entity.EventId,
                Title = entity.Title,
                Description = entity.Description,
                MediaUrl = entity.MediaUrl,
                IsActive = entity.IsActive ?? true,
                CreatedAt = (DateTime)entity.CreatedAt,
                CompanyIds = new List<Guid> { entity.CompanyId },
                BranchIds = new List<short> { (short)entity.BranchId! }

            };
        }

        public async Task<IEnumerable<EventDto>> GetAllEvents(bool? isActive, string? title, CancellationToken cancellationToken = default)
        {
            var currentCompanyId = _currentUser.CompanyId();

            var entities = await _repo.GetAllEvents(currentCompanyId, isActive, title, cancellationToken);

            AppLogger.Info($"[Service] Events retrieved for Company={currentCompanyId} (Count={entities.Count()})");

            return entities
                .OrderByDescending(entity => entity.CreatedAt)
                .Select(entity => new EventDto
                {
                    EventId = entity.EventId,
                    Title = entity.Title,
                    Description = entity.Description,
                    MediaUrl = entity.MediaUrl,
                    IsActive = entity.IsActive ?? true,
                    CreatedAt = (DateTime)entity.CreatedAt,
                    CompanyIds = new List<Guid> { entity.CompanyId },
                    BranchIds = new List<short> { (short)entity.BranchId! }

                });
        }


        public async Task<List<WhatsNewDto>> GetWhatsNewAsync(Guid companyId, short branchId, int loggedInUserId,  CancellationToken ct = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.");

            if (branchId <= 0)
                throw new ArgumentException("BranchId is required and must be greater than zero.");

            var entities = await _repo.GetEventsByCompanyAndBranchAsync(companyId, branchId, ct);

            if (entities == null || !entities.Any())
                return new List<WhatsNewDto>();

            var filteredEntities = entities
                .Where(e => e.UserId != loggedInUserId)
                .ToList();


            return filteredEntities.Select(e => new WhatsNewDto
            {
                EventsOptionId = e.EventsOptionId,                
                TemplateId = e.TemplateId,
                CompanyId = e.CompanyId.Value,
                Section = e.Section,
                UserId = e.UserId.Value,
                UserName = e.UserName,
                ProfileImage = e.ProfileImage,
                Designation = e.Designation,
                EventDate = e.Eventdata,
                ExtraInfo = e.ExtraInfo,
                BranchId = e.BranchId.Value
            }).ToList();
        }


        public async Task<WhatsNewDto?> GetWhatsNewByUserAsync(int userId, string section, Guid companyId, CancellationToken ct = default)
        {
            var entity = await _repo.GetEventByUserAsync(userId, section, companyId, ct);
            if (entity == null) return null;

            return new WhatsNewDto
            {
                Section = entity.Section,
                UserName = entity.UserName,
                ProfileImage = entity.ProfileImage,
                Designation = entity.Designation,
                EventDate = entity.Eventdata,
                ExtraInfo = entity.ExtraInfo
            };
        }


        public async Task<WhatsNewUserLeaveReportDto> GetUserLeaveReportAsync(int userId, CancellationToken ct = default)
        {
            var reports = await _repo.GetLeaveReportByUserAsync(userId, ct);

            if (!reports.Any())
                throw new KeyNotFoundException($"No leave entitlements found for user {userId}");
            
            var normalizedReports = reports
                .GroupBy(r => r.LeaveTypeName.Trim().ToLower())
                .Select(g => new WhatsNewLeaveReportDto
                {
                    UserId = g.First().UserId,
                    UserName = g.First().UserName,
                    LeaveTypeName = g.First().LeaveTypeName, 
                    TotalAllocated = g.Sum(x => x.TotalAllocated),
                    TotalUsed = g.Sum(x => x.TotalUsed)
                })
                .ToList();

            return new WhatsNewUserLeaveReportDto
            {                
                LeaveReports = normalizedReports.OrderBy(r => r.LeaveTypeName).ToList()
            };
        }

    }
}
