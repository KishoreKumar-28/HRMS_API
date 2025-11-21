using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserOnboarding
{
    public class PreofferApprovalService : IPreofferApprovalService
    {
        private readonly IPreofferApproval _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserManagement _userManagement;
        private readonly IEmailSender _emailSender;

        public PreofferApprovalService(
            IPreofferApproval repo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser,
            IUserManagement userManagement,
            IEmailSender emailSender)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
            _userManagement = userManagement;
            _emailSender = emailSender;
        }

        #region Create

        public async Task<long> CreatePreofferApprovalAsync(PreofferApproval entity, CancellationToken ct)
        {
            if (entity == null)
                throw new System.ArgumentNullException(nameof(entity));

            if (entity.PreofferEmpDocId <= 0)
                throw new System.ArgumentException("PreofferEmpDocId is required.", nameof(entity.PreofferEmpDocId));

            entity.CreatedBy = _currentUser.UserIdInt();
            entity.CreatedAt = System.DateTime.UtcNow;
            entity.IsActive = true;

            var id = await _repo.AddAsync(entity, ct);

            // audit
            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferApproval),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditApprovalObject(entity)),
                "Created new Preoffer Approval",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            
            return id;
        }

        #endregion

        #region Update

        public async Task UpdatePreofferApprovalAsync(PreofferApproval entity, CancellationToken ct)
        {
            if (entity == null)
                throw new System.ArgumentNullException(nameof(entity));

            if (entity.PreofferApprovalId <= 0)
                throw new System.ArgumentException("PreofferApprovalId is required.", nameof(entity.PreofferApprovalId));

            var existing = await _repo.GetByIdAsync(entity.PreofferApprovalId, ct)
                ?? throw new KeyNotFoundException($"PreofferApproval ID {entity.PreofferApprovalId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditApprovalObject(existing));

            // apply changes - keep only fields you allow to change
            //existing.ApprovalStatusId = entity.ApprovalStatusId;
            //existing.ApprovalDate = entity.ApprovalDate;
            existing.EditedBy = _currentUser.UserIdInt();
            existing.EditedAt = System.DateTime.UtcNow;
            existing.IsActive = entity.IsActive;
            existing.Comments = entity.Comments;
            await _repo.UpdateAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferApproval),
                existing.PreofferApprovalId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditApprovalObject(existing)),
                "Updated Preoffer Approval",
                _currentUser.UserIdInt(),
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);

            
        }

        #endregion

        #region Deactivate

        public async Task<bool> DeactivatePreofferApprovalAsync(long id, string reason, CancellationToken ct)
        {
            if (id <= 0)
                throw new System.ArgumentException("Invalid PreofferApprovalId.", nameof(id));

            var userId = _currentUser.UserIdInt();
            if (userId <= 0)
                throw new System.ArgumentException("Invalid EditedBy user.");

            var existing = await _repo.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PreofferApproval ID {id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditApprovalObject(existing));

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = System.DateTime.UtcNow;

            await _repo.UpdateAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferApproval),
                existing.PreofferApprovalId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditApprovalObject(existing)),
                string.IsNullOrWhiteSpace(reason) ? "Deactivated Preoffer Approval" : reason,
                userId,
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);

            return true;
        }

        #endregion

        #region Get Methods (pass-through / mapping)

        public async Task<List<PreofferApprovalDto>> GetPreofferApprovalsListAsync(
    long? preofferEmpDocId = null,
    long? preofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default)
        {
            var entities = await _repo.GetPreofferApprovalsListAsync(preofferEmpDocId, preofferApprovalId, isActive, companyId, ct);

            return entities.Select(MapToDto).ToList();
        }

        private static PreofferApprovalDto MapToDto(PreofferApproval e)
        {
            if (e == null) return new PreofferApprovalDto();

            var empDoc = e.PreofferEmpDoc;
            var compDoc = empDoc?.PreofferCompanyDoc;
            var docType = compDoc?.DocumentType;

            return new PreofferApprovalDto
            {
                PreofferApprovalId = e.PreofferApprovalId,
                PreofferEmpDocId = e.PreofferEmpDocId,
                PreofferCompanyDocId = empDoc?.PreofferCompanyDocId ?? 0,
                UserId = empDoc?.UserId ?? 0,
                UserName = empDoc?.User?.UserName ?? string.Empty,
                EmployeeCode = empDoc?.User?.EmployeeCode ?? string.Empty,
                DocStatusId = empDoc?.DocStatusId ?? 0,
                DocStatusName = empDoc?.DocStatus?.StatusAction ?? string.Empty,
                DocumentTypeId = docType?.DocumentTypeId ?? 0,
                DocumentTypeName = docType?.DocumentTypeName ?? string.Empty,
                FilePath = empDoc?.FilePath ?? string.Empty,
                //ApprovalStatusId = (int)e.ApprovalStatusId,
                //ApprovalStatusName = e.ApprovalStatus?.StatusAction ?? string.Empty,
                //ApprovalDate = e.ApprovalDate,

                CreatedBy = e.CreatedBy,
                CreatedByName = e.CreatedByNavigation?.UserName,
                CreatedAt = e.CreatedAt,

                EditedBy = e.EditedBy,
                EditedByName = e.EditedByNavigation?.UserName,
                EditedAt = e.EditedAt,

                IsActive = e.IsActive,
                ReasonId = e.ReasonId
            };
        }

       
        public async Task<List<PreofferApprovalAllUsersDto>> GetPreofferApprovalsAllUsersListAsync(Guid companyId, CancellationToken ct = default)
        {
            var entities = await _repo.GetPreofferApprovalsAllAsync(companyId, ct);
            //return entities.Select(e => new PreofferApprovalAllUsersDto
            //{          
            //    UserId = e.PreofferEmpDoc?.UserId ?? 0,
            //    UserName = e.PreofferEmpDoc?.User?.UserName ?? string.Empty,
            //    EmployeeCode= e.PreofferEmpDoc?.User?.EmployeeCode ?? string.Empty,
            //    StatusId = (int)e.StatusId,
            //    StatusName = e.Status?.StatusAction ?? string.Empty,
            //    StatusDate = e.StatusDate,            
            //}).ToList();

            var grouped = entities
       .GroupBy(e => new
       {
           UserId = e.PreofferEmpDoc?.UserId ?? 0,
           // If StatusDate is nullable, use HasValue ? .Value.Date : a fallback date (here DateTime.MinValue)
           StatusDate = e.StatusDate.HasValue ? e.StatusDate.Value.Date : DateTime.MinValue.Date
       })
       .Select(g =>
       {
           // pick the record with the latest (time-aware) StatusDate inside the same calendar date
           var latestForDay = g.OrderByDescending(x => x.StatusDate).First();

           return new PreofferApprovalAllUsersDto
           {
               UserId = g.Key.UserId,
               UserName = latestForDay.PreofferEmpDoc?.User?.UserName ?? string.Empty,
               EmployeeCode = latestForDay.PreofferEmpDoc?.User?.EmployeeCode ?? string.Empty,
               StatusId = (int)latestForDay.StatusId,
               StatusName = latestForDay.Status?.StatusAction ?? string.Empty,
            
               StatusDate = g.Key.StatusDate
           };
       })
       .OrderBy(x => x.UserName)
       .ThenBy(x => x.StatusDate)
       .ToList();

            return grouped;
        }

        public async Task<List<PreofferApprovalAllUsersDto>> GetPreofferApprovalUserAsync(int userId,CancellationToken ct = default)
        {
            var entities = await _repo.GetPreofferApprovalsUsersAsync(userId, ct);
            if(entities == null || entities.Count == 0)
            {
                return new List<PreofferApprovalAllUsersDto>();
            }
            return entities.Select(e => new PreofferApprovalAllUsersDto
            {
                UserId = e.PreofferEmpDoc?.UserId ?? 0,
                UserName = e.PreofferEmpDoc?.User?.UserName ?? string.Empty,
                EmployeeCode = e.PreofferEmpDoc?.User?.EmployeeCode ?? string.Empty,
                StatusId = (int)e.StatusId,
                StatusName = e.Status?.StatusAction ?? string.Empty,
                StatusDate = e.StatusDate,
            }).ToList();

        }

        public Task<PreofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default)
        {
            return _repo.GetByIdAsync(approvalId, ct);
        }

      

        public Task<bool> ExistsAsync(long preofferEmpDocId, CancellationToken ct = default)
        {
            return _repo.ExistsAsync(preofferEmpDocId, ct);
        }


        #endregion

        #region Helpers

        private static object ToAuditApprovalObject(PreofferApproval entity)
        {
            return new
            {
                entity.PreofferApprovalId,
                entity.PreofferEmpDocId,
                //entity.ApprovalDate,
                //entity.ApprovalStatusId,
                //ApprovalStatusName = entity.ApprovalStatus?.StatusAction ?? string.Empty,
                entity.IsActive,
                entity.CreatedBy,
                CreatedByName = entity.CreatedByNavigation?.UserName ?? string.Empty,
                entity.CreatedAt,
                entity.EditedBy,
                EditedByName = entity.EditedByNavigation?.UserName ?? string.Empty,
                entity.EditedAt,
                entity.ReasonId,
                entity.Comments
            };
        }

       

        #endregion
    }
}
