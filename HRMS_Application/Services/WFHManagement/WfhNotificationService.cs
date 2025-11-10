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
            var notificationConfigData = notificationConfig.FirstOrDefault() ?? new();
            if(notificationConfigData == null) return;

            var sendTo = manager.UserId;
            string title = notificationConfigData.Title;
            string message = notificationConfigData.Description
                .Replace("{{FromDate}}", wfhTransaction.FromDate.ToString("dd-MM-yyyy"))
                .Replace("{{ToDate}}", wfhTransaction.ToDate.ToString("dd-MM-yyyy"))
                .Replace("{{EmployeeName}}", employee.UserName);
            string action = notificationConfigData.Action;
            string entityId = wfhTransaction.WfhtransactionId.ToString();

            await _notificationService.SendNotificationAsync(sendTo, title, message, action, entityId, default);
            AppLogger.Info($"Notification sent to manager {manager.UserId} for WFH request {wfhTransaction.WfhtransactionId}");
        }

        public async Task NotifyWfhApplicationResponse(WfhTransactionDto wfhTransaction)
        {
            var employee = await _userManagementService.GetUserByIdAsync(wfhTransaction.EmpId, default);
            if (employee == null) return;

            var notificationConfig = await _notificationConfigurationService.GetByCompanyModuleAsync(
                employee.CompanyId, employee.BranchId, ModuleConstants.WFHManagement, ModuleConstants.WFHResponse);
            var notificationConfigData = notificationConfig.FirstOrDefault() ?? new();
            if (notificationConfigData == null) return;

            var sendTo = employee.UserId;
            string title = notificationConfigData.Title
                .Replace("{{WFHStatus}}", wfhTransaction.StatusName ?? string.Empty);
            string message = notificationConfigData.Description
                .Replace("{{FromDate}}", wfhTransaction.FromDate.ToString("dd-MM-yyyy"))
                .Replace("{{ToDate}}", wfhTransaction.ToDate.ToString("dd-MM-yyyy"))
                .Replace("{{WFHStatus}}", wfhTransaction.StatusName ?? string.Empty);
            string action = notificationConfigData.Action;
            string entityId = wfhTransaction.WfhtransactionId.ToString();

            await _notificationService.SendNotificationAsync(sendTo, title, message, action, entityId, default);
            AppLogger.Info($"Notification sent to employee {employee.UserId} for WFH request {wfhTransaction.WfhtransactionId}");
        }
    }
}
