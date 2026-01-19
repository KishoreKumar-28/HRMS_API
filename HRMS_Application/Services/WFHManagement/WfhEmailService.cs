using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.Email;
using HRMS_Domain.Models.DTOs.UserManagement;
using System.Globalization;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Constants;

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
            if (wfhTransactionDto == null)
                return false;

            var employeeDetails = (await _userService.GetUserListAsync(userId: wfhTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return false;

            var empPersonalDetails = await _personalDataService.GetPersonalDataListAsync(wfhTransactionDto.EmpId);
            if (empPersonalDetails == null || !empPersonalDetails.Any()) return false;
            var empData = empPersonalDetails.FirstOrDefault() ?? new();

            var managerDetails = (await _userService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null) return false;

            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
                return false;

            var wfhApprovalTemplate = emailConfig.Where(ec => ec.ModuleName == ModuleConstants.WFHManagement && ec.SubModuleName == ModuleConstants.WFHRequestReview).FirstOrDefault();
            if (wfhApprovalTemplate == null)
                return false;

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
                return false;

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, wfhApprovalTemplate.ToAddress, wfhApprovalTemplate.CcAddress, wfhApprovalTemplate.BccAddress);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> SendResponse(WfhTransactionDto wfhTransactionDto)
        {
            if (wfhTransactionDto == null)
                return false;

            var employeeDetails = (await _userService.GetUserListAsync(userId: wfhTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return false;

            var personalDataDetails = await _personalDataService.GetPersonalDataListAsync(wfhTransactionDto.EmpId);
            if (personalDataDetails == null || !personalDataDetails.Any()) return false;
            var empData = personalDataDetails.FirstOrDefault() ?? new();

            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
                return false;

            var wfhResponseTemplate = emailConfig.Where(ec => ec.ModuleName == ModuleConstants.WFHManagement && ec.SubModuleName == ModuleConstants.WFHResponse).FirstOrDefault();
            if (wfhResponseTemplate == null)
                return false;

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
                return false;

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, wfhResponseTemplate.ToAddress, wfhResponseTemplate.CcAddress, wfhResponseTemplate.BccAddress);
                return true;
            }
            catch (Exception)
            {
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
