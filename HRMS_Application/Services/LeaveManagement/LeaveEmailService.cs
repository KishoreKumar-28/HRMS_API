using HRMS_Application.Interfaces.Email;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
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
            _leavebaseUrl = configuration["LeaveManagement:ApproverBasePath"] ?? "";
            _personalDataService = personalDataService;
            _emailConfigurationService = emailConfigurationService;
        }

        public async Task<bool> SendLeaveResponse(LeaveTransactionDto leaveTransactionDto)
        {
            if (leaveTransactionDto == null)
                return false;

            // Get employee details
            var employeeDetails = (await _userService.GetUserListAsync(userId: leaveTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return false;

            // Get Personal data details
            var personalDataDetails = await _personalDataService.GetPersonalDataListAsync(leaveTransactionDto.EmpId);
            if (personalDataDetails == null || !personalDataDetails.Any()) return false;
            var empData = personalDataDetails.FirstOrDefault() ?? new();

            // Get leave type details
            var leaveTypeDetails = await _leaveTypeService.GetLeaveTypeAsync(leaveTransactionDto.LeaveTypeId);
            if (leaveTypeDetails == null) return false;

            // Email Config
            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
                return false;

            // Get Leave Response Email Template
            var leaveResponseTemplate = emailConfig.Where(ec => ec.ModuleName == ModuleConstants.LeaveManagement && ec.SubModuleName == ModuleConstants.LMLeaveResponse).FirstOrDefault();

            if (leaveResponseTemplate == null)
                return false;

            var subjectEmailConfig = leaveResponseTemplate.Subject.Replace("{{LeaveStatus}}", LeaveStatusConstants.ToDisplayText(leaveTransactionDto.LeaveStatus));

            var toEmail = employeeDetails.Email;
            var toEmployeeName = $"{empData.Name}";
            var leaveType = leaveTypeDetails.LeaveTypeName;

            // Format leave dates
            var leaveDates = FormatLeaveDates(
                leaveTransactionDto.FromDate,
                leaveTransactionDto.FromLeaveDayPart,
                leaveTransactionDto.ToDate,
                leaveTransactionDto.ToLeaveDayPart);

            // Build Email body
            var bodyHtmlEmailConfig = leaveResponseTemplate.Body
                                    .Replace("{{UserName}}", toEmployeeName)
                                    .Replace("{{LeaveType}}", leaveType)
                                    .Replace("{{LeaveDates}}", leaveDates);

            if (string.IsNullOrWhiteSpace(toEmail))
                return false;

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, leaveResponseTemplate.ToAddress, leaveResponseTemplate.CcAddress, leaveResponseTemplate.BccAddress);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> SendForApproval(LeaveTransactionDto leaveTransactionDto)
        {
            if (leaveTransactionDto == null)
                return false;

            // Get employee details
            var employeeDetails = (await _userService.GetUserListAsync(userId: leaveTransactionDto.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return false;

            // Get Employee Personal data details
            var empPersonalDetails = await _personalDataService.GetPersonalDataListAsync(leaveTransactionDto.EmpId);
            if (empPersonalDetails == null || !empPersonalDetails.Any()) return false;
            var empData = empPersonalDetails.FirstOrDefault() ?? new();

            // Get manager details
            var managerDetails = (await _userService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null) return false;

            // Get leave type details
            var leaveTypeDetails = await _leaveTypeService.GetLeaveTypeAsync(leaveTransactionDto.LeaveTypeId);
            if (leaveTypeDetails == null) return false;

            // Get Email Config
            var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: employeeDetails.CompanyId, branchId: employeeDetails.BranchId, ct: CancellationToken.None);
            if (emailConfig == null)
                return false;

            // Get Leave Approval Request Email Template
            var leaveApprovalTemplate = emailConfig.Where(ec => ec.ModuleName == ModuleConstants.LeaveManagement && ec.SubModuleName == ModuleConstants.LMLeaveRequestReview).FirstOrDefault();
            if (leaveApprovalTemplate == null)
                return false;


            var toEmail = managerDetails.Email;
            var managerName = $"{managerDetails.UserName}";
            var employeeName = $"{empData.Name}";
            var leaveTypeName = leaveTypeDetails.LeaveTypeName;
            var leaveTypeShortCode = leaveTypeDetails.ShortCode;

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
                                   .Replace("{{FromDate}}", fromDateFormatted)
                                   .Replace("{{ToDate}}", toDateFormatted)
                                   .Replace("{{PortalUrl}}", _leavebaseUrl);

            // Send email notification
            if (string.IsNullOrWhiteSpace(toEmail))
                return false;

            try
            {
                await _emailSender.SendEmail(toEmail, subjectEmailConfig, bodyHtmlEmailConfig, leaveApprovalTemplate.ToAddress, leaveApprovalTemplate.CcAddress, leaveApprovalTemplate.BccAddress);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string FormatLeaveDates(DateOnly fromDate, int fromLeaveDayPart, DateOnly toDate, int? toLeaveDayPart)
        {
            string GetDayPartText(int dayPart)
            {
                return dayPart switch
                {
                    LeaveDayPartConstants.FirstHalf => "First Half",
                    LeaveDayPartConstants.SecondHalf => "Second Half",
                    LeaveDayPartConstants.FullDay => "Full Day",
                    _ => "Full Day"
                };
            }

            string formatDate = fromDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);

            // For single day leave
            if (fromDate == toDate)
            {
                return $"{formatDate} ({GetDayPartText(fromLeaveDayPart)})";
            }

            // For multiple days
            string fromDayPart = fromLeaveDayPart == LeaveDayPartConstants.FullDay ? "" : $" ({GetDayPartText(fromLeaveDayPart)})";
            string toDayPart = !toLeaveDayPart.HasValue || toLeaveDayPart == LeaveDayPartConstants.FullDay
                ? ""
                : $" ({GetDayPartText(toLeaveDayPart.Value)})";

            string toFormatDate = toDate.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);

            return $"{formatDate}{fromDayPart} to {toFormatDate}{toDayPart}";
        }
    }
}
