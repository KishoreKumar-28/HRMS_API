using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveNotificationService : ILeaveNotificationService
    {
        private readonly IUserManagementService _userManagementService;
        private readonly INotificationConfigurationService _notificationConfigurationService;
        private readonly INotificationService _notificationService;

        public LeaveNotificationService(
            INotificationConfigurationService notificationConfigurationService,
            IUserManagementService userManagementService,
            INotificationService notificationService)
        {
            _notificationConfigurationService = notificationConfigurationService;
            _userManagementService = userManagementService;
            _notificationService = notificationService;
        }

        public async Task NotifyLeaveApplicationApproved(LeaveTransactionDto leaveTransaction)
        {           
            var user = await _userManagementService.GetUserByIdAsync(leaveTransaction.EmpId, default);
            if (user == null) return;

            // Get Notification Config
            var notificationConfig = await _notificationConfigurationService.GetByCompanyModuleAsync(user.CompanyId,leaveTransaction.EmpId, ModuleConstants.LeaveManagement, ModuleConstants.LMLeaveResponse);
            var notificationConfigData = notificationConfig.FirstOrDefault() ?? new();
            
            string title = notificationConfigData.Title;
            string message = notificationConfigData.Description;
            string action = notificationConfigData.Action;
            string entityId = leaveTransaction.LeaveTransactionId.ToString();

            await _notificationService.SendNotificationAsync(leaveTransaction.EmpId, title, message, action, entityId, default);
        }

        public async Task NotifyLeaveApplicationRejected(LeaveTransactionDto leaveTransaction)
        {

            var user = await _userManagementService.GetUserByIdAsync(leaveTransaction.EmpId, default);
            if (user == null) return;

            // Notify the employee on the leave application.
            await _notification.SendNotificationAsync(
                            employeeDetails.UserId,
                            "Leave Request Approved",
                            $"A leave request has been approved for {employeeDetails.UserName} from {leaveTransaction.FromDate} to {leaveTransaction.ToDate}.",
                            NotificationActions.LEAVE_APPLICATION_VIEW,
                            leaveTransaction.LeaveTransactionId.ToString(),
                            new CancellationToken());

            AppLogger.Info($"Notification sent to employee {employeeDetails.UserId} for leave request {leaveTransaction.LeaveTransactionId}");



            // Get Notification Config
            var notificationConfig = await _notificationConfigurationService.GetByCompanyModuleAsync(user.CompanyId, leaveTransaction.EmpId, ModuleConstants.LeaveManagement, ModuleConstants.LMLeaveResponse);
            var notificationConfigData = notificationConfig.FirstOrDefault() ?? new();

            string title = notificationConfigData.Title;
            string message = notificationConfigData.Description;
            string action = notificationConfigData.Action;
            string entityId = leaveTransaction.LeaveTransactionId.ToString();

            await _notificationService.SendNotificationAsync(leaveTransaction.EmpId, title, message, action, entityId, default);
        }

        public async Task NotifyLeaveApplicationReview(LeaveTransactionDto leaveTransaction)
        {
            // Notify Reporting Manager
            // Get employee details
            var employeeDetails = (await _userManagementService.GetUserListAsync(userId: leaveTransaction.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return LeaveValidationResult.Invalid("Employee not found.");

            // Get manager details
            var managerDetails = (await _userManagementService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null) return LeaveValidationResult.Invalid("Manager not found.");

            // Notify the employee's reporting manager on the leave application.
            await _notification.SendNotificationAsync(
                            managerDetails.UserId,
                            "Leave Request Pending Review",
                            $"A leave request has been submitted by {employeeDetails.UserName} for {leaveTransaction.FromDate} {leaveTransaction.ToDate}.",
                            NotificationActions.APPROVE_LEAVE,
                            leaveTransaction.LeaveTransactionId.ToString(),
                            new CancellationToken());

            AppLogger.Info($"Notification sent to manager {managerDetails.UserId} for leave request {leaveTransaction.LeaveTransactionId}");
            var user = await _userManagementService.GetUserByIdAsync(leaveTransaction.EmpId, default);
            if (user == null) return;

            // Get Notification Config
            var notificationConfig = await _notificationConfigurationService.GetByCompanyModuleAsync(user.CompanyId, leaveTransaction.EmpId, ModuleConstants.LeaveManagement, ModuleConstants.LMLeaveResponse);
            var notificationConfigData = notificationConfig.FirstOrDefault() ?? new();

            string title = notificationConfigData.Title;
            string message = notificationConfigData.Description;
            string action = notificationConfigData.Action;
            string entityId = leaveTransaction.LeaveTransactionId.ToString();

            await _notificationService.SendNotificationAsync(leaveTransaction.EmpId, title, message, action, entityId, default);
        }
    }
}
