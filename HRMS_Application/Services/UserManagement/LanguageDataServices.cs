using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using System.Text.Json;

namespace HRMS_Application.Services.UserManagement
{
    public class LanguageDataService : ILanguageDataService
    {
        private readonly CurrentUserAccessor _user;
        private readonly IUserManagement _repo;
        private readonly ILanguageData _languageDataRepo;
        private readonly IAuditRepository _auditRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IMasterRepo _masterRepo;
        private readonly INotificationService _notificationService;
        public LanguageDataService(ILanguageData languageDataRepo, IAuditRepository auditRepository, IStatusRepository statusRepository,IMasterRepo masterRepo,INotificationService notificationService,
            IUserManagement repo, CurrentUserAccessor user)
        {
            _languageDataRepo = languageDataRepo;
            _auditRepository = auditRepository;
            _statusRepository = statusRepository;
            _masterRepo = masterRepo;
            _notificationService = notificationService;
            _repo= repo;
            _user = user;
        }

        public async Task<PagedResult<LanguageDataDto>> GetLanguageDataListAsync(
      int loggedInUserId,            
      int? userId = null,
      int? languageDataId = null,
      bool? isActive = null,
      string? searchText = null,    
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching LanguageData. LoggedInUserId={loggedInUserId}, UserId={userId}, LanguageDataId={languageDataId}, IsActive={isActive}, SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            var (data, totalCount) = await _languageDataRepo.GetLanguageDataListAsync(userId, languageDataId, isActive, pageNo, pageSize, ct);

           
            if (userId.HasValue)
            {
                data = data.Where(d => d.UserId == userId.Value).ToList();
                totalCount = data.Count();
            }

          
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                data = data.Where(d =>
                    (d.LanguageId.ToString().ToLower().Contains(lowerSearch)) ||
                    (d.CreatedByNavigation?.UserName != null && d.CreatedByNavigation.UserName.ToLower().Contains(lowerSearch)) ||
                    (d.EditedByNavigation?.UserName != null && d.EditedByNavigation.UserName.ToLower().Contains(lowerSearch))
                ).ToList();

                totalCount = data.Count();
            }

            var result = data.Select(l => new LanguageDataDto
            {
                LanguageDataId = l.LanguageDataId,
                UserId = l.UserId,
                LanguageId = l.LanguageId,
                Read = l.Read,
                Write = l.Write,
                Speak = l.Speak,
                IsActive = l.IsActive,
                CreatedBy = l.CreatedBy,
                CreatedByName = l.CreatedByNavigation?.UserName,
                EditedBy = l.EditedBy,
                EditedByName = l.EditedByNavigation?.UserName,
                CreatedAt = l.CreatedAt,
                EditedAt = l.EditedAt,
                ReasonId = l.ReasonId
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} language records. TotalCount={totalCount}");

            return new PagedResult<LanguageDataDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }


        public async Task<bool> CreateLanguageDataAsync(LanguageDatumInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            var companyId= _user.CompanyId();
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            AppLogger.Info($"[Service] Creating language data for UserId={dto.UserId} by UserId={loggedInUserId}");
           
            if(await _languageDataRepo.ExistsAsync(dto.UserId, dto.LanguageId, ct))
            {
                throw new InvalidOperationException("Language data for this language already exists for the user.");
            }

            var pendingStatus = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            int statusId = pendingStatus?.StatusId ?? throw new Exception("Pending status not found in the system.");
            var entity = new LanguageDatum
            {
                UserId = dto.UserId,
                LanguageId = dto.LanguageId,
                Read = dto.Read,
                Write = dto.Write,
                Speak = dto.Speak,
                IsActive = true,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                StatusId = statusId
            };

            await _languageDataRepo.SaveAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(LanguageDatum),
                entity.LanguageDataId.ToString(),
                null,
                JsonSerializer.Serialize(dto),
                dto.ReasonToEdit??"Created new Language Data",
                loggedInUserId,
                ct
            );

            entity.ReasonId = auditId;
            await _languageDataRepo.UpdateAsync(entity, ct);
            if (entity.LanguageId > 0)
            {
                var dtoUser = await _repo.GetByIdAsync((int)dto.UserId, ct)
               ?? throw new KeyNotFoundException("Updated by user not found.");
                var employeeName = await _repo.GetUserNameByIdAsync(dto.UserId, ct);
                var hrIds = await _repo.GetUsersWithPermissionAsync(UserManagementPermissionConstants.HR, dtoUser.CompanyId, ct);
                //var config = await _user.GetByCompanyModuleAsync(
                //  companyId,
                //  null,
                //  ModuleConstants.UserManagement,
                //  ModuleConstants.LanguageSkills,
                //  ct
                //  );
                //string notifTitle = config?.Title ?? "Approval Request Pending Review";
                //string notifMessage = config?.Description
                //    ?? $"A Language request has been submitted by {employeeName} to HR on {entity.CreatedAt:dd-MMM-yyyy}.";
                //string notifAction = config?.Action ?? NotificationActions.HOME_WHATS_NEW;

                //await _notificationService.SendNotificationsAsync(
                //    hrIds,
                //    notifTitle,
                //    notifMessage,
                //    notifAction, 
                //    entity.LanguageId.ToString(),
                //    ct);

                //AppLogger.Info($"Notification sent to manager for regularization {entity.LanguageId} by {employeeName}");

                if (hrIds != null && hrIds.Any())
                {
                    await _notificationService.SendNotificationsAsync(
                    dtoUser.CompanyId,
                    dtoUser.BranchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.LanguageSkills,
                    hrIds,
                    "Approval Request Pending Review",
                    $"A Language request has been submitted by {employeeName} to HR on {entity.CreatedAt:dd-MMM-yyyy}.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.LanguageDataId.ToString(),
                    ct);
                    AppLogger.Info($"Notification sent to manager for language data approval of id {entity.LanguageId} by {employeeName}");
                }

            }

            AppLogger.Info($"[Service] LanguageData created successfully. LanguageDataId={entity.LanguageDataId}");
            return true;
        }

        public LanguageDataDto ToAuditObject(LanguageDatum entity)
        {
            return new LanguageDataDto
            {
                LanguageDataId = entity.LanguageDataId,
                UserId = entity.UserId,
                LanguageId = entity.LanguageId,
                LanguageName = entity.Language?.LanguageName,
                Read = entity.Read,
                Write = entity.Write,
                Speak = entity.Speak,
                IsActive = entity.IsActive,
                StatusId = (int)entity.StatusId,
                StatusName = entity.Status?.StatusAction,
                CreatedBy = entity.CreatedBy,
                CreatedByName = entity.CreatedByNavigation?.UserName,
                EditedBy = entity.EditedBy,
                EditedByName = entity.EditedByNavigation?.UserName,
                CreatedAt = entity.CreatedAt,
                EditedAt = entity.EditedAt,
                ReasonId = entity.ReasonId
            };
        }

        public async Task<bool> UpdateLanguageDataAsync(LanguageDatumInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
           
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.LanguageDataId <= 0) throw new ArgumentException("LanguageDataId is required.", nameof(dto.LanguageDataId));

            AppLogger.Info($"[Service] Updating LanguageData LanguageDataId={dto.LanguageDataId} by UserId={loggedInUserId}");

            var entity = await _languageDataRepo.GetByIdAsync(dto.LanguageDataId, ct);
            if (entity == null) throw new KeyNotFoundException($"Language record {dto.LanguageDataId} not found.");

            if(entity.LanguageId != dto.LanguageId)
            {
                if (await _languageDataRepo.ExistsAsync(dto.UserId, dto.LanguageId, ct))
                {
                    throw new InvalidOperationException("Language data for this language already exists for the user.");
                }
            }

            // var oldSnapshot = JsonSerializer.Serialize(entity);
            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(entity));
            var pendingStatus = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            int statusId = pendingStatus?.StatusId ?? throw new Exception("Pending status not found in the system.");
            entity.LanguageId = dto.LanguageId;
            entity.Read = dto.Read;
            entity.Write = dto.Write;
            entity.Speak = dto.Speak;
            entity.StatusId = statusId;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;
            entity.IsActive = true;

            await _languageDataRepo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(ToAuditObject(entity));
            var auditId = await _auditRepository.AddAsync(
                nameof(LanguageDatum),
                entity.LanguageDataId.ToString(),
                oldSnapshot,
                newSnapshot,
                dto.ReasonToEdit ?? "Updated language data",
                loggedInUserId,
                ct
            );

            entity.ReasonId = auditId;
            await _languageDataRepo.UpdateAsync(entity, ct);
            var companyId = _user.CompanyId();
            if (entity.LanguageId > 0)
            {
                var dtoUser = await _repo.GetByIdAsync((int)dto.UserId, ct)
               ?? throw new KeyNotFoundException("Updated by user not found.");
                var employeeName = await _repo.GetUserNameByIdAsync(dto.UserId, ct);
                var hrIds = await _repo.GetUsersWithPermissionAsync(UserManagementPermissionConstants.HR, dtoUser.CompanyId, ct);

                //var config = await _user.GetByCompanyModuleAsync(
                // companyId,
                // null,
                // ModuleConstants.UserManagement,
                // ModuleConstants.LanguageSkills,
                // ct
                // );
                //string notifTitle = config?.Title ?? "Approval Request Pending Review";
                //string notifMessage = config?.Description
                //    ?? $"A Language request has been submitted by {employeeName} to HR on {entity.CreatedAt:dd-MMM-yyyy}.";
                //string notifAction = config?.Action ?? NotificationActions.HOME_WHATS_NEW;

                //await _notificationService.SendNotificationsAsync(
                //     hrIds,
                //     notifTitle,
                //     notifMessage,
                //     notifAction,
                //     entity.LanguageId.ToString(),
                //     ct);

                //AppLogger.Info($"Notification sent to manager for regularization {entity.LanguageId} by {employeeName}");

                if (hrIds != null && hrIds.Any())
                {
                    await _notificationService.SendNotificationsAsync(
                    dtoUser.CompanyId,
                    dtoUser.BranchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.LanguageSkills,
                    hrIds,
                    "Approval Request Pending Review",
                    $"A Language request has been submitted by {employeeName} to HR on {entity.CreatedAt:dd-MMM-yyyy}.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.LanguageDataId.ToString(),
                    ct);
                    AppLogger.Info($"Notification sent to manager for language data approval of id {entity.LanguageId} by {employeeName}");
                }

            }

            AppLogger.Info($"[Service] LanguageData updated successfully. LanguageDataId={entity.LanguageDataId}");
            return true;
        }

        public async Task<bool> DeleteLanguageDataAsync(int languageDataId, int loggedInUserId, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Soft deleting LanguageData LanguageDataId={languageDataId} by UserId={loggedInUserId}");

            var entity = await _languageDataRepo.GetByIdAsync(languageDataId, ct);
            if (entity == null) throw new KeyNotFoundException($"Language record {languageDataId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _languageDataRepo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);
            var auditId = await _auditRepository.AddAsync(
                nameof(LanguageDatum),
                entity.LanguageDataId.ToString(),
                oldSnapshot,
                newSnapshot,
                string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted language data" : reasonText,
                loggedInUserId,
                ct
            );

            entity.ReasonId = auditId;
            await _languageDataRepo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] LanguageData soft deleted successfully. LanguageDataId={languageDataId}");
            return true;
        }

        public async Task<PagedResult<LanguageDataDto>> GetLanguageDataListPagedAsync(
    string? searchText,
    int? userId,
    int? languageDataId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var query = _languageDataRepo.GetLanguageDataQueryable(searchText, userId, languageDataId, isActive);

            var totalCount = await query.CountAsync(ct);

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                query = query
                    .OrderByDescending(l => l.LanguageDataId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value);
            }
            else
            {
                query = query.OrderByDescending(l => l.LanguageDataId);
            }

            var languageData = await query.ToListAsync(ct);

            // collect reasonIds for audit logs
            var reasonIds = languageData
                .Where(l => l.ReasonId.HasValue)
                .Select(l => l.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            var result = languageData.Select(l => new LanguageDataDto
            {
                LanguageDataId = l.LanguageDataId,
                UserId = l.UserId,
                LanguageId = l.LanguageId,
                LanguageName= l.Language?.LanguageName ?? string.Empty,
                Read = l.Read,
                Write = l.Write,
                Speak = l.Speak,
                IsActive = l.IsActive,

                CreatedBy = l.CreatedBy,
                CreatedByName = l.CreatedByNavigation?.UserName,

                EditedBy = l.EditedBy,
                EditedByName = l.EditedByNavigation?.UserName,

                CreatedAt = l.CreatedAt,
                EditedAt = l.EditedAt,

                ReasonId = l.ReasonId,
                ReasonName = l.ReasonId.HasValue && reasonDict.TryGetValue(l.ReasonId.Value, out var reasonName)
                    ? reasonName
                    : null,
                StatusId = (int)l.StatusId,
                StatusName = l.Status?.StatusAction ?? string.Empty
            });

            return new PagedResult<LanguageDataDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
        public async Task<bool> UpdateLanguageDataStatus(
    int languageDataId,
    int statusId,
    int userId,
    CancellationToken ct = default)
        {
            Guard.Positive(languageDataId, nameof(languageDataId));
            Guard.Positive(statusId, nameof(statusId));

       
            var entity = await _languageDataRepo.GetByIdAsync(languageDataId, ct)
                         ?? throw new KeyNotFoundException($"LanguageData {languageDataId} not found.");

           
            var statusExists = await _statusRepository.ExistsAsync(statusId, ct);
            if (!statusExists)
                throw new ArgumentException($"Status with ID {statusId} not found.", nameof(statusId));

       
            if (entity.StatusId == statusId)
            {
                AppLogger.Info($"LanguageData.UpdateLanguageDataStatus | No change needed - Status already {statusId} for Id={languageDataId}");
                return true;
            }

           
            var oldStatusId = entity.StatusId;
            var oldValue = JsonSerializer.Serialize(ToAuditObject(entity));

           
            entity.StatusId = statusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _languageDataRepo.UpdateAsync(entity, ct);

           
            var auditMessage = $"LanguageData status changed from {oldStatusId?.ToString() ?? "null"} to {statusId}";
            var auditId = await _auditRepository.AddAsync(
                nameof(LanguageDatum),
                entity.LanguageDataId.ToString(),
                oldValue,
                ToAuditObject(entity),
                auditMessage,
                userId,
                ct);

          
            entity.ReasonId = auditId;
            await _languageDataRepo.UpdateAsync(entity, ct);

            AppLogger.Info($"LanguageData.UpdateLanguageDataStatus | Id={languageDataId} Status={statusId} User={userId}");
            return true;
        }
       

    }
}

