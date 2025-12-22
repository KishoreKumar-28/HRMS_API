using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class HRAllocationService : IHRAllocationService
    {
        private readonly IHRAllocationRepo _repo;
        private readonly IMRFRepo _mrfrepo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _user;
        private readonly INotificationService _notification;
        private readonly INotificationConfigurationService _notificationConfigurationService;
        private readonly IStatusRepository _statusRepository;


        public HRAllocationService(IHRAllocationRepo repo, IAuditRepository auditRepository, IOptions<PasswordResetOptions> resetOpt, CurrentUserAccessor user, INotificationService notification, INotificationConfigurationService notificationConfigurationService, IMRFRepo mRFRepo,IStatusRepository statusRepository)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _user = user;
            _notification = notification;
            _notificationConfigurationService = notificationConfigurationService;
            _mrfrepo = mRFRepo;
            _statusRepository= statusRepository;
        }

        public async Task<PagedResult<HrallocationDto>> GetAllocationListAsync(
      Guid companyId,
      short? branchId = null,
      int pageNo = 1,
      int pageSize = 10,
      int? allocationId = null,
      int? mrfId = null,
      int? allocatedTo = null,
      bool? isActive = null,
      string? searchText = null,
      CancellationToken ct = default)
        {
            var (allocations, totalCount) = await _repo.GetAllocationListAsync(
                companyId, branchId, allocationId, mrfId, allocatedTo, isActive, pageNo, pageSize, searchText, ct);

            var result = allocations.Select(h => new HrallocationDto
            {
                AllocationId = h.AllocationId,
                Mrfid = h.Mrfid,
                AllocatedTo = h.AllocatedTo,
                AllocatedToName = h.AllocatedToNavigation?.UserName ?? string.Empty,
                CreatedBy = h.CreatedBy,
                CreatedByName = h.CreatedByNavigation?.UserName ?? string.Empty,
                EditedBy = h.EditedBy,
                EditedByName = h.EditedByNavigation?.UserName,
                CreatedAt = h.CreatedAt,
                EditedAt = h.EditedAt,
                IsActive = h.IsActive,
                IsAssigned = h.IsAssigned,
            }).ToList();

            return new PagedResult<HrallocationDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }


        public async Task<bool> CreateAllocationAsync(HrallocationInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            bool alreadyAssigned = await _repo.IsMrfAlreadyAssignedAsync(dto.Mrfid, ct);
            if (alreadyAssigned)
                throw new InvalidOperationException($"MRF Id {dto.Mrfid} is already assigned and cannot be allocated again.");

            var entity = new Hrallocation
            {
                Mrfid = dto.Mrfid,
                AllocatedTo = dto.AllocatedTo,
                CompanyId = _user.CompanyId(),
                BranchId = (short?)_user.BranchId(),
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = dto.IsActive ?? true,
                IsAssigned = true
            };

            await _repo.SaveAsync(entity, ct);

            await _auditRepository.AddAsync(
                nameof(Hrallocation),
                entity.AllocationId.ToString(),
                null,
                entity,
                "Created HR allocation",
                loggedInUserId,
                ct
            );
            try
            {
                var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
                    (Guid)entity.CompanyId,
                    null,
                    ModuleConstants.MRF,
                    ModuleConstants.HRAllocations,
                    ct
                );

                var config = configs.FirstOrDefault();

                if (config != null)
                {
                    string notifTitle = config.Title;
                    string notifMessage = config.Description;
                    string notifAction = config.Action ?? NotificationActions.MRF_APPROVAL;

                    string allocatedUserName = await _mrfrepo.GetUserNameByIdAsync(entity.AllocatedTo, ct);


                    notifMessage = notifMessage
                        .Replace("{AllocatedTo}", allocatedUserName);


                    if (entity.AllocatedTo > 0)
                    {
                        await _notification.SendNotificationAsync(
                            entity.AllocatedTo,
                            notifTitle,
                            notifMessage,
                            notifAction,
                            entity.AllocationId.ToString(),
                            ct
                        );

                        AppLogger.Info($"[HR Allocation] Notification sent to UserId {entity.AllocatedTo} for Allocation {entity.AllocationId}");
                    }
                }
                else
                {
                    AppLogger.Warn("[HR Allocation] No notification config found.");
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[HR Allocation] Notification error: {ex}");
            }


            return true;
        }



        public async Task<bool> UpdateAllocationAsync(HrallocationInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (!dto.AllocationId.HasValue)
                throw new ArgumentException("AllocationId is required for update.");

            var entity = await _repo.GetByIdAsync(dto.AllocationId.Value, ct);
            if (entity == null)
                throw new KeyNotFoundException($"AllocationId {dto.AllocationId.Value} not found.");


            if (entity.AllocatedTo > 0)
            {
                bool hasCandidates = await _repo.ExistsByMrfAndCreatedByAsync(
                    dto.Mrfid,
                    entity.AllocatedTo,
                    ct);

                if (hasCandidates)
                {
                    throw new InvalidOperationException(
                        $"This allocation cannot be reassigned. " +
                        $"Candidates already exist created by user ID {entity.AllocatedTo} for this MRF.");
                }
            }


            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.Mrfid = dto.Mrfid;
            entity.AllocatedTo = dto.AllocatedTo;
            entity.IsAssigned = true;
            entity.IsActive = dto.IsActive ?? entity.IsActive;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);
            await _auditRepository.AddAsync(
                nameof(Hrallocation),
                entity.AllocationId.ToString(),
                oldSnapshot,
                newSnapshot,
                reasonText: dto.ReasonToEdit ?? loggedInUserId.ToString(),
                loggedInUserId,
                ct);

            return true;
        }


        public async Task<bool> DeleteAllocationAsync(int allocationId, int loggedInUserId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(allocationId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"AllocationId {allocationId} not found.");


            if (entity.AllocatedTo > 0)
            {
                bool hasCandidates = await _repo.ExistsByMrfAndCreatedByAsync(
                    entity.Mrfid,
                    entity.AllocatedTo,
                    ct);

                if (hasCandidates)
                {
                    throw new InvalidOperationException(
                        $"This allocation cannot be deleted because candidates were created by user ID {entity.AllocatedTo} for this MRF."
                    );
                }
            }

            var oldSnapshot = JsonSerializer.Serialize(entity);


            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            await _auditRepository.AddAsync(
                nameof(Hrallocation),
                entity.AllocationId.ToString(),
                oldSnapshot,
                newSnapshot,
                "Soft deleted HR allocation",
                loggedInUserId,
                ct);

            return true;
        }

        public async Task<PagedResult<AllocationWithMrfDto>> GetAllocationsForUserAsync(
    int loggedUserId,
    int? allocationId,
    int pageNo,
    int pageSize,
    string? searchText = null,
    CancellationToken ct = default)
        {
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Rejected, ct);
            int statusId = status?.StatusId ?? throw new Exception("Rejected status not found in the system.");
            var (items, totalCount) = await _repo.GetAllocationsForUserAsync(
                loggedUserId,
                allocationId,
                pageNo,
                pageSize,
                searchText,
                ct
            );
            var ceoRoleId = await _mrfrepo.GetCEORoleIdsAsync(_user.CompanyId(), ct);

            var result = items.Select(a =>
            {
                var addedCandidates = a.Mrf.CandidateScreenings?
                    .Count(c => c.IsActive && c.IsAddCandidate == true && c.StatusId != statusId) ?? 0;

                var remaining = a.Mrf.NoOfPositions - addedCandidates;
                var latestCeoStatus = a.Mrf.MrfstatusHistories?
                    .Where(h => h.ApprovedByNavigation != null &&
ceoRoleId.Contains((short)(h.ApprovedByNavigation?.Role?.RoleId)))
                    .OrderByDescending(h => h.CreatedAt)
                    .FirstOrDefault();

                return new AllocationWithMrfDto
                {
                    AllocationId = a.AllocationId,
                    MrfId = a.Mrfid,
                    AllocatedTo = a.AllocatedTo,
                    IsAssigned = a.IsAssigned,
                    CreatedAt = a.CreatedAt,
                    IsActive = a.IsActive,
                    MrfNumber = a.Mrf.MrfNumber,
                    ReqDate = a.Mrf.ReqDate,
                    PositionName = a.Mrf.PositionName,
                    NoOfPositions = a.Mrf.NoOfPositions,
                    Justification = a.Mrf.Justification,
                    RequiredBy = a.Mrf.RequiredBy,
                    IsBudgeted = a.Mrf.IsBudgeted,
                    RequestedByName = a.Mrf.RequestedByNavigation?.UserName,
                    CreatedByName = a.Mrf.CreatedByNavigation?.UserName,
                    EditedByName = a.Mrf.EditedByNavigation?.UserName,
                    AddedCandidates = addedCandidates,
                    RemainingPositions = remaining,
                    BranchId = a.Mrf.BranchId,
                    BranchName = a.Mrf.Branch?.BranchName,
                    TeamId = a.Mrf.TeamId,
                    TeamName = a.Mrf.Team?.TeamName,
                    DesignationId = a.Mrf.DesignationId,
                    DesignationName = a.Mrf.Designation?.DesignationName,
                    RoleId = a.Mrf.RoleId,
                    RoleName = a.Mrf.Role?.RoleName,
                    Location = a.Mrf.Location,
                    ReportingManagerId = a.Mrf.ReportingManagerId,
                    ReportingManagerName = a.Mrf.ReportingManager?.UserName,
                    EmploymentId = a.Mrf.EmploymentTypeId,
                    EmploymentTypeName = a.Mrf.EmploymentType?.EmpTypeName,
                    Currency = a.Mrf.Currency,
                    AnnualCtcFrom = a.Mrf.AnnualCtcfrom,
                    AnnualCtcTo = a.Mrf.AnnualCtcto,
                    PayrollType = a.Mrf.PayrollType,
                    Qualification = a.Mrf.Qualification,
                    KeyRequirements = a.Mrf.KeyRequirements,
                    ExperienceFrom = a.Mrf.ExperienceFrom,
                    ExperienceTo = a.Mrf.ExperienceTo,
                    JobDescription = a.Mrf.JobDescription,
                    IsOpenForEmployeeReferral = a.Mrf.IsOpenForEmployeeReferral,
                    IsOpenForInternalJobPost = a.Mrf.IsOpenForInternalJobPost,
                    Priority = a.Mrf.Priority,
                    HiringType = a.Mrf.HiringType,
                    ExistingEmployeeId = a.Mrf.ExistingEmployeeId,
                    ExistingEmployeeName = a.Mrf.ExistingEmployee?.UserName,
                };
            });

            return new PagedResult<AllocationWithMrfDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }




    }
}
