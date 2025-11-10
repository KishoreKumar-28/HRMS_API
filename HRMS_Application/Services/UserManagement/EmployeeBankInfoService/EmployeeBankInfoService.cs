using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace HRMS_Application.Services.UserManagement.EmployeeBankInfoService
{
    public sealed class EmployeeBankInfoService : IEmployeeBankInfoService
    {
        private readonly IEmployeeBankInfoRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _user;
        private readonly INotificationService _notificationService;
        private readonly IUserManagementService _userRepo;

        public EmployeeBankInfoService(IEmployeeBankInfoRepository repo, IAuditRepository audit, CurrentUserAccessor currentUserAccessor, INotificationService notificationService, IUserManagementService userManagementService)
        {
            _repo = repo;
            _audit = audit;
            _user = currentUserAccessor;
            _notificationService = notificationService;
            _userRepo = userManagementService;
        }

        public async Task AddEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken ct = default)
        {           
            Guard.Positive(userId, nameof(userId));

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            dto.BankAccountName = dto.BankAccountName?.Trim();
            dto.BranchName = dto.BranchName?.Trim();
            dto.BankAccountNo = dto.BankAccountNo?.Trim();
            dto.Ifsccode = dto.Ifsccode?.Trim();
            dto.AccountName = dto.AccountName?.Trim();

            if (string.IsNullOrWhiteSpace(dto.BankAccountName))
                throw new ValidationException("Bank account name is required.");

            if (string.IsNullOrWhiteSpace(dto.BankAccountNo))
                throw new ValidationException("Bank account number is required.");

            if (string.IsNullOrWhiteSpace(dto.Ifsccode))
                throw new ValidationException("IFSC code is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.BankAccountName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Bank account name can only contain letters and spaces.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.BranchName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Branch name can only contain letters and spaces. Numbers or special characters are not allowed.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.BankAccountNo, @"^[0-9]{9,18}$"))
                throw new ValidationException("Bank account number must be between 9 and 18 digits.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Ifsccode, @"^[A-Z]{4}0[A-Z0-9]{6}$"))
                throw new ValidationException("Invalid IFSC code format.");
           
            bool exists = await _repo.EmployeeBankInfoExistsAsync(
                dto.UserId,
                dto.BankAccountName.Trim(),
                dto.BankAccountNo.Trim(),
                dto.Ifsccode.Trim(),
                ct);

            if (exists)
                throw new InvalidOperationException(
                    $"The bank account '{dto.BankAccountName}' with Account No '{dto.BankAccountNo}' and IFSC '{dto.Ifsccode}' already exists for this user.");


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

            var createdByUser = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Created by user not found.");

            var companyId = createdByUser.CompanyId;

            
            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeBankInfo, 
                ct
            );

            string notifTitle = config?.Title ?? "New Employee Bank Information Submitted";
            string notifMessage = config?.Description
                ?? $"{createdByUser.UserName} has submitted new bank details for HR verification.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            
            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.BankInfoId.ToString(),
                    ct
                );

                AppLogger.Info($"[AddEmployeeBankInfo] Notification sent to HR users for bank account '{dto.BankAccountNo}'.");
            }
            else
            {
                AppLogger.Warn("[AddEmployeeBankInfo] No HR users found for notification.");
            }

            AppLogger.Info($"[AddEmployeeBankInfo] Employee bank info added successfully. BankInfoId={entity.BankInfoId}");
        }

        public async Task UpdateEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.BankInfoId, nameof(dto.BankInfoId));

            var entity = await _repo.GetByIdAsync((int)dto.BankInfoId, ct)
                         ?? throw new KeyNotFoundException("Bank info not found.");

            if (string.IsNullOrWhiteSpace(dto.BankAccountName))
                throw new ValidationException("Bank account name is required.");

            if (string.IsNullOrWhiteSpace(dto.BankAccountNo))
                throw new ValidationException("Bank account number is required.");

            if (string.IsNullOrWhiteSpace(dto.Ifsccode))
                throw new ValidationException("IFSC code is required.");         

            if (!Regex.IsMatch(dto.BankAccountName.Trim(), @"^[A-Za-z\s]+$"))
                throw new ValidationException("Bank account name can only contain alphabets and spaces.");

            // Allow only numbers, with 6–18 digits for account number
            if (!Regex.IsMatch(dto.BankAccountNo.Trim(), @"^[0-9]{6,18}$"))
                throw new ValidationException("Bank account number must contain only digits (6–18 characters).");

            // IFSC: 4 letters + 0 + 6 alphanumeric digits (standard pattern)
            if (!Regex.IsMatch(dto.Ifsccode.Trim(), @"^[A-Z]{4}0[A-Z0-9]{6}$", RegexOptions.IgnoreCase))
                throw new ValidationException("Invalid IFSC code format. Example: HDFC0001234");

            bool exists = await _repo.EmployeeBankInfoExistsAsync(
                dto.UserId,
                dto.BankAccountName?.Trim(),
                dto.BankAccountNo?.Trim(),
                dto.Ifsccode?.Trim(),
                ct);

            if (exists &&
     !(entity.BankAccountName.Equals(dto.BankAccountName?.Trim(), StringComparison.OrdinalIgnoreCase) &&
       entity.BankAccountNo.Equals(dto.BankAccountNo?.Trim(), StringComparison.OrdinalIgnoreCase) &&
       entity.Ifsccode.Equals(dto.Ifsccode?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    $"A bank record with the same account name '{dto.BankAccountName}', account number '{dto.BankAccountNo}', and IFSC '{dto.Ifsccode}' already exists."
                );
            }

            var oldValue = entity;

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct)
                               ?? throw new InvalidOperationException("Pending status not configured.");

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
            entity.StatusId = pendingStatus.StatusId;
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

            var updatedByUser = await _userRepo.GetUserByIdAsync(userId, ct)
        ?? throw new KeyNotFoundException("Updated by user not found.");

            var companyId = updatedByUser.CompanyId;
            
            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeBankInfo,
                ct
            );

            string notifTitle = config?.Title ?? "Employee Bank Information Updated";
            string notifMessage = config?.Description
                ?? $"{updatedByUser.UserName} has updated their bank information for HR verification.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.BankInfoId.ToString(),
                    ct
                );

                AppLogger.Info($"[UpdateEmployeeBankInfo] Notification sent to HR users for updated bank info '{dto.BankAccountNo}'.");
            }
            else
            {
                AppLogger.Warn("[UpdateEmployeeBankInfo] No HR users found for notification.");
            }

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

            var newStatus = await _repo.GetStatusByIdAsync(statusId, ct)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct);
            var approvedStatus = await _repo.GetStatusByActionAsync("Approved", ct);
            var rejectedStatus = await _repo.GetStatusByActionAsync("Rejected", ct);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            
            if (entity.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // valid transition: Pending → Approved / Rejected
            }
            else if (entity.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // valid transition: Rejected → Approved
            }
            else if (entity.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The bank info is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {entity.StatusId} to {newStatus.StatusId}.");
            }
            
            var oldValue = JsonSerializer.Serialize(new
            {
                entity.BankInfoId,
                entity.StatusId,
                entity.EditedBy,
                entity.EditedAt
            });

            entity.StatusId = newStatus.StatusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(new
            {
                entity.BankInfoId,
                entity.StatusId,
                entity.EditedBy,
                entity.EditedAt
            });
            
            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeBankInfo,
                entity.BankInfoId.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Employee Bank Info",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);
            
            var bankOwner = await _userRepo.GetUserByIdAsync(entity.UserId, ct)
                ?? throw new KeyNotFoundException("Bank info owner not found.");

            var updatedBy = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Updated user not found.");

            var companyId = updatedBy.CompanyId;
            
            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeBankInfoHrApprove,
                ct
            );

            
            string notifTitle = config?.Title ?? $"Employee Bank Information {newStatus.StatusAction}";
            string notifMessage = config?.Description
                ?? $"Your bank account details have been {newStatus.StatusAction.ToLower()} by {updatedBy.UserName}.";
            string notifAction = config?.Action ?? NotificationActions.VIEW_PROFILE;
            
            await _notificationService.SendNotificationAsync(
                bankOwner.UserId,
                notifTitle,
                notifMessage,
                notifAction,
                entity.BankInfoId.ToString(),
                ct
            );

            AppLogger.Info($"[UpdateEmployeeBankStatus] Notification sent to {bankOwner.UserName} (UserId={bankOwner.UserId})");
            AppLogger.Info($"[UpdateEmployeeBankStatus] BankInfoId={bankInfoId}, Status={newStatus.StatusAction}, UpdatedBy={userId}");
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
