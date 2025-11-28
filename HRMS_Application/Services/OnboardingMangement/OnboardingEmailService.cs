using HRMS_Application.Interfaces.Email;
using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Email;
using Microsoft.Extensions.Configuration;

namespace HRMS_Application.Services.OnboardingMangement
{
    public class OnboardingEmailService : IOnboardingEmailService
    {
        private readonly IEmailSender _emailSender;
        private readonly IUserManagementService _userService;
        private readonly IEmailConfigurationService _emailConfigurationService;
        private readonly string _onboardingBaseUrl;

        public OnboardingEmailService(
            IEmailSender emailSender,
            IUserManagementService userService,
            IEmailConfigurationService emailConfigurationService,
            IConfiguration configuration)
        {
            _emailSender = emailSender;
            _userService = userService;
            _emailConfigurationService = emailConfigurationService;
            _onboardingBaseUrl = configuration["OnboardingManagement:BasePath"] ?? "";
        }

        public async Task SendPendingDocsReminder(PreofferApprovalAllUsersDto preofferApprovalAllUsersDto)
        {
            if (preofferApprovalAllUsersDto == null)
                return;

            // Get TempUser Details
            var userDetails = (await _userService.GetUserListAsync(userId: preofferApprovalAllUsersDto.UserId)).FirstOrDefault();
            if (userDetails == null) return;

            // Get Email Config
            var emailConfig = await _emailConfigurationService.GetAsync(
                id: 0,
                companyId: userDetails.CompanyId,
                branchId: userDetails.BranchId,
                ct: CancellationToken.None);

            if (emailConfig == null)
                return;

            // Get Pending Docs Reminder Email Template
            var pendingDocsTemplate = emailConfig
                .Where(ec => ec.ModuleName == ModuleConstants.OnboardingManagement && 
                            ec.SubModuleName == ModuleConstants.PendingDocsReminder)
                .FirstOrDefault();

            if (pendingDocsTemplate == null)
                return;

            var toEmail = userDetails.Email;
            var userName = preofferApprovalAllUsersDto.Name;
            var positionName = preofferApprovalAllUsersDto.PositionName;
            var docStatus = preofferApprovalAllUsersDto.DocStatusName;

            // Build Email subject and body
            var subjectEmailConfig = pendingDocsTemplate.Subject;
            var bodyHtmlEmailConfig = pendingDocsTemplate.Body
                .Replace("{{UserName}}", userName)
                .Replace("{{PositionName}}", positionName)
                .Replace("{{DocStatus}}", docStatus)
                .Replace("{{EmployeeCode}}", preofferApprovalAllUsersDto.EmployeeCode);

            if (string.IsNullOrWhiteSpace(toEmail))
                return;

            try
            {
                await _emailSender.SendEmail(
                    toEmail,
                    subjectEmailConfig,
                    bodyHtmlEmailConfig,
                    pendingDocsTemplate.ToAddress,
                    pendingDocsTemplate.CcAddress,
                    pendingDocsTemplate.BccAddress,
                    pendingDocsTemplate.FromAddress);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
