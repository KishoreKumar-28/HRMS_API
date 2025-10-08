using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using System.Text.Json;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository;
using HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService;

namespace HRMS_Application.Services.UserManagement.EmployeeBankInfoService
{
    public sealed class EmployeeBankInfoService : IEmployeeBankInfoService
    {
        private readonly IEmployeeBankInfoRepository _repo;
        private readonly IAuditRepository _audit;

        public EmployeeBankInfoService(IEmployeeBankInfoRepository repo, IAuditRepository audit)
        {
            _repo = repo;
            _audit = audit;
        }

        public async Task AddEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken ct = default)
        {           
            Guard.Positive(userId, nameof(userId));

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct)
                                ?? throw new InvalidOperationException("Pending status not configured.");

            var entity = new EmployeeBankInfo
            {
                UserId = dto.UserId,
                EffectiveDate = dto.EffectiveDate,
                PaymentTransaction = dto.PaymentTransaction,
                Ifsccode = dto.Ifsccode,
                BranchName = dto.BranchName,
                BankAccountName = dto.BankAccountName,
                BankAccountNo = dto.BankAccountNo,
                AccountName = dto.AccountName,
                AttachmentFilePath = dto.AttachmentFilePath,
                AttachmentFilePathName = dto.AttachmentFilePathName,
                StatusId = pendingStatus.StatusId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                IsActive = true
            };

            await _repo.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeBankInfo,
                entity.BankInfoId.ToString(),
                null,
                entity,
                "New Employee Bank Info Added",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeBankInfoService.AddEmployeeBankInfo | User={userId} Bank={dto.BankAccountNo}");
        }

        public async Task UpdateEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.BankInfoId, nameof(dto.BankInfoId));

            var entity = await _repo.GetByIdAsync((int)dto.BankInfoId, ct)
                         ?? throw new KeyNotFoundException("Bank info not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only update your own Bank Info.");

            var oldValue = entity;

            entity.EffectiveDate = dto.EffectiveDate;
            entity.PaymentTransaction = dto.PaymentTransaction;
            entity.Ifsccode = dto.Ifsccode;
            entity.BranchName = dto.BranchName;
            entity.BankAccountName = dto.BankAccountName;
            entity.BankAccountNo = dto.BankAccountNo;
            entity.AccountName = dto.AccountName;
            entity.AttachmentFilePath = dto.AttachmentFilePath;
            entity.AttachmentFilePathName = dto.AttachmentFilePathName;
            entity.EditedBy = userId;
            entity.UserId = dto.UserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeBankInfo,
                entity.BankInfoId.ToString(),
                oldValue,
                entity,
                dto.ReasonToEdit ?? "Employee Bank Info Updated",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeBankInfoService.UpdateEmployeeBankInfo | Id={dto.BankInfoId} User={userId}");
        }
               

        public async Task DeleteEmployeeBankInfo(int bankInfoId, int userId, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(bankInfoId, nameof(bankInfoId));

            var entity = await _repo.GetByIdAsync(bankInfoId, ct)
                         ?? throw new KeyNotFoundException("Bank info not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own Bank Info.");

            var oldValue = entity;

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeBankInfo,
                entity.BankInfoId.ToString(),
                oldValue,
                entity,
                string.IsNullOrWhiteSpace(reasonText) ? "Employee Bank Info Deleted" : reasonText,
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Warn($"EmployeeBankInfoService.DeleteEmployeeBankInfo | Id={bankInfoId} User={userId}");
        }

        public async Task UpdateEmployeeBankStatus(int bankInfoId, int statusId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(bankInfoId, nameof(bankInfoId));
            Guard.Positive(statusId, nameof(statusId));

            var entity = await _repo.GetByIdAsync(bankInfoId, ct)
                         ?? throw new KeyNotFoundException("Bank info not found.");

            var oldValue = entity;

            entity.StatusId = statusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeBankInfo,
                entity.BankInfoId.ToString(),
                oldValue,
                entity,
                $"Employee Bank Info Status Updated to {statusId}",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeBankInfoService.UpdateEmployeeBankStatus | Id={bankInfoId} Status={statusId} User={userId}");
        }

        // for Hr and own user 
        public async Task<PagedResult<EmployeeBankInfoGetDto>> GetEmployeeBankInfosAsync(
            int userId,
            int? bankInfoId = null,
            int? targetUserId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            Guid? companyId = null,
            short? branchId = null,
            CancellationToken ct = default)
        {
            var (entities, totalCount) = await _repo.GetEmployeeBankByUserAsync(
                userId, bankInfoId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, ct);

            var dtos = entities.Select(b => new EmployeeBankInfoGetDto
            {
                BankInfoId = b.BankInfoId,
                UserId = b.UserId,
                EffectiveDate = b.EffectiveDate,
                PaymentTransaction = b.PaymentTransaction,
                Ifsccode = b.Ifsccode,
                BranchName = b.BranchName,
                BankAccountName = b.BankAccountName,
                BankAccountNo = b.BankAccountNo,
                AccountName = b.AccountName,
                AttachmentFilePath = b.AttachmentFilePath,
                AttachmentFilePathName = b.AttachmentFilePathName,
                StatusId = b.StatusId,
                StatusName = b.Status?.StatusAction,
                CreatedAt = b.CreatedAt,
                EditedAt = b.EditedAt,
                IsActive = b.IsActive,
                CreatedByUserName = b.CreatedByNavigation?.UserName,
                EditedByUserName = b.EditedByNavigation?.UserName
            });

            return new PagedResult<EmployeeBankInfoGetDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
    }
}
