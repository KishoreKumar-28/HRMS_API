using HRMS_Application.Interfaces.EmployeeBankInfoService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.EmployeeBankInfoRepository;
using HRMS_Infrastructure.Interfaces.Audit;
using System.Text.Json;

namespace HRMS_Application.Services.EmployeeBankInfoService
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
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct)
                                ?? throw new InvalidOperationException("Pending status not configured.");

            var entity = new EmployeeBankInfo
            {
                UserId = userId,
                EffectiveDate = dto.EffectiveDate,
                PaymentTransaction = dto.PaymentTransaction,
                Ifsccode = dto.Ifsccode,
                BranchName = dto.BranchName,
                BankAccountName = dto.BankAccountName,
                BankAccountNo = dto.BankAccountNo,
                AccountName = dto.AccountName,
                AttachmentFilePath = dto.AttachmentFilePath,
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
                JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true }),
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

            var oldValue = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });

            entity.EffectiveDate = dto.EffectiveDate;
            entity.PaymentTransaction = dto.PaymentTransaction;
            entity.Ifsccode = dto.Ifsccode;
            entity.BranchName = dto.BranchName;
            entity.BankAccountName = dto.BankAccountName;
            entity.BankAccountNo = dto.BankAccountNo;
            entity.AccountName = dto.AccountName;
            entity.AttachmentFilePath = dto.AttachmentFilePath;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeBankInfo,
                entity.BankInfoId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true }),
                "Employee Bank Info Updated",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeBankInfoService.UpdateEmployeeBankInfo | Id={dto.BankInfoId} User={userId}");
        }

        public Task<IEnumerable<EmployeeBankInfo>> GetEmployeeBanksByStatus(int? bankInfoId, int statusId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(statusId, nameof(statusId));
            return _repo.GetByStatusAsync(statusId, bankInfoId, userId, ct);
        }

        public Task<IEnumerable<EmployeeBankInfo>> GetEmployeeBankInfos(int userId, int? bankInfoId, CancellationToken ct = default)
        {
            return _repo.GetByUserAsync(userId, bankInfoId, ct);
        }

        public async Task DeleteEmployeeBankInfo(int bankInfoId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(bankInfoId, nameof(bankInfoId));

            var entity = await _repo.GetByIdAsync(bankInfoId, ct)
                         ?? throw new KeyNotFoundException("Bank info not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own Bank Info.");

            var oldValue = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeBankInfo,
                entity.BankInfoId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true }),
                "Employee Bank Info Deleted",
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

            var oldValue = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });

            entity.StatusId = statusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeBankInfo,
                entity.BankInfoId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true }),
                $"Employee Bank Info Status Updated to {statusId}",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeBankInfoService.UpdateEmployeeBankStatus | Id={bankInfoId} Status={statusId} User={userId}");
        }
    }
}
