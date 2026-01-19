using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_Application.Services.WFHManagement
{
    /// <inheritdoc />
    public class WfhNotificationService : IWfhNotificationService
    {
        private readonly IUserManagementService _userManagementService;
        private readonly INotificationConfigurationService _notificationConfigurationService;
        private readonly INotificationService _notificationService;

        public WfhNotificationService(
            INotificationConfigurationService notificationConfigurationService,
            IUserManagementService userManagementService,
            INotificationService notificationService)
        {
            _notificationConfigurationService = notificationConfigurationService;
            _userManagementService = userManagementService;
            _notificationService = notificationService;
        }

        public async Task NotifyWfhApplicationReview(WfhTransactionDto wfhTransaction)
        {
            var employee = (await _userManagementService.GetUserListAsync(userId: wfhTransaction.EmpId)).FirstOrDefault();
            if (employee == null) return;

            var manager = (await _userManagementService.GetUserListAsync(userId: employee.ReportingTo ?? 0)).FirstOrDefault();
            if (manager == null) return;

            var notificationConfig = await _notificationConfigurationService.GetByCompanyModuleAsync(
                employee.CompanyId, employee.BranchId, ModuleConstants.WFHManagement, ModuleConstants.WFHRequestReview);
            var notificationConfigData = notificationConfig.FirstOrDefault();
            if(notificationConfigData == null) return;

            var sendTo = manager.UserId;
            string title = notificationConfigData.Title;
            string message = notificationConfigData.Description
                .Replace("{{FromDate}}", wfhTransaction.FromDate.ToString("dd-MM-yyyy"))
                .Replace("{{ToDate}}", wfhTransaction.ToDate.ToString("dd-MM-yyyy"))
                .Replace("{{EmployeeName}}", employee.UserName)
                .Replace("{{ActionByUserName}}", wfhTransaction.ActionByUserName ?? string.Empty);
            string action = notificationConfigData.Action;
            string entityId = wfhTransaction.WfhTransactionId.ToString();

            await _notificationService.SendNotificationAsync(sendTo, title, message, action, entityId, default);
            AppLogger.Info($"Notification sent to manager {manager.UserId} for WFH request {wfhTransaction.WfhTransactionId}");
        }

        public async Task NotifyWfhApplicationResponse(WfhTransactionDto wfhTransaction)
        {
            var employee = await _userManagementService.GetUserByIdAsync(wfhTransaction.EmpId, default);
            if (employee == null) return;

            var notificationConfig = await _notificationConfigurationService.GetByCompanyModuleAsync(
                employee.CompanyId, employee.BranchId, ModuleConstants.WFHManagement, ModuleConstants.WFHResponse);
            var notificationConfigData = notificationConfig.FirstOrDefault();
            if (notificationConfigData == null) return;

            var sendTo = employee.UserId;
            string title = notificationConfigData.Title
                .Replace("{{WFHStatus}}", wfhTransaction.StatusName ?? string.Empty);
            string message = notificationConfigData.Description
                .Replace("{{FromDate}}", wfhTransaction.FromDate.ToString("dd-MM-yyyy"))
                .Replace("{{ToDate}}", wfhTransaction.ToDate.ToString("dd-MM-yyyy"))
                .Replace("{{WFHStatus}}", wfhTransaction.StatusName ?? string.Empty)
                .Replace("{{ActionByUserName}}", wfhTransaction.ActionByUserName ?? string.Empty);
            string action = notificationConfigData.Action;
            string entityId = wfhTransaction.WfhTransactionId.ToString();

            await _notificationService.SendNotificationAsync(sendTo, title, message, action, entityId, default);
            AppLogger.Info($"Notification sent to employee {employee.UserId} for WFH request {wfhTransaction.WfhTransactionId}");
        }

        /// <summary>
        /// Sends notification when WFH is automatically overridden due to approved leave
        /// </summary>
        public async Task NotifyWfhOverriddenByLeave(WfhTransactionDto wfhTransaction, long leaveTransactionId)
        {
            AppLogger.Info($"Sending WFH override notification for WfhTransactionId: {wfhTransaction.WfhTransactionId} due to LeaveTransactionId: {leaveTransactionId}");

            var employee = await _userManagementService.GetUserByIdAsync(wfhTransaction.EmpId, default);
            if (employee == null) return;

            // Notify the employee
            var sendTo = employee.UserId;
            string title = "Work From Home Overridden by Leave";
            string message = $"Your approved WFH request from {wfhTransaction.FromDate:dd-MM-yyyy} to {wfhTransaction.ToDate:dd-MM-yyyy} has been automatically revoked because a leave request for the same period was approved. Your WFH balance has been restored.";
            string action = "WFH_OVERRIDDEN";
            string entityId = wfhTransaction.WfhTransactionId.ToString();

            await _notificationService.SendNotificationAsync(sendTo, title, message, action, entityId, default);
            
            // Notify the reporting manager if exists
            if (employee.ReportingTo.HasValue)
            {
                var manager = (await _userManagementService.GetUserListAsync(userId: employee.ReportingTo.Value)).FirstOrDefault();
                if (manager != null)
                {
                    string managerMessage = $"{employee.UserName}'s approved WFH request from {wfhTransaction.FromDate:dd-MM-yyyy} to {wfhTransaction.ToDate:dd-MM-yyyy} has been automatically revoked due to an approved leave request for the same period.";
                    await _notificationService.SendNotificationAsync(manager.UserId, title, managerMessage, action, entityId, default);
                    AppLogger.Info($"Override notification sent to manager {manager.UserId} for WfhTransactionId: {wfhTransaction.WfhTransactionId}");
                }
            }

            AppLogger.Info($"WFH override notifications completed for WfhTransactionId: {wfhTransaction.WfhTransactionId}");
        }
    }
}
