using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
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

        public async Task NotifyLeaveApplicationResponse(LeaveTransactionDto leaveTransaction)
        {
            var employee = await _userManagementService.GetUserByIdAsync(leaveTransaction.EmpId, default);
            if (employee == null) return;

            // Get Notification Config
            var notificationConfig = await _notificationConfigurationService.GetByCompanyModuleAsync(employee.CompanyId, employee.BranchId, ModuleConstants.LeaveManagement, ModuleConstants.LMLeaveResponse);
            var notificationConfigData = notificationConfig.FirstOrDefault();
            if (notificationConfigData == null) return;

            var sendTo = employee.UserId;
            string title = notificationConfigData.Title
                            .Replace("{{LeaveStatus}}", leaveTransaction.LeaveStatusName);
            string message = notificationConfigData.Description
                .Replace("{{LeaveTypeName}}", leaveTransaction.LeaveTypeName)
                .Replace("{{FromDate}}", leaveTransaction.FromDate.ToString("dd-MM-yyyy"))
                .Replace("{{ToDate}}", leaveTransaction.ToDate.ToString("dd-MM-yyyy"))
                .Replace("{{LeaveStatus}}", leaveTransaction.LeaveStatusName)
                .Replace("{{ActionByUserName}}", leaveTransaction.ActionByUserName ?? string.Empty);
            string action = notificationConfigData.Action;
            string entityId = leaveTransaction.LeaveTransactionId.ToString();

            await _notificationService.SendNotificationAsync(sendTo, title, message, action, entityId, default);

            AppLogger.Info($"Notification sent to employee {employee.UserId} for leave request {leaveTransaction.LeaveTransactionId}");
        }

        public async Task NotifyLeaveApplicationReview(LeaveTransactionDto leaveTransaction)
        {
            // Get employee details
            var employeeDetails = (await _userManagementService.GetUserListAsync(userId: leaveTransaction.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return;

            // Get manager details
            var managerDetails = (await _userManagementService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null) return;

            var user = await _userManagementService.GetUserByIdAsync(leaveTransaction.EmpId, default);
            if (user == null) return;

            // Get Notification Config
            var notificationConfig = await _notificationConfigurationService.GetByCompanyModuleAsync(user.CompanyId, user.BranchId, ModuleConstants.LeaveManagement, ModuleConstants.LMLeaveRequestReview);
            var notificationConfigData = notificationConfig.FirstOrDefault();
            if (notificationConfigData == null) return;

            var sendTo = managerDetails.UserId;
            string title = notificationConfigData.Title;
            string message = notificationConfigData.Description
                .Replace("{{LeaveTypeName}}", leaveTransaction.LeaveTypeName)
                .Replace("{{EmployeeName}}", user.UserName)
                .Replace("{{FromDate}}", leaveTransaction.FromDate.ToString("dd-MM-yyyy"))
                .Replace("{{ToDate}}", leaveTransaction.ToDate.ToString("dd-MM-yyyy"))
                .Replace("{{ActionByUserName}}", leaveTransaction.ActionByUserName ?? string.Empty);
            string action = notificationConfigData.Action;
            string entityId = leaveTransaction.LeaveTransactionId.ToString();

            await _notificationService.SendNotificationAsync(sendTo, title, message, action, entityId, default);
        }
    }
}
