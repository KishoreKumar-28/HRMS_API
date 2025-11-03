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
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Text.Json;
using System.Threading;

namespace HRMS_Application.Services.UserManagement
{
    public class MembershipService : IMembershipService
    {
        private readonly IUserManagement _repo;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IMembership _membership;
        private readonly IAuditRepository _audit;
        private readonly IStatusRepository _statusRepository;
        private readonly IMasterRepo _masterRepo;
        private readonly INotificationService _notificationService;
        public MembershipService(IMembership membership, IAuditRepository audit, IStatusRepository statusRepository,IMasterRepo masterRepo, CurrentUserAccessor currentUser, IUserManagement repo,
            INotificationService notificationService)
        {
            _membership = membership;
            _audit = audit;
            _statusRepository = statusRepository;
            _masterRepo = masterRepo;
            _currentUser = currentUser;
            _repo = repo;
            _notificationService = notificationService;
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
                ReasonId = m.ReasonId,
                StatusId = m.StatusId??throw new Exception("Pending status not found in the system."),
                StatusName = m.StatusNavigation != null ? m.StatusNavigation.StatusAction??string.Empty : string.Empty
            });
        }

        public async Task<bool> CreateMembershipAsync(MembershipInDto dto, CancellationToken ct = default)
        {
            dto.IsMember ??= false;
            int loogedUserId = _currentUser.UserIdInt();

            if (loogedUserId <= 0)
                throw new ArgumentException("Invalid user information in token.");
            if (dto.UserId is null or <= 0)
                throw new ArgumentException("UserId is required.", nameof(dto.UserId));
            if (dto.IsMember == false)
            {
                dto.Name = null;
                dto.MembershipNo = null;
                dto.Category = null;
                dto.SubCategory = null;
                dto.Status = null;
                dto.MembershipFrom = null;
                dto.MembershipTenureYears = null;
                dto.MembershipTenureMonths = null;
                dto.Notes = null;
               
                var userMembershipData = await _membership.GetByUserIdAsync((int)dto.UserId, ct);

                if (userMembershipData != null && userMembershipData.Any(d => d.IsActive == true && d.IsMember == false))
                {
                    return true;
                }
                else if (userMembershipData != null && userMembershipData.Any(d => d.IsActive == true && d.IsMember == true))
                {
                    var activeMembershipDataList = userMembershipData
                        .Where(d => d.IsActive == true && d.IsMember == true)
                        .ToList();

                    foreach (var activeMembershipData in activeMembershipDataList)
                    {
                        var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(activeMembershipData));

                        activeMembershipData.IsActive = false;
                        activeMembershipData.EditedBy = loogedUserId;
                        activeMembershipData.EditedAt = DateTime.UtcNow;

                        //DetachNavigationProperties(activeMembershipData);
                        await _membership.UpdateAsync(activeMembershipData, ct);

                        var newSnapshot = JsonSerializer.Serialize(ToAuditObject(activeMembershipData));

                        var auditLogId = await _audit.AddAsync(
                            nameof(Membership),
                            activeMembershipData.MembershipId.ToString(),
                            oldSnapshot,
                            newSnapshot,
                            $"Membership license disabled by {loogedUserId}",
                            loogedUserId,
                            ct
                        );

                        activeMembershipData.ReasonId = auditLogId;
                      
                        await _membership.UpdateAsync(activeMembershipData, ct);
                    }
                }
            }
            else if (dto.IsMember == true)
            {
                var userMembershipData = await _membership.GetByUserIdAsync((int)dto.UserId, ct);

                if (userMembershipData != null && userMembershipData.Any(d => d.IsActive == true && d.IsMember == false))
                {
                    var activeMembershipDataList = userMembershipData
                        .Where(d => d.IsActive == true && d.IsMember == false)
                        .ToList();

                    foreach (var activeMembershipData in activeMembershipDataList)
                    {
                        var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(activeMembershipData));

                        activeMembershipData.IsActive = false;
                        activeMembershipData.EditedBy = loogedUserId;
                        activeMembershipData.EditedAt = DateTime.UtcNow;

                      
                        await _membership.UpdateAsync(activeMembershipData, ct);

                        var newSnapshot = JsonSerializer.Serialize(ToAuditObject(activeMembershipData));

                        var auditLogId = await _audit.AddAsync(
                            nameof(Membership),
                            activeMembershipData.MembershipId.ToString(),
                            oldSnapshot,
                            newSnapshot,
                            $"New membership license added by {loogedUserId}",
                             (int)loogedUserId,
                            ct
                        );

                        activeMembershipData.ReasonId = auditLogId;
                
                        await _membership.UpdateAsync(activeMembershipData, ct);
                    }
                }
            }

            if (dto.UserId is null or <= 0)
                throw new ArgumentException("UserId is required.", nameof(dto.UserId));
          

            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.UserId, nameof(dto.UserId));
       

            if (await _membership.IsDuplicateMembershipAsync(dto, ct))
                throw new InvalidOperationException("Duplicate membership found for this user.");

            var pendingStatus = await _statusRepository.GetStatusByAction("Pending", ct);
            int StatusId = pendingStatus?.StatusId ?? throw new Exception("Pending status not found in the system.");
            var entity = new Membership
            {
                IsMember=dto.IsMember,
                UserId = dto.UserId,
                Name = dto.Name,
                MembershipNo = dto.MembershipNo,
                Category = dto.Category,
                SubCategory = dto.SubCategory,
                Status = dto.Status,
                MembershipFrom = dto.MembershipFrom.HasValue ? DateTime.SpecifyKind(dto.MembershipFrom.Value, DateTimeKind.Utc) : null,
                
                MembershipTenureYears = dto.MembershipTenureYears,
                MembershipTenureMonths = dto.MembershipTenureMonths,
                Notes = dto.Notes,
                CreatedBy = loogedUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                StatusId= StatusId
            };

            await _membership.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Membership,
                entity.MembershipId.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit??"Created new membership",
                (int)loogedUserId,
                ct);

            entity.ReasonId = auditId;
           
            await _membership.UpdateAsync(entity, ct);

            AppLogger.Info($"MembershipService.CreateMembershipAsync | User={dto.UserId} Membership={entity.MembershipId}");
            
            if(dto.IsMember==true)
            {
                Guid companyId = _currentUser.CompanyId();
                var employeeName = await _repo.GetUserNameByIdAsync((int)dto.UserId,ct);
                var hrIds = _repo.GetUsersWithPermissionAsync(UserManagementPermissionConstants.HR, companyId);
                var hrId = hrIds.Result.FirstOrDefault();
                await _notificationService.SendNotificationAsync(
                    hrId,
                    "Approval Request Pending Review",
                    $"A Membership request has been submitted by {employeeName} to HR on {entity.CreatedAt:dd-MMM-yyyy}.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.MembershipId.ToString(),
                    ct);

                AppLogger.Info($"Notification sent to manager {hrId} for regularization {entity.MembershipId} by {employeeName}");
            }

            return true;
        }
        
        public async Task<bool> UpdateMembershipAsync(MembershipInDto dto, CancellationToken ct = default)
        {
          
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.MembershipId, nameof(dto.MembershipId));
            Guard.Positive(dto.UserId, nameof(dto.UserId));

            int loggedUserId = _currentUser.UserIdInt();

            if (loggedUserId <= 0)
                throw new ArgumentException("Invalid user information in token.");
            var entity = await _membership.GetByIdAsync(dto.MembershipId, ct)
                         ?? throw new KeyNotFoundException($"Membership {dto.MembershipId} not found.");
            if (dto.UserId is null or <= 0)
                throw new ArgumentException("UserId is required.", nameof(dto.UserId));
            // check for duplicate only if userId or membershipNo is changing
            if (entity.UserId == dto.UserId && entity.MembershipNo!=dto.MembershipNo)
            {
                if (await _membership.IsDuplicateMembershipAsync(dto, ct))
                    throw new InvalidOperationException("Duplicate membership found for this user.");
            }

            //var oldValue = JsonSerializer.Serialize(entity);
            var oldValue = JsonSerializer.Serialize(ToAuditObject(entity));
            dto.IsMember ??= false;
            if (dto.IsMember.HasValue && dto.IsMember.Value == false)
            {
                
                var userMembership = await _membership.GetByUserIdAsync((int)dto.UserId, ct);
                if (userMembership != null && userMembership.Any(d => d.IsActive == true && d.IsMember == true))
                {
                    var activeMembershipDataList = userMembership
                      .Where(d => d.IsActive == true && d.IsMember == true)
                      .ToList();
                    foreach (var membership in activeMembershipDataList)
                    {
                        var oldSnapshotObj = ToAuditObject(membership); // keep before change

                        membership.IsActive = false;
                        membership.EditedBy = loggedUserId;
                        membership.EditedAt = DateTime.UtcNow;

                        //// Update + audit in one go
                        //await _passportDataRepo.UpdateAsync(passport, ct);

                        var auditIdVal = await _audit.AddAsync(
                            nameof(Membership),
                            membership.MembershipId.ToString(),
                            oldSnapshotObj,
                            ToAuditObject(membership),
                            dto.ReasonToEdit ?? "Deactivated membership (IsMember = false)",
                            loggedUserId,
                            ct);

                        membership.ReasonId = auditIdVal;

                    }
                }

                await _membership.SaveChangesAsync(ct);
               
            }
            if (dto.IsMember == false)
            {
                dto.Name = null;
                dto.MembershipNo = null;
                dto.Category = null;
                dto.SubCategory = null;
                dto.Status = null;
                dto.MembershipFrom = null;
                dto.MembershipTenureYears = null;
                dto.MembershipTenureMonths = null;
                dto.Notes = null;
            }
            var pendingStatus = await _statusRepository.GetStatusByAction("Pending", ct);
            int StatusId = pendingStatus?.StatusId ?? throw new Exception("Pending status not found in the system.");
            entity.IsMember = dto.IsMember;
            entity.Name = dto.Name;
            entity.MembershipNo = dto.MembershipNo;
            entity.Category = dto.Category;
            entity.SubCategory = dto.SubCategory;
            entity.Status = dto.Status;
            entity.MembershipFrom = dto.MembershipFrom.HasValue ? DateTime.SpecifyKind(dto.MembershipFrom.Value, DateTimeKind.Utc) : null;
            entity.MembershipTenureYears = dto.MembershipTenureYears;
            entity.MembershipTenureMonths = dto.MembershipTenureMonths;
            entity.Notes = dto.Notes;
            entity.EditedBy = loggedUserId;
            entity.EditedAt = DateTime.UtcNow;
            entity.IsActive = true;
            entity.StatusId= StatusId;
            await _membership.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Membership,
                entity.MembershipId.ToString(),
                oldValue,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit??"Updated membership",
                (int)loggedUserId,
                ct);

            entity.ReasonId = auditId;
            await _membership.UpdateAsync(entity, ct);

            AppLogger.Info($"MembershipService.UpdateMembershipAsync | Id={dto.MembershipId}");
            if (dto.IsMember == true)
            {
                Guid companyId = _currentUser.CompanyId();
                var employeeName = await _repo.GetUserNameByIdAsync((int)dto.UserId, ct);
                var hrIds = await _repo.GetUsersWithPermissionAsync(UserManagementPermissionConstants.HR, companyId, ct);
               
                await _notificationService.SendNotificationsAsync(
                    hrIds,
                    "Approval Request Pending Review",
                    $"A Membership request has been submitted by {employeeName} to HR on {entity.EditedAt:dd-MMM-yyyy}.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.MembershipId.ToString(),
                    ct);

                AppLogger.Info($"Notification sent to manager  for regularization {entity.MembershipId} by {employeeName}");
            }
            return true;
        }

        public object ToAuditObject(Membership entity)
        {
            return new
            {
                entity.MembershipId,
                entity.UserId,
                entity.IsMember,
                entity.Name,
                entity.MembershipNo,
                entity.Category,
                entity.SubCategory,
                entity.Status,
                entity.MembershipFrom,
                entity.MembershipTenureYears,
                entity.MembershipTenureMonths,
                entity.Notes,
                entity.CreatedAt,
                entity.EditedAt,
                entity.CreatedBy,
                entity.EditedBy,
                entity.ReasonId,
                entity.IsActive,
                entity.StatusId
            };
        }

        public async Task<bool> DeleteMembershipAsync(int membershipId, int deletedBy, CancellationToken ct = default)
        {
            Guard.Positive(membershipId, nameof(membershipId));
            Guard.Positive(deletedBy, nameof(deletedBy));

            var entity = await _membership.GetByIdAsync(membershipId, ct)
                         ?? throw new KeyNotFoundException($"Membership {membershipId} not found.");

            var oldValue = JsonSerializer.Serialize(ToAuditObject(entity));

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _membership.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Membership,
                entity.MembershipId.ToString(),
                oldValue,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Soft deleted membership",
                deletedBy,
                ct);

            entity.ReasonId = auditId;
            await _membership.UpdateAsync(entity, ct);

            AppLogger.Warn($"MembershipService.DeleteMembershipAsync | Id={membershipId} User={deletedBy}");

            return true;
        }

        public async Task<PagedResult<MembershipDto>> GetMembershipDataListPagedAsync(
    string? searchText,
    int? userId,
    int? membershipId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var query = _membership.GetMembershipDataQueryable(searchText, userId, membershipId, isActive);

            var totalCount = await query.CountAsync(ct);
            List<Membership> memberships;

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                memberships = await query
                    .OrderByDescending(m => m.MembershipId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {
                memberships = await query
                    .OrderByDescending(m => m.MembershipId)
                    .ToListAsync(ct);
            }

            // collect reasonIds for audit logs
            var reasonIds = memberships
                .Where(m => m.ReasonId.HasValue)
                .Select(m => m.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _audit.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            var result = memberships.Select(m => new MembershipDto
            {
                MembershipId = m.MembershipId,
                IsMember = m.IsMember,
                Name = m.Name,
                MembershipNo = m.MembershipNo,
                Category = m.Category,
                SubCategory = m.SubCategory,
                Status = m.Status,
                MembershipFrom = m.MembershipFrom,
                MembershipTenureYears = m.MembershipTenureYears,
                MembershipTenureMonths = m.MembershipTenureMonths,
                Notes = m.Notes,
                CreatedAt = m.CreatedAt,
                EditedAt = m.EditedAt,
                CreatedBy = m.CreatedBy,
                EditedBy = m.EditedBy,
                UserId = m.UserId,
                IsActive = m.IsActive,

                CreatedByName = m.CreatedByNavigation?.UserName ?? string.Empty,
                EditedByName = m.EditedByNavigation?.UserName ?? string.Empty,

                ReasonId = m.ReasonId,
                ReasonName = m.ReasonId.HasValue && reasonDict.TryGetValue(m.ReasonId.Value, out var reasonName)
                    ? reasonName??string.Empty
                    : string.Empty,

                StatusId = m.StatusId?? throw new Exception("Pending status not found in the system."),
                StatusName = m.StatusNavigation?.StatusAction ?? string.Empty
            });

            return new PagedResult<MembershipDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> UpdateMembershipStatus(int membershipId, int statusId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(membershipId, nameof(membershipId));
            Guard.Positive(statusId, nameof(statusId));

            var entity = await _membership.GetByIdAsync(membershipId, ct)
                        ?? throw new KeyNotFoundException($"Membership {membershipId} not found.");
            var statusExists = await _statusRepository.ExistsAsync(statusId, ct);
            if (!statusExists)
                throw new ArgumentException($"Status with ID {statusId} not found.", nameof(statusId));
            if (entity.StatusId == statusId)
            {
                AppLogger.Info($"Membership.UpdateMembershipStatus | No change needed - Status already {statusId} for Id={membershipId}");
                return true; // No update needed
            }
            var oldStatusId = entity.StatusId;
            var oldValue = JsonSerializer.Serialize(ToAuditObject(entity));
            entity.StatusId = statusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _membership.UpdateAsync(entity, ct);
            var auditMessage = $"Membership status changed from {oldStatusId?.ToString() ?? "null"} to {statusId}";
            var auditId = await _audit.AddAsync(
               TableConstants.Membership,
                entity.MembershipId.ToString(),
                oldValue,
                ToAuditObject(entity),
                auditMessage,
                userId,
                ct);

            entity.ReasonId = auditId;
            await _membership.UpdateAsync(entity, ct);

            AppLogger.Info($"Membership.UpdateMembershipStatus | Id={membershipId} Status={statusId} User={userId}");
            return true;
        }

        

        //public async Task<List<PendingApprovalDto>> GetPendingMembershipsAsync(CancellationToken ct = default)
        //{
        //    var statusObj = await _statusRepository.GetStatusByAction("Pending", ct);
        //    var checkListObj = await _masterRepo.GetApproveCheckListByAction("Membership", ct);
        //    var pendingList = await _membership.GetMembershipDataQueryable(null, null, null, null)
        //        .Where(l => l.StatusId == statusObj.StatusId)
        //        .OrderByDescending(l => l.MembershipId)
        //        .ToListAsync(ct);

        //    return pendingList.Select(l => new PendingApprovalDto
        //    {
        //        RecordId = l.MembershipId,
        //        CreatedDate = (DateTime)l.CreatedAt,
        //        ChecklistId = checkListObj.ApproveCheckListId,
        //        ChecklistName = checkListObj.CheckListName,
        //        UserId = (int)l.UserId,
        //        EmployeeCode = l.User?.EmployeeCode ?? string.Empty,
        //        EmployeeName = l.User?.UserName ?? string.Empty,
        //        StatusId = (int)l.StatusId,
        //        StatusName = l.StatusNavigation?.StatusAction ?? string.Empty
        //    }).ToList();
        //}
        public async Task<List<PendingApprovalDto>> GetPendingMembershipsAsync(CancellationToken ct = default)
        {
            var statusObj = await _statusRepository.GetStatusByAction("Pending", ct);
            var checkListObj = await _masterRepo.GetApproveCheckListByAction("Membership", ct);
            if(statusObj==null)
                throw new Exception("Pending status not found in the system.");
            var pendingList = await _membership.GetMembershipDataQueryable(null, null, null, null)
                .Where(l => l.StatusId == statusObj.StatusId)
                .OrderByDescending(l => l.MembershipId)
                .ToListAsync(ct);

            var result = new List<PendingApprovalDto>();

            foreach (var l in pendingList)
            {
               
                if (l.CreatedAt == null)
                    throw new InvalidOperationException($"CreatedAt cannot be null for MembershipId: {l.MembershipId}");

                if (l.UserId == null)
                    throw new InvalidOperationException($"UserId cannot be null for MembershipId: {l.MembershipId}");

                if (l.StatusId == null)
                    throw new InvalidOperationException($"StatusId cannot be null for MembershipId: {l.MembershipId}");

                result.Add(new PendingApprovalDto
                {
                    RecordId = l.MembershipId,
                    CreatedDate = l.CreatedAt.Value,
                    ChecklistId = checkListObj.ApproveCheckListId,
                    ChecklistName = checkListObj.CheckListName,
                    UserId = l.UserId.Value,
                    EmployeeCode = l.User?.EmployeeCode ?? string.Empty,
                    EmployeeName = l.User?.UserName ?? string.Empty,
                    StatusId = l.StatusId.Value,
                    StatusName = l.StatusNavigation?.StatusAction ?? string.Empty
                });
            }

            return result;
        }


    }
}
