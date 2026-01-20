using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.Email;
using HRMS_Domain.Models.DTOs.UserManagement;
using System.Globalization;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Constants;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_Application.Services.WFHManagement
{
    /// <inheritdoc />
    public class WfhEmailService : IWfhEmailService
    {
        private readonly IEmailSender _emailSender;
        private readonly IUserManagementService _userService;
        private readonly IPersonalDataService _personalDataService;
        private readonly IEmailConfigurationService _emailConfigurationService;
        private readonly string _wfhBaseUrl;
        private readonly string _portalBaseUrl;

        public WfhEmailService(
            IEmailSender emailSender,
            IUserManagementService userService,
            IPersonalDataService personalDataService,
            IEmailConfigurationService emailConfigurationService,
            Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _emailSender = emailSender;
            _userService = userService;
            _personalDataService = personalDataService;
            _emailConfigurationService = emailConfigurationService;
            _wfhBaseUrl = configuration["WFHManagement:ApproverBasePath"] ?? string.Empty;
            _portalBaseUrl = configuration["Portal:BaseUrl"] ?? string.Empty;
        }

        public async Task<bool> SendForApproval(WfhTransactionDto wfhTransactionDto)
        {
            AppLogger.Info($"[WFH][Email][SendForApproval] Started - EmpId: {wfhTransactionDto?.EmpId}, From: {wfhTransactionDto?.FromDate}, To: {wfhTransactionDto?.ToDate}");

            if (wfhTransactionDto == null)
            {
                AppLogger.Warn("[WFH][Email][SendForApproval] Aborted - request is null");
                return false;
            }

            var employeeDetails = (await _userService.GetUserListAsync(userId: wfhTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null)
            {
                AppLogger.Warn($"[WFH][Email][SendForApproval] Aborted - employee not found. EmpId: {wfhTransactionDto.EmpId}");
                return false;
            }

            var empPersonalDetails = await _personalDataService.GetPersonalDataListAsync(wfhTransactionDto.EmpId);
            if (empPersonalDetails == null || !empPersonalDetails.Any())
            {
                AppLogger.Warn($"[WFH][Email][SendForApproval] Aborted - personal data not found. EmpId: {wfhTransactionDto.EmpId}");
                return false;
            }
            var empData = empPersonalDetails.FirstOrDefault() ?? new();

            var managerDetails = (await _userService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null)
            {
                AppLogger.Warn($"[WFH][Email][SendForApproval] Aborted - manager not found. EmpId: {wfhTransactionDto.EmpId}, ReportingTo: {employeeDetails.ReportingTo}");
                return false;
            }

            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
            {
                AppLogger.Warn($"[WFH][Email][SendForApproval] Aborted - email configuration not found. CompanyId: {employeeDetails.CompanyId}, BranchId: {employeeDetails.BranchId}");
                return false;
            }

            var wfhApprovalTemplate = emailConfig.Where(ec => ec.ModuleName == ModuleConstants.WFHManagement && ec.SubModuleName == ModuleConstants.WFHRequestReview).FirstOrDefault();
            if (wfhApprovalTemplate == null)
            {
                AppLogger.Warn($"[WFH][Email][SendForApproval] Aborted - template not found. Module: {ModuleConstants.WFHManagement}, SubModule: {ModuleConstants.WFHRequestReview}");
                return false;
            }

            var toEmail = managerDetails.Email;
            var managerName = managerDetails.UserName;
            var employeeName = empData.Name ?? employeeDetails.UserName;

            var fromDateFormatted = wfhTransactionDto.FromDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
            var toDateFormatted = wfhTransactionDto.ToDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);

            var subjectEmailConfig = wfhApprovalTemplate.Subject
                .Replace("{{EmployeeName}}", employeeName);

            var bodyHtmlEmailConfig = wfhApprovalTemplate.Body
                .Replace("{{ManagerName}}", managerName)
                .Replace("{{ActionByUserName}}", wfhTransactionDto.ActionByUserName ?? string.Empty)
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{FromDate}}", fromDateFormatted)
                .Replace("{{ToDate}}", toDateFormatted)
                .Replace("{{PortalUrl}}", _portalBaseUrl)
                .Replace("{{WFHReason}}", wfhTransactionDto.WfhReason);

            if (string.IsNullOrWhiteSpace(toEmail))
            {
                AppLogger.Warn($"[WFH][Email][SendForApproval] Aborted - manager email is empty. EmpId: {wfhTransactionDto.EmpId}, ManagerId: {managerDetails.UserId}");
                return false;
            }

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, wfhApprovalTemplate.ToAddress, wfhApprovalTemplate.CcAddress, wfhApprovalTemplate.BccAddress);
                AppLogger.Info($"[WFH][Email][SendForApproval] Sent - EmpId: {wfhTransactionDto.EmpId}, To: {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[WFH][Email][SendForApproval] Failed - EmpId: {wfhTransactionDto.EmpId}, To: {toEmail}, Error: {ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> SendResponse(WfhTransactionDto wfhTransactionDto)
        {
            AppLogger.Info($"[WFH][Email][SendResponse] Started - EmpId: {wfhTransactionDto?.EmpId}, From: {wfhTransactionDto?.FromDate}, To: {wfhTransactionDto?.ToDate}, Status: {wfhTransactionDto?.StatusName ?? wfhTransactionDto?.Status.ToString()}");

            if (wfhTransactionDto == null)
            {
                AppLogger.Warn("[WFH][Email][SendResponse] Aborted - request is null");
                return false;
            }

            var employeeDetails = (await _userService.GetUserListAsync(userId: wfhTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null)
            {
                AppLogger.Warn($"[WFH][Email][SendResponse] Aborted - employee not found. EmpId: {wfhTransactionDto.EmpId}");
                return false;
            }

            var personalDataDetails = await _personalDataService.GetPersonalDataListAsync(wfhTransactionDto.EmpId);
            if (personalDataDetails == null || !personalDataDetails.Any())
            {
                AppLogger.Warn($"[WFH][Email][SendResponse] Aborted - personal data not found. EmpId: {wfhTransactionDto.EmpId}");
                return false;
            }
            var empData = personalDataDetails.FirstOrDefault() ?? new();

            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
            {
                AppLogger.Warn($"[WFH][Email][SendResponse] Aborted - email configuration not found. CompanyId: {employeeDetails.CompanyId}, BranchId: {employeeDetails.BranchId}");
                return false;
            }

            var wfhResponseTemplate = emailConfig.Where(ec => ec.ModuleName == ModuleConstants.WFHManagement && ec.SubModuleName == ModuleConstants.WFHResponse).FirstOrDefault();
            if (wfhResponseTemplate == null)
            {
                AppLogger.Warn($"[WFH][Email][SendResponse] Aborted - template not found. Module: {ModuleConstants.WFHManagement}, SubModule: {ModuleConstants.WFHResponse}");
                return false;
            }

            var statusText = wfhTransactionDto.StatusName ?? (wfhTransactionDto.Status == 1 ? "Approved" : "Rejected");
            var toEmail = employeeDetails.Email;
            var employeeName = empData.Name ?? employeeDetails.UserName;

            var fromDateFormatted = wfhTransactionDto.FromDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
            var toDateFormatted = wfhTransactionDto.ToDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);

            var subjectEmailConfig = wfhResponseTemplate.Subject
                .Replace("{{WFHStatus}}", statusText);

            var bodyHtmlEmailConfig = wfhResponseTemplate.Body
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{ActionByUserName}}", wfhTransactionDto.ActionByUserName ?? string.Empty)
                .Replace("{{FromDate}}", fromDateFormatted)
                .Replace("{{ToDate}}", toDateFormatted)
                .Replace("{{WFHStatus}}", statusText)
                .Replace("{{PortalUrl}}", _portalBaseUrl);

            if (string.IsNullOrWhiteSpace(toEmail))
            {
                AppLogger.Warn($"[WFH][Email][SendResponse] Aborted - employee email is empty. EmpId: {wfhTransactionDto.EmpId}");
                return false;
            }

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, wfhResponseTemplate.ToAddress, wfhResponseTemplate.CcAddress, wfhResponseTemplate.BccAddress);
                AppLogger.Info($"[WFH][Email][SendResponse] Sent - EmpId: {wfhTransactionDto.EmpId}, To: {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[WFH][Email][SendResponse] Failed - EmpId: {wfhTransactionDto.EmpId}, To: {toEmail}, Error: {ex.Message}", ex);
                return false;
            }
        }

        private string FormatWfhDates(DateOnly fromDate, DateOnly toDate)
        {
            string formatDate = fromDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
            if (fromDate == toDate)
            {
                return formatDate;
            }
            string toFormatDate = toDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
            return $"{formatDate} to {toFormatDate}";
        }
    }
}
