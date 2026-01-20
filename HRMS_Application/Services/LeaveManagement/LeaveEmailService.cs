using HRMS_Application.Interfaces.Email;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.Logging;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
    public class LeaveEmailService : ILeaveEmailService
    {
        private readonly IEmailSender _emailSender;
        private readonly IUserManagementService _userService;
        private readonly IPersonalDataService _personalDataService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly string _leavebaseUrl;
        private readonly string _portalBaseUrl;

        private readonly IEmailConfigurationService _emailConfigurationService;

        public LeaveEmailService(
            IEmailSender emailSender,
            IUserManagementService userService,
            ILeaveTypeService leaveTypeService,
            IConfiguration configuration, IPersonalDataService personalDataService, IEmailConfigurationService emailConfigurationService)
        {
            _emailSender = emailSender;
            _userService = userService;
            _leaveTypeService = leaveTypeService;
            _leavebaseUrl = configuration["LeaveManagement:ApproverBasePath"] ?? configuration["Portal:BaseUrl"] ?? string.Empty;
            _personalDataService = personalDataService;
            _emailConfigurationService = emailConfigurationService;
            _portalBaseUrl = configuration["Portal:BaseUrl"] ?? string.Empty;
        }

        public async Task<bool> SendLeaveResponse(LeaveTransactionDto leaveTransactionDto)
        {
            AppLogger.Info($"[LEAVE][Email][SendResponse] Started - EmpId: {leaveTransactionDto?.EmpId}, From: {leaveTransactionDto?.FromDate}, To: {leaveTransactionDto?.ToDate}, Status: {leaveTransactionDto?.LeaveStatus}");

            if (leaveTransactionDto == null)
            {
                AppLogger.Warn("[LEAVE][Email][SendResponse] Aborted - request is null");
                return false;
            }

            // Get employee details
            var employeeDetails = (await _userService.GetUserListAsync(userId: leaveTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendResponse] Aborted - employee not found. EmpId: {leaveTransactionDto.EmpId}");
                return false;
            }

            // Get Personal data details
            var personalDataDetails = await _personalDataService.GetPersonalDataListAsync(leaveTransactionDto.EmpId);
            if (personalDataDetails == null || !personalDataDetails.Any())
            {
                AppLogger.Warn($"[LEAVE][Email][SendResponse] Aborted - personal data not found. EmpId: {leaveTransactionDto.EmpId}");
                return false;
            }
            var empData = personalDataDetails.FirstOrDefault() ?? new();

            // Get leave type details
            var leaveTypeDetails = await _leaveTypeService.GetLeaveTypeAsync(leaveTransactionDto.LeaveTypeId);
            if (leaveTypeDetails == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendResponse] Aborted - leave type not found. LeaveTypeId: {leaveTransactionDto.LeaveTypeId}");
                return false;
            }

            // Email Config
            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendResponse] Aborted - email configuration not found. CompanyId: {employeeDetails.CompanyId}, BranchId: {employeeDetails.BranchId}");
                return false;
            }

            // Get Leave Response Email Template
            var leaveResponseTemplate = emailConfig.Where(ec => ec.ModuleName == ModuleConstants.LeaveManagement && ec.SubModuleName == ModuleConstants.LMLeaveResponse).FirstOrDefault();

            if (leaveResponseTemplate == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendResponse] Aborted - template not found. Module: {ModuleConstants.LeaveManagement}, SubModule: {ModuleConstants.LMLeaveResponse}");
                return false;
            }

            var toEmail = employeeDetails.Email;
            var employeeName = $"{empData.Name}";
            var leaveTypeName = leaveTypeDetails.LeaveTypeName;
            var leaveTypeShortCode = leaveTypeDetails.ShortCode;
            var leaveStatus = LeaveStatusConstants.ToDisplayText(leaveTransactionDto.LeaveStatus);
            var actionByUserName = leaveTransactionDto.ActionByUserName ?? string.Empty;

            // Format dates separately for the new template
            var fromDateFormatted = leaveTransactionDto.FromDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
            var toDateFormatted = leaveTransactionDto.ToDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);

            // Build Email subject
            var subjectEmailConfig = leaveResponseTemplate.Subject
                                   .Replace("{{LeaveTypeShortCode}}", leaveTypeShortCode)
                                   .Replace("{{LeaveStatus}}", leaveStatus);

            // Build Email body
            var bodyHtmlEmailConfig = leaveResponseTemplate.Body
                                    .Replace("{{EmployeeName}}", employeeName)
                                    .Replace("{{LeaveTypeName}}", leaveTypeName)
                                    .Replace("{{LeaveTypeShortCode}}", leaveTypeShortCode)
                                    .Replace("{{LeaveStatus}}", leaveStatus)
                                    .Replace("{{ActionByUserName}}", actionByUserName)
                                    .Replace("{{FromDate}}", fromDateFormatted)
                                    .Replace("{{ToDate}}", toDateFormatted)
                                    .Replace("{{PortalUrl}}", $"{_portalBaseUrl.TrimEnd('/')}{_leavebaseUrl}");

            if (string.IsNullOrWhiteSpace(toEmail))
            {
                AppLogger.Warn($"[LEAVE][Email][SendResponse] Aborted - employee email is empty. EmpId: {leaveTransactionDto.EmpId}");
                return false;
            }

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, leaveResponseTemplate.ToAddress, leaveResponseTemplate.CcAddress, leaveResponseTemplate.BccAddress);
                AppLogger.Info($"[LEAVE][Email][SendResponse] Sent - EmpId: {leaveTransactionDto.EmpId}, To: {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[LEAVE][Email][SendResponse] Failed - EmpId: {leaveTransactionDto.EmpId}, To: {toEmail}, Error: {ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> SendForApproval(LeaveTransactionDto leaveTransactionDto)
        {
            AppLogger.Info($"[LEAVE][Email][SendForApproval] Started - EmpId: {leaveTransactionDto?.EmpId}, From: {leaveTransactionDto?.FromDate}, To: {leaveTransactionDto?.ToDate}, LeaveTypeId: {leaveTransactionDto?.LeaveTypeId}");

            if (leaveTransactionDto == null)
            {
                AppLogger.Warn("[LEAVE][Email][SendForApproval] Aborted - request is null");
                return false;
            }

            // Get employee details
            var employeeDetails = (await _userService.GetUserListAsync(userId: leaveTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendForApproval] Aborted - employee not found. EmpId: {leaveTransactionDto.EmpId}");
                return false;
            }

            // Get Employee Personal data details
            var empPersonalDetails = await _personalDataService.GetPersonalDataListAsync(leaveTransactionDto.EmpId);
            if (empPersonalDetails == null || !empPersonalDetails.Any())
            {
                AppLogger.Warn($"[LEAVE][Email][SendForApproval] Aborted - personal data not found. EmpId: {leaveTransactionDto.EmpId}");
                return false;
            }
            var empData = empPersonalDetails.FirstOrDefault() ?? new();

            // Get manager details
            var managerDetails = (await _userService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendForApproval] Aborted - manager not found. EmpId: {leaveTransactionDto.EmpId}, ReportingTo: {employeeDetails.ReportingTo}");
                return false;
            }

            // Get leave type details
            var leaveTypeDetails = await _leaveTypeService.GetLeaveTypeAsync(leaveTransactionDto.LeaveTypeId);
            if (leaveTypeDetails == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendForApproval] Aborted - leave type not found. LeaveTypeId: {leaveTransactionDto.LeaveTypeId}");
                return false;
            }

            // Get Email Config
            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendForApproval] Aborted - email configuration not found. CompanyId: {employeeDetails.CompanyId}, BranchId: {employeeDetails.BranchId}");
                return false;
            }

            // Get Leave Approval Request Email Template
            var leaveApprovalTemplate = emailConfig.Where(ec => ec.ModuleName == ModuleConstants.LeaveManagement && ec.SubModuleName == ModuleConstants.LMLeaveRequestReview).FirstOrDefault();
            if (leaveApprovalTemplate == null)
            {
                AppLogger.Warn($"[LEAVE][Email][SendForApproval] Aborted - template not found. Module: {ModuleConstants.LeaveManagement}, SubModule: {ModuleConstants.LMLeaveRequestReview}");
                return false;
            }


            var toEmail = managerDetails.Email;
            var managerName = $"{managerDetails.UserName}";
            var employeeName = $"{empData.Name}";
            var leaveTypeName = leaveTypeDetails.LeaveTypeName;
            var leaveTypeShortCode = leaveTypeDetails.ShortCode;
            var actionByUserName = leaveTransactionDto.ActionByUserName ?? string.Empty;

            // Format dates separately for the new template
            var fromDateFormatted = leaveTransactionDto.FromDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
            var toDateFormatted = leaveTransactionDto.ToDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);

            // Build Email subject
            var subjectEmailConfig = leaveApprovalTemplate.Subject
                                   .Replace("{{LeaveTypeShortCode}}", leaveTypeShortCode)
                                   .Replace("{{EmployeeName}}", employeeName);

            // Build Email body
            var bodyHtmlEmailConfig = leaveApprovalTemplate.Body
                                   .Replace("{{LeaveTypeShortCode}}", leaveTypeShortCode)
                                   .Replace("{{ManagerName}}", managerName)
                                   .Replace("{{LeaveTypeName}}", leaveTypeName)
                                   .Replace("{{EmployeeName}}", employeeName)
                                   .Replace("{{ActionByUserName}}", actionByUserName)
                                   .Replace("{{FromDate}}", fromDateFormatted)
                                   .Replace("{{ToDate}}", toDateFormatted)
                                   .Replace("{{PortalUrl}}", _portalBaseUrl);

            // Send email notification
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                AppLogger.Warn($"[LEAVE][Email][SendForApproval] Aborted - manager email is empty. EmpId: {leaveTransactionDto.EmpId}, ManagerId: {managerDetails.UserId}");
                return false;
            }

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, leaveApprovalTemplate.ToAddress, leaveApprovalTemplate.CcAddress, leaveApprovalTemplate.BccAddress);

                AppLogger.Info($"[LEAVE][Email][SendForApproval] Sent - EmpId: {leaveTransactionDto.EmpId}, To: {toEmail}");

                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[LEAVE][Email][SendForApproval] Failed - EmpId: {leaveTransactionDto.EmpId}, To: {toEmail}, Error: {ex.Message}", ex);
                return false;
            }
        }
    }
}
