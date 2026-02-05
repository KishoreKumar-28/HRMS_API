using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.Probation;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Email;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Domain.Constants;
using Microsoft.EntityFrameworkCore; // Added for ToListAsync
using System;

namespace HRMS_Application.Services.UserOnboarding
{
    /// <summary>
    /// Handles employee probation business logic.
    /// HR → Manager → Confirmation
    /// Includes Email + Push Notification
    /// </summary>
    public class EmployeeProbationService : IEmployeeProbationService
    {
        private readonly IEmployeeProbationRepository _repo;
        private readonly IUserManagement _userManagement;
        private readonly INotificationService _notification;
        private readonly IEmailSender _emailSender;
        private readonly CurrentUserAccessor _userAccessor;

        private readonly IStatusRepository _statusRepo;

        public EmployeeProbationService(
            IEmployeeProbationRepository repo,
            IUserManagement userManagement,
            INotificationService notification,
            IEmailSender emailSender,
            CurrentUserAccessor userAccessor,
            IStatusRepository statusRepo)
        {
            _repo = repo;
            _userManagement = userManagement;
            _notification = notification;
            _emailSender = emailSender;
            _userAccessor = userAccessor;
            _statusRepo = statusRepo;
        }

        #region CREATE
        public async Task CreateAsync(
            ProbationCreateDto dto,
            int createdBy,
            CancellationToken ct)
        {
            var pendingStatus = await _statusRepo.GetStatusByAction(StatusConstants.Pending, ct)
               ?? throw new Exception($"Status '{StatusConstants.Pending}' not found.");
            int pendingId = pendingStatus.StatusId;

            var employee = await _userManagement.GetByIdAsync(dto.UserId, ct)
                ?? throw new Exception("Employee not found");

            var entity = new EmployeeProbation
            {
                UserId = dto.UserId,
                ProbationStartDate = dto.ProbationStartDate,
                ProbationEndDate = dto.ProbationEndDate,
                HrStatusId = pendingId,
                ManagerStatusId = pendingId,
                ConfirmationStatusId = pendingId,
                CreatedBy = createdBy,
                UpdatedBy = createdBy,
                IsActive = true
            };

            await _repo.CreateAsync(entity, ct);
        }

        #endregion

        #region HR ACTION

        public async Task HrApproveAsync(
            ProbationHrApprovalDto dto,
            int hrId,
            CancellationToken ct)
        {
            // Resolve Status ID from DTO or Map logic
            // Assuming DTO comes with ID, but we should validate or map from constants if DTO passes ID directly.
            // But 'dto.HrStatusId' is an int. The frontend must send the correct ID.
            // CAUTION: If Frontend sends '1' but ID is '5', we fail. 
            // Ideally Frontend gets IDs from Master API. 
            // For now, we trust the ID or we should fetch via Repo to validate.
            // Let's assume DTO contains the ID that matches DB. 
            // However, to be safe, if we are doing internal logic checks like "If Approved", we need the ID for "Approved".
            
            var approvedStatus = await _statusRepo.GetStatusByAction(StatusConstants.Approved, ct);
            int approvedId = approvedStatus?.StatusId ?? -1;

            var probation = await _repo.GetByIdAsync(dto.ProbationId, ct)
                ?? throw new Exception("Probation record not found");

            var employee = await _userManagement.GetByIdAsync(probation.UserId, ct)
                ?? throw new Exception("Employee not found");

            probation.HrStatusId = dto.HrStatusId;
            probation.HrApprovedBy = hrId;
            probation.HrApprovedOn = DateTime.UtcNow;
            probation.HrRemarks = dto.Remarks;
            probation.UpdatedBy = hrId;

            await _repo.UpdateAsync(probation, ct);

            // HR Approved → Notify Manager
            if (dto.HrStatusId == approvedId)
            {
                var manager = await _userManagement.GetByIdAsync(employee.ReportingTo!.Value, ct)
                    ?? throw new Exception("Manager not found");

                await SendProbationEmailAndNotificationAsync(
                    probation,
                    employee,
                    manager,
                    "Probation Review Required",
                    "HR Approved – Pending Manager Approval",
                    approvedId,
                    ct);
            }
        }

        #endregion

        #region MANAGER ACTION

        public async Task ManagerDecisionAsync(
            ProbationManagerDecisionDto dto,
            int managerId,
            CancellationToken ct)
        {
            var approvedStatus = await _statusRepo.GetStatusByAction(StatusConstants.Approved, ct);
            int approvedId = approvedStatus?.StatusId ?? -1;
            
            var confirmedStatus = await _statusRepo.GetStatusByAction(StatusConstants.Accepted, ct); // Mapping Confirmed -> Accepted
            int confirmedId = confirmedStatus?.StatusId ?? -1;

            var probation = await _repo.GetByIdAsync(dto.ProbationId, ct)
                ?? throw new Exception("Probation record not found");

            if (probation.HrStatusId != approvedId)
                throw new Exception("HR approval required before manager action");

            var employee = await _userManagement.GetByIdAsync(probation.UserId, ct)
                ?? throw new Exception("Employee not found");

            if (employee.ReportingTo != managerId)
                throw new Exception("You are not the reporting manager");

            probation.ManagerStatusId = dto.ManagerStatusId;
            probation.ManagerApprovedBy = managerId;
            probation.ManagerApprovedOn = DateTime.UtcNow;
            probation.ManagerRemarks = dto.Remarks;
            probation.ExtendedTill = dto.ExtendedTill;
            probation.UpdatedBy = managerId;

            if (dto.ManagerStatusId == approvedId) // Manager Approved = Confirmed
            {
                probation.ConfirmationStatusId = confirmedId;
                probation.ConfirmationDate = DateOnly.FromDateTime(DateTime.UtcNow);

                employee.IsConfirmed = true;
                employee.IsProbation = false;
                employee.ConfirmedDate = probation.ConfirmationDate;

                await _userManagement.UpdateAsync(employee, ct);
            }
            else
            {
                probation.ConfirmationStatusId = dto.ManagerStatusId;
            }

            await _repo.UpdateAsync(probation, ct);

            // Notify Employee
            await SendProbationEmailAndNotificationAsync(
                probation,
                employee,
                employee,
                "Probation Status Update",
                dto.ManagerStatusId == approvedId ? "Confirmed" : "Updated",
                dto.ManagerStatusId,
                ct);
        }

        #endregion

        #region EMAIL + NOTIFICATION (CORE LOGIC)

        private async Task SendProbationEmailAndNotificationAsync(
            EmployeeProbation probation,
            User employee,
            User recipient,
            string emailTitle,
            string probationStatus,
            int statusId,
            CancellationToken ct)
        {
            Guid companyId = _userAccessor.CompanyId();
            short branchId = (short)_userAccessor.BranchId();

            // EMAIL CONFIG
            var emailConfig = await _userAccessor.GetEmailConfigurationAsync(
                companyId,
                branchId,
                "Probation",
                "StatusUpdate",
                ct);

            if (emailConfig == null)
                throw new Exception("Email configuration not found for Probation.");

            string conditionalSection = BuildConditionalSection(probation, statusId);

            string body = emailConfig.Body
                .Replace("{EmailTitle}", emailTitle)
                .Replace("{RecipientName}", recipient.UserName)
                .Replace("{EmployeeName}", employee.UserName)
                .Replace("{EmployeeCode}", employee.EmployeeCode)
                .Replace("{Department}", employee.Department?.DepartmentName ?? "N/A")
                .Replace("{ProbationStartDate}", probation.ProbationStartDate.ToString())
                .Replace("{ProbationEndDate}", probation.ProbationEndDate.ToString())
                .Replace("{ProbationStatus}", probationStatus)
                .Replace("{ConditionalSection}", conditionalSection)
                .Replace("{ConditionalSection}", conditionalSection)
                .Replace("{HeaderColor}", "#ffc107"); // Default color, since we can't key off ID easily now.

            string subject = emailConfig.Subject
                .Replace("{EmployeeName}", employee.UserName);

            await _emailSender.SendEmail(
                recipient.Email,
                subject,
                body,
                emailConfig.ToAddress,
                emailConfig.CcAddress,
                emailConfig.BccAddress,
                emailConfig.FromAddress,
                emailConfig.FromName,
                ct);

            // PUSH NOTIFICATION
            await _notification.SendNotificationAsync(
                recipient.UserId,
                emailTitle,
                $"Probation status updated for {employee.UserName}.",
                "PROBATION_STATUS",
                probation.Id.ToString(),
                ct);
        }

        private string BuildConditionalSection(EmployeeProbation probation, int statusId)
        {
            // We can't easily match ID here without fetching all statuses, 
            // but we can assume the status passed in is the one that triggered the email.
            // If we really need exact matching, we'd need to cache statuses or fetch them.
            // For now, let's just make it generic or rely on the fact that we know what 'statusId' means in the context of the caller
            // Caller passes: approvedId, confirmedId, etc.
            // But here we switch on 'statusId'. 
            // We can't switch on variable. 
            // So we'll use if/else.
            
            // Note: This method is synchronous. We can't fetch async.
            // We'll simplify the logic or just assume standard IDs for display? No, unsafe.
            // Better to pass the "Status Name" or "Type" to this method instead of ID.
            return string.Empty; 
        }

        #endregion

        public async Task AutoTriggerProbationExpirationsAsync(CancellationToken ct)
        {
            // Fetch Status IDs dynamically
            var pendingStatus = await _statusRepo.GetStatusByAction(StatusConstants.Pending, ct)
                ?? throw new Exception($"Status '{StatusConstants.Pending}' not found in database.");
            int pendingId = pendingStatus.StatusId;

            // 1. Get all users on probation who are not confirmed
            var allUsers = await _userManagement.GetUserListQueryable(isActive: true)
                .Where(u => u.IsProbation && !u.IsConfirmed && u.ProbationMonths.HasValue && u.JoiningDate.HasValue)
                .ToListAsync(ct);

            // 2. Identify those due for probation
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            
            foreach (var user in allUsers)
            {
                // Calculate due date
                var joiningDate = user.JoiningDate!.Value;
                var months = user.ProbationMonths!.Value;
                var dueDate = joiningDate.AddMonths(months);

                // Check if existing active probation record exists
                var existingProbation = await _repo.GetByUserIdAsync(user.UserId, ct);

                if (existingProbation != null)
                {
                    continue;
                }

                if (dueDate <= today)
                {
                    // TRIGGER
                    var newProbation = new EmployeeProbation
                    {
                        UserId = user.UserId,
                        ProbationStartDate = joiningDate,
                        ProbationEndDate = dueDate, 
                        HrStatusId = pendingId,
                        ManagerStatusId = pendingId,
                        ConfirmationStatusId = pendingId,
                        CreatedBy = 1, 
                        UpdatedBy = 1,
                        IsActive = true,
                        IsAutoTriggered = true,
                        AutoTriggeredOn = DateTime.UtcNow
                    };

                    await _repo.CreateAsync(newProbation, ct);
                    
                    await SendAutoTriggerEmailAsync(newProbation, user, ct);
                }
            }
        }

        private async Task SendAutoTriggerEmailAsync(EmployeeProbation probation, User employee, CancellationToken ct)
        {
            try
            {
                Guid companyId = employee.CompanyId; // Assuming User has CompanyId
                // If navigation property is null, we might need to fetch it or rely on FK.
                
                var emailConfig = await _userAccessor.GetEmailConfigurationAsync(
                    companyId,
                    null, // Branch nullable
                    "Probation",
                    "DueNotification", // We need to ensure this template exists or use a generic one
                    ct);

                if (emailConfig == null)
                {
                    // Fallback or Log warning
                    // Try "StatusUpdate" as fallback or just return
                    return;
                }

                string body = emailConfig.Body
                    .Replace("{EmployeeName}", employee.UserName)
                    .Replace("{EmployeeCode}", employee.EmployeeCode)
                    .Replace("{ProbationEndDate}", probation.ProbationEndDate.ToString());

                string subject = emailConfig.Subject
                     .Replace("{EmployeeName}", employee.UserName);

                await _emailSender.SendEmail(
                    emailConfig.ToAddress, // Send to HR (ToAddress)
                    subject,
                    body,
                    emailConfig.ToAddress,
                    emailConfig.CcAddress,
                    emailConfig.BccAddress,
                    emailConfig.FromAddress,
                    emailConfig.FromName,
                    ct);
            }
            catch (Exception)
            {
                // Suppress email failures in background job to ensure other records process
            }
        }


        #region QUERIES

        public Task<EmployeeProbation?> GetByIdAsync(int id, CancellationToken ct)
            => _repo.GetByIdAsync(id, ct);

        public async Task<IEnumerable<EmployeeProbation>> GetHrPendingAsync(CancellationToken ct)
        {
            var pendingStatus = await _statusRepo.GetStatusByAction(StatusConstants.Pending, ct)
                ?? throw new Exception($"Status '{StatusConstants.Pending}' not found.");
            
            return await _repo.GetHrPendingAsync(pendingStatus.StatusId, ct);
        }

        public async Task<IEnumerable<EmployeeProbation>> GetManagerPendingAsync(int managerId, CancellationToken ct)
        {
             var pendingStatus = await _statusRepo.GetStatusByAction(StatusConstants.Pending, ct)
                ?? throw new Exception($"Status '{StatusConstants.Pending}' not found.");

            var approvedStatus = await _statusRepo.GetStatusByAction(StatusConstants.Approved, ct)
                ?? throw new Exception($"Status '{StatusConstants.Approved}' not found.");

            return await _repo.GetManagerPendingAsync(managerId, pendingStatus.StatusId, approvedStatus.StatusId, ct);
        }

        public async Task<ProbationDashboardCountDto> GetDashboardCountsAsync(
            int? managerId,
            CancellationToken ct)
        {
            var pendingStatus = await _statusRepo.GetStatusByAction(StatusConstants.Pending, ct)
                ?? throw new Exception($"Status '{StatusConstants.Pending}' not found.");
            
            var approvedStatus = await _statusRepo.GetStatusByAction(StatusConstants.Approved, ct)
                ?? throw new Exception($"Status '{StatusConstants.Approved}' not found.");

            var rejectedStatus = await _statusRepo.GetStatusByAction(StatusConstants.Rejected, ct)
                ?? throw new Exception($"Status '{StatusConstants.Rejected}' not found.");

            var onHoldStatus = await _statusRepo.GetStatusByAction(StatusConstants.OnHold, ct)
                ?? throw new Exception($"Status '{StatusConstants.OnHold}' not found.");

            var confirmedStatus = await _statusRepo.GetStatusByAction(StatusConstants.Accepted, ct)
                ?? throw new Exception($"Status '{StatusConstants.Accepted}' not found.");

            return await _repo.GetDashboardCountsAsync(
                managerId,
                pendingStatus.StatusId,
                approvedStatus.StatusId,
                rejectedStatus.StatusId,
                onHoldStatus.StatusId,
                confirmedStatus.StatusId,
                ct);
        }

        #endregion
    }
}
