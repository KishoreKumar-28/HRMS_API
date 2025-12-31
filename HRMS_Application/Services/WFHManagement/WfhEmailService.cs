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
            var empData = empPersonalDetails.FirstOrDefault() ?? new PersonalDataDto();

            var managerDetails = (await _userService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null) return false;

            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
                return false;

            var wfhApprovalTemplate = emailConfig.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.WFHManagement && ec.SubModuleName == ModuleConstants.WFHRequestReview);
            if (wfhApprovalTemplate == null)
                return false;

            var subjectEmailConfig = wfhApprovalTemplate.Subject;
            var toEmail = managerDetails.Email;
            var managerName = managerDetails.UserName;
            var employeeName = empData.Name ?? employeeDetails.UserName;
            var wfhDates = FormatWfhDates(wfhTransactionDto.FromDate, wfhTransactionDto.ToDate);
            var encodedId = Convert.ToBase64String(BitConverter.GetBytes(wfhTransactionDto.WfhTransactionId));
            var approvalUrl = $"{_portalBaseUrl.TrimEnd('/')}{_wfhBaseUrl}?transactionId={encodedId}";

            var bodyHtmlEmailConfig = wfhApprovalTemplate.Body
                .Replace("{{ManagerName}}", managerName)
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{FromDate}}", wfhTransactionDto.FromDate.ToString("dd-MMM-yyyy"))
                .Replace("{{ToDate}}", wfhTransactionDto.ToDate.ToString("dd-MMM-yyyy"))
                .Replace("{{ApprovalUrl}}", approvalUrl)
                .Replace("{{WFHReason}}", wfhTransactionDto.WfhReason);

            if (string.IsNullOrWhiteSpace(toEmail))
                return false;

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, wfhApprovalTemplate.ToAddress, wfhApprovalTemplate.CcAddress, wfhApprovalTemplate.BccAddress);
                return true;
            }
            catch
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
            var empData = personalDataDetails.FirstOrDefault() ?? new PersonalDataDto();

            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
                return false;

            var wfhResponseTemplate = emailConfig.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.WFHManagement && ec.SubModuleName == ModuleConstants.WFHResponse);
            if (wfhResponseTemplate == null)
                return false;

            var statusText = wfhTransactionDto.StatusName ?? (wfhTransactionDto.Status == 1 ? "Approved" : "Rejected");
            var subjectEmailConfig = wfhResponseTemplate.Subject.Replace("{{WFHStatus}}", statusText);
            var toEmail = employeeDetails.Email;
            var toEmployeeName = empData.Name ?? employeeDetails.UserName;
            var wfhDates = FormatWfhDates(wfhTransactionDto.FromDate, wfhTransactionDto.ToDate);

            var bodyHtmlEmailConfig = wfhResponseTemplate.Body
                .Replace("{{UserName}}", toEmployeeName)
                .Replace("{{FromDate}}", wfhTransactionDto.FromDate.ToString("dd-MMM-yyyy"))
                .Replace("{{ToDate}}", wfhTransactionDto.ToDate.ToString("dd-MMM-yyyy"))
                .Replace("{{WFHStatus}}", statusText)
                .Replace("{{WFHReason}}", wfhTransactionDto.WfhReason);

            if (string.IsNullOrWhiteSpace(toEmail))
                return false;

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, wfhResponseTemplate.ToAddress, wfhResponseTemplate.CcAddress, wfhResponseTemplate.BccAddress);
                return true;
            }
            catch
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
