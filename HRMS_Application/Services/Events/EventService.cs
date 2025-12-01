using HRMS_Application.Interfaces.Event;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Event;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Security;
using System.Text.Json;

namespace HRMS_Application.Services.Events
{
    public class EventService : IEventService
    {
        private readonly IEventRepo _repo;
        private readonly IEventAuditLogRepo _auditRepo;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly PermissionSettings _permissions;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public EventService(IEventRepo repo, IEventAuditLogRepo auditRepo, IOptions<PermissionSettings> permissionSettings, IUserPermissionValidator permissionValidator, CurrentUserAccessor currentUser)
        {
            _repo = repo;
            _auditRepo = auditRepo;
            _currentUser = currentUser;
            _permissionValidator = permissionValidator;
            _permissions = permissionSettings.Value;
        }

        public async Task<List<int>> CreateEvent(CreateEventDto dto, int userId, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(dto, nameof(dto));

            bool isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, cancellationToken);
            bool isHR = await _currentUser.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken);

            if (!isSuperAdmin && !isHR)
                throw new UnauthorizedAccessException("Only Super Admin and HR Manager can create events.");

            List<Guid> companyIds = new();
            List<short> branchIds = new();

            if (isSuperAdmin)
            {
                if (dto.CompanyIds == null || dto.BranchIds == null || !dto.CompanyIds.Any() || !dto.BranchIds.Any())
                    throw new ValidationException("CompanyIds and BranchIds are required for Super Admin users.");

                companyIds = dto.CompanyIds;
                branchIds = dto.BranchIds;
            }
            else if (isHR)
            {
                var userCompany = _currentUser.CompanyId();
                var userBranch = (short)_currentUser.BranchId();

                companyIds.Add(userCompany);
                branchIds.Add(userBranch);

                if (dto.BranchIds != null && dto.BranchIds.Any())
                    branchIds.AddRange(dto.BranchIds.Select(b => (short)b));
            }

            bool isActive = !(dto.ToDate.HasValue && dto.ToDate.Value < DateOnly.FromDateTime(DateTime.UtcNow));

            var entity = new Event
            {
                CompanyId = companyIds,
                BranchId = branchIds,
                UserId = userId,
                Title = dto.Title,
                Description = dto.Description,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = isActive,
                MediaUrl = dto.MediaUrl,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,

                CreatedByRole = isSuperAdmin ? "SuperAdmin" : "HRManager"
            };

            await _repo.AddEvent(entity, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "Event",
                EntityId = entity.EventId,
                Action = "CREATE",
                Changes = JsonSerializer.Serialize(dto, JsonOpts),
                UserId = userId,
                CompanyId = companyIds.FirstOrDefault(),
                BranchId = branchIds.FirstOrDefault()
            }, cancellationToken);

            AppLogger.Info($"[Service] Event {entity.EventId} created by {entity.CreatedByRole} (User={userId})");
            return new List<int> { entity.EventId };
        }
        public async Task UpdateEvent(int eventId, UpdateEventDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _repo.GetEventById(eventId, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("Event not found");

            bool isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, cancellationToken);
            bool isHR = await _currentUser.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken);

            if (existing.CreatedByRole == "SuperAdmin" && !isSuperAdmin)
                throw new UnauthorizedAccessException("Only the Super Admin who created this event can update it.");

            if (existing.CreatedByRole == "HRManager" && (!isHR || existing.CreatedBy != userId))
                throw new UnauthorizedAccessException("You can only update events you created.");

            if (!isSuperAdmin && !isHR)
            {
                throw new UnauthorizedAccessException("Only Super Admin and HR Manager can update events.");
            }

            if (isSuperAdmin)
            {
                if (dto.CompanyIds == null || !dto.CompanyIds.Any())
                    throw new ValidationException("CompanyIds are required for Super Admin to update the event.");

                if (dto.BranchIds == null || !dto.BranchIds.Any())
                    throw new ValidationException("BranchIds are required for Super Admin to update the event.");

                existing.CompanyId = dto.CompanyIds;
                existing.BranchId = dto.BranchIds;
            }
            else if (isHR)
            {
                var currentCompanyId = _currentUser.CompanyId();
                var currentUserBranchId = (short)_currentUser.BranchId();

                // HR Manager should be able to update only events in their own company
                if (!existing.CompanyId.Contains(currentCompanyId))
                    throw new UnauthorizedAccessException("You cannot update events outside your company");

                if (!existing.BranchId.Contains(currentUserBranchId))
                    throw new UnauthorizedAccessException("You cannot update events outside your branch");

                existing.CompanyId = existing.CompanyId;
                existing.BranchId = existing.BranchId;
            }

            bool isActive = true;
            if (dto.ToDate.HasValue && dto.ToDate.Value < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                isActive = false;
            }

            var oldData = JsonSerializer.Serialize(existing, JsonOpts);

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.MediaUrl = dto.MediaUrl;
            existing.IsActive = isActive;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;
            existing.FromDate = dto.FromDate;
            existing.ToDate = dto.ToDate;

            await _repo.UpdateEvent(existing, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "Event",
                EntityId = existing.EventId,
                Action = "UPDATE",
                Changes = JsonSerializer.Serialize(new { Old = oldData, New = dto }, JsonOpts),
                UserId = userId,
                CompanyId = existing.CompanyId.FirstOrDefault(),
                BranchId = existing.BranchId.FirstOrDefault()
            }, cancellationToken);

            AppLogger.Info($"[Service] Event {eventId} updated by User={userId}");
        }

        public async Task DeleteEvent(int eventId, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _repo.GetEventById(eventId, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("Event not found");

            bool isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, cancellationToken);
            bool isHR = await _currentUser.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken);

            if (!isSuperAdmin && !isHR)
            {
                throw new UnauthorizedAccessException("Only Super Admin and HR Manager can delete events.");
            }

            if (existing.CreatedByRole == "SuperAdmin" && !isSuperAdmin)
                throw new UnauthorizedAccessException("Only the Super Admin who created this event can delete it.");

            if (existing.CreatedByRole == "HRManager" && (!isHR || existing.CreatedBy != userId))
                throw new UnauthorizedAccessException("You can only delete events you created.");

            if (isHR)
            {
                var currentCompanyId = _currentUser.CompanyId();
                var currentBranchId = (short)_currentUser.BranchId();

                // HR Manager should only be able to delete events within their own company and branch
                if (!existing.CompanyId.Contains(currentCompanyId))
                    throw new UnauthorizedAccessException("You cannot delete events outside your company");

                if (!existing.BranchId.Contains(currentBranchId))
                    throw new UnauthorizedAccessException("You cannot delete events outside your branch");
            }

            var oldData = JsonSerializer.Serialize(existing, JsonOpts);

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdateEvent(existing, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "Event",
                EntityId = existing.EventId,
                Action = "DELETE",
                Changes = JsonSerializer.Serialize(new { Old = oldData }, JsonOpts),
                UserId = userId,
                CompanyId = existing.CompanyId.FirstOrDefault(),
                BranchId = existing.BranchId.FirstOrDefault()
            }, cancellationToken);

            AppLogger.Info($"[Service] Event {eventId} deleted by User={userId}");
        }

        public async Task<EventResponseDto?> GetEventById(int eventId, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetEventById(eventId, cancellationToken);
            if (entity == null) return null;

            var currentCompanyId = _currentUser.CompanyId();
            if (!entity.CompanyId.Contains(currentCompanyId)) 
                throw new UnauthorizedAccessException("You cannot access events outside your company");

            AppLogger.Info($"[Service] Event {eventId} retrieved");

            return new EventResponseDto
            {
                EventId = entity.EventId,
                Title = entity.Title,
                Description = entity.Description,
                MediaUrl = entity.MediaUrl,
                IsActive = entity.IsActive ?? true,
                CreatedAt = entity.CreatedAt ?? DateTime.MinValue,
                EditedAt = entity.EditedAt,
                CompanyIds = entity.CompanyId,
                BranchIds = entity.BranchId,
                FromDate = entity.FromDate,
                ToDate = entity.ToDate,
                CreatedByRole = entity.CreatedByRole
            };

        }
        public async Task<IEnumerable<EventResponseDto>> GetAllEvents(bool? isActive, int userId, string? title, CancellationToken cancellationToken = default)
        {
            var currentCompanyId = _currentUser.CompanyId();
            var currentUserBranchId = _currentUser.BranchId(); 

            bool isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, cancellationToken);
            bool isHR = await _currentUser.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken); // HR permission check

            Guid? companyIdToFetch = null;
            short? branchIdToFetch = null;
            int? createdByUserId = null;

            if (isSuperAdmin)
            {
                companyIdToFetch = null; 
            }
            else
            {
                companyIdToFetch = currentCompanyId;  
                branchIdToFetch = (short?)currentUserBranchId;  
            }

            var events = await _repo.GetAllEvents(companyIdToFetch, isActive, title, branchIdToFetch, createdByUserId, cancellationToken);

            return events
                .OrderByDescending(entity => entity.CreatedAt)
                .Select(entity => new EventResponseDto
                {
                    EventId = entity.EventId,
                    Title = entity.Title,
                    Description = entity.Description,
                    MediaUrl = entity.MediaUrl,
                    IsActive = entity.IsActive ?? true,
                    CreatedAt = entity.CreatedAt ?? DateTime.MinValue,
                    EditedAt = entity.EditedAt,
                    CompanyIds = entity.CompanyId,
                    BranchIds = entity.BranchId,
                    FromDate = entity.FromDate,
                    ToDate = entity.ToDate,
                    CreatedByRole = entity.CreatedByRole
                }).ToList();
        }
        public async Task<List<WhatsNewDto>> GetWhatsNewAsync(Guid companyId, short branchId, int loggedInUserId, CancellationToken ct = default)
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


            var result = new List<WhatsNewDto>();

            foreach (var entity in filteredEntities)
            {
                string? extraInfo = null;

                if (!string.IsNullOrWhiteSpace(entity.Section) &&
                    entity.Section.Contains("Joining Anniversary", StringComparison.OrdinalIgnoreCase))
                {
                    extraInfo = entity.ExtraInfo;
                }

                result.Add(new WhatsNewDto
                {
                    EventsOptionId = entity.EventsOptionId,
                    TemplateId = entity.TemplateId,
                    CompanyId = entity.CompanyId ?? Guid.Empty,
                    Section = entity.Section,
                    UserId = entity.UserId ?? 0,
                    UserName = entity.UserName,
                    ProfileImage = entity.ProfileImage,
                    Designation = entity.Designation,
                    EventDate = entity.Eventdata,
                    ExtraInfo = extraInfo,
                    BranchId = entity.BranchId ?? 0
                });
            }
            return result;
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
