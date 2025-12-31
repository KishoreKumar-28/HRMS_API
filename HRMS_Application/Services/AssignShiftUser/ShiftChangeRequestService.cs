using HRMS_Application.Interfaces;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services
{
    public class ShiftChangeRequestService : IShiftChangeRequestService
    {
        private readonly IShiftChangeRequestRepo _repo;
        private readonly IEmailSender _emailSender;
        private readonly IUserManagement _userRepo;
        private readonly IAuditRepository _audit;
        private readonly INotificationService _notification;
        private readonly CurrentUserAccessor _userAccessor;
        private readonly IAttendancePunchService _attendanceService;
        private readonly string? APPROVE_REJECT_BASE_URL;

        public ShiftChangeRequestService(
            IShiftChangeRequestRepo repo,
            IEmailSender emailSender,
            IUserManagement userRepo,
            IAuditRepository audit,
            INotificationService notification,
            CurrentUserAccessor userAccessor,
            IAttendancePunchService attendanceService,
             IConfiguration config)
        {
            _repo = repo;
            _emailSender = emailSender;
            _userRepo = userRepo;
            _audit = audit;
            _notification = notification;
            _userAccessor = userAccessor;
            _attendanceService = attendanceService;
            APPROVE_REJECT_BASE_URL = config.GetValue<string>("Portal:ShiftApprovalUrl");
        }


        public async Task<ShiftChangeResponseDto> RequestShiftChangeAsync(
        ShiftChangeRequestDto dto,
        int currentUserId,
        CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.RequestedShiftId <= 0)
                throw new ArgumentException("RequestedShiftId is required.");

            // Validate that current and requested shifts are not the same
            if (dto.CurrentShiftId == dto.RequestedShiftId)
                throw new InvalidOperationException("Current shift and requested shift cannot be the same.");

            var exists = await _repo.ExistsAsync(dto.ShiftDate, cancellationToken);
            if (exists)
                throw new InvalidOperationException("A shift change request already exists for this date.");

            Guid companyId = _userAccessor.CompanyId();
            short branchId = (short)_userAccessor.BranchId();

            // Fetch the employee details
            var employee = await _userRepo.GetByIdAsync(currentUserId, cancellationToken)
                ?? throw new KeyNotFoundException("Employee not found.");

            // Get the manager's ID (reporting manager)
            var managerId = employee.ReportingTo ?? 0;
            if (managerId == 0)
                throw new InvalidOperationException("Employee does not have a reporting manager.");

            var manager = await _userRepo.GetByIdAsync(managerId, cancellationToken)
                ?? throw new KeyNotFoundException("Reporting manager not found.");

            // Create the ShiftChangeRequest entity
            var entity = new ShiftChangeRequest
            {
                UserId = currentUserId,
                CurrentShiftId = dto.CurrentShiftId,
                RequestedShiftId = dto.RequestedShiftId,
                ShiftDate = dto.ShiftDate,
                Reason = dto.Reason,
                Status = "Pending",
                CreatedBy = currentUserId,
                CreatedAt = DateTime.UtcNow,
                CompanyId = companyId,
                BranchId = branchId,
                ManagerId = managerId // Store the manager's ID here
            };

            // Add the entity to the repository
            await _repo.AddAsync(entity, cancellationToken);

            // Email notification logic...
            var emailConfig = await _userAccessor.GetEmailConfigurationAsync(
                companyId,
                null,
                ModuleConstants.RequestAssignShift,
                ModuleConstants.RequestShiftManagement,
                cancellationToken);

            if (emailConfig == null)
                throw new Exception("Email configuration not found for shift change module.");

            string approveUrl = $"{APPROVE_REJECT_BASE_URL}?requestId={entity.RequestId}&action=approve";
            string rejectUrl = $"{APPROVE_REJECT_BASE_URL}?requestId={entity.RequestId}&action=reject";

            string htmlBody = emailConfig.Body
                .Replace("{{ManagerName}}", manager.UserName)
                .Replace("{{EmployeeName}}", employee.UserName)
                .Replace("{{CurrentShiftDate}}", dto.ShiftDate.ToString("yyyy-MM-dd"))
                .Replace("{{CurrentShiftTime}}", entity.CurrentShift?.ShiftName ?? "N/A")
                .Replace("{{RequestedShiftDate}}", dto.ShiftDate.ToString("yyyy-MM-dd"))
                .Replace("{{RequestedShiftTime}}", entity.RequestedShift?.ShiftName ?? "N/A")
                .Replace("{{ApproveUrl}}", approveUrl)
                .Replace("{{RejectUrl}}", rejectUrl)
                .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString());

            string subject = emailConfig.Subject
                .Replace("{{EmployeeName}}", employee.UserName)
                .Replace("{{ManagerName}}", manager.UserName);

            await _emailSender.SendEmail(
                manager.Email,
                subject,
                htmlBody,
                emailConfig.ToAddress,
                emailConfig.CcAddress,
                emailConfig.BccAddress,
                emailConfig.FromAddress,
                emailConfig.FromName,
                cancellationToken);

            // Notification logic...
            var notifConfig = await _userAccessor.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.RequestAssignShift,
                ModuleConstants.RequestShiftManagement,
                cancellationToken);

            string notifTitle = notifConfig?.Title ?? "Shift Change Request";
            string notifMessage =
                notifConfig?.Description ?? $"{employee.UserName} has requested a shift change on {dto.ShiftDate:yyyy-MM-dd}.";

            string notifAction = notifConfig?.Action ?? NotificationActions.HOME_WHATS_NEW;

            await _notification.SendNotificationAsync(
                manager.UserId,
                notifTitle,
                notifMessage,
                notifAction,
                entity.RequestId.ToString(),
                cancellationToken);

            await _audit.AddAsync(
                "ShiftChangeRequest",
                entity.RequestId.ToString(),
                null,
                new
                {
                    entity.CurrentShiftId,
                    entity.RequestedShiftId,
                    entity.ShiftDate
                },
                "[SEND] Shift Change Request Email Sent",
                currentUserId,
                cancellationToken);

            AppLogger.Info($"Shift change request created & email sent to manager {manager.UserName}");

            // Return the response DTO with the manager's ID
            return new ShiftChangeResponseDto
            {
                RequestId = entity.RequestId,
                UserId = entity.UserId,
                EmployeeName = employee.UserName,
                EmployeeCode = employee.EmployeeCode,
                ShiftDate = entity.ShiftDate,
                CurrentShiftName = entity.CurrentShift?.ShiftName,
                RequestedShiftName = entity.RequestedShift?.ShiftName,
                Reason = entity.Reason,
                Status = entity.Status,
                CreatedAt = (DateTime)entity.CreatedAt,
                ManagerId = entity.ManagerId
            };
        }

        /// <summary>
        /// Approves a pending shift change request.
        /// </summary>
        public async Task ApproveShiftChangeAsync(
            int requestId,
            int currentUserId,
            CancellationToken cancellationToken = default)
        {
            var request = await _repo.GetByIdAsync(requestId, cancellationToken)
                ?? throw new KeyNotFoundException("Shift change request not found.");

            if (!string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Request is not pending.");

            request.Status = "Approved";
            request.ResponseRemarks = "Approved";
            request.UpdatedBy = currentUserId;
            request.UpdatedAt = DateTime.UtcNow;

            // Update AssignShift first
            await _repo.UpdateAssignShiftAsync(requestId, currentUserId, cancellationToken);
            await _attendanceService.RecalculateAttendanceAsync(
       request.UserId,
       request.ShiftDate,
       request.ShiftDate,
       cancellationToken);

            // Update request status
            await _repo.UpdateAsync(request, cancellationToken);
            AppLogger.Info(
       $"[ShiftChange][Approved] User={request.UserId} Date={request.ShiftDate} → Attendance recalculated");
        }


        /// <summary>
        /// Rejects a pending shift change request.
        /// </summary>
        public async Task RejectShiftChangeAsync(
            int requestId,
            int currentUserId,
            CancellationToken cancellationToken = default)
        {
            var request = await _repo.GetByIdAsync(requestId, cancellationToken)
                ?? throw new KeyNotFoundException("Shift change request not found.");

            if (!string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Request is not pending.");

            request.Status = "Rejected";
            request.ResponseRemarks = "Rejected"; 
            request.UpdatedBy = currentUserId;
            request.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(request, cancellationToken);
        }

        /// <summary>
        /// Gets all shift change requests for the current logged-in user.
        /// </summary>
        public async Task<IEnumerable<ShiftChangeResponseDto>> GetUserRequestsAsync(
            int currentUserId,
            CancellationToken cancellationToken = default)
        {
            var requests = await _repo.GetRequestsByUserIdAsync(currentUserId, cancellationToken);

            return requests.Select(r => new ShiftChangeResponseDto
            {
                RequestId = r.RequestId,
                UserId = r.UserId,
                EmployeeName = r.User?.UserName ?? "N/A",
                EmployeeCode = r.User?.EmployeeCode ?? "N/A",
                ShiftDate = r.ShiftDate,
                CurrentShiftName = r.CurrentShift?.ShiftName ?? "N/A",
                RequestedShiftName = r.RequestedShift?.ShiftName ?? "N/A",
                Reason = r.Reason,
                Status = r.Status,
                ResponseRemarks = r.ResponseRemarks,
                ManagerId = r.ManagerId,
                CreatedAt = (DateTime)r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            });
        }

        /// <summary>
        /// Gets all pending shift change requests assigned to the logged-in manager.
        /// </summary>
        public async Task<PagedResult<ShiftChangeResponseDto>> GetManagerPendingRequestsPagedAsync(
            int managerId,
            ShiftChangePendingFilterDto req,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) =
                await _repo.GetRequestsByManagerIdPagedAsync(
                    managerId,
                    req,
                    cancellationToken);

            var mapped = items.Select(r => new ShiftChangeResponseDto
            {
                RequestId = r.RequestId,
                UserId = r.UserId,
                EmployeeName = r.User?.UserName ?? "N/A",
                EmployeeCode = r.User?.EmployeeCode ?? "N/A",
                ShiftDate = r.ShiftDate,
                CurrentShiftName = r.CurrentShift?.ShiftName ?? "N/A",
                RequestedShiftName = r.RequestedShift?.ShiftName ?? "N/A",
                Reason = r.Reason,
                Status = r.Status,
                ResponseRemarks = r.ResponseRemarks,
                ManagerId = r.ManagerId,
                CreatedAt = (DateTime)r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            }).ToList();

            return new PagedResult<ShiftChangeResponseDto>(
                Page: req.Page,
                PageSize: req.PageSize,
                TotalCount: totalCount,
                Items: mapped
            );
        }

        public async Task<ShiftChangeRequest?> GetShiftChangeRequestAsync(
    int requestId,
    CancellationToken cancellationToken)
        {
            return await _repo.GetByIdAsync(requestId, cancellationToken);
        }
    }
}
