using HRMS_Application.Interfaces.Email;
using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Office.Interop.Word;
using System.Linq;

namespace HRMS_Application.Services.EmployeeOffboarding
{
	/// <inheritdoc />
    /// <summary>
    /// Provides email notification and document sending for employee offboarding.
    /// </summary>
    public sealed class OffboardingEmailService : IOffboardingEmailService
	{
		private readonly IEmailSender _emailSender;
		private readonly IEmailConfigurationService _emailConfigurationService;
		private readonly HRMSDbContext _context;
		private readonly string _portalBaseUrl;

		public OffboardingEmailService(
			IEmailSender emailSender,
			IEmailConfigurationService emailConfigurationService,
			HRMSDbContext context,
			IConfiguration configuration)
		{
			_emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
			_emailConfigurationService = emailConfigurationService ?? throw new ArgumentNullException(nameof(emailConfigurationService));
			_context = context ?? throw new ArgumentNullException(nameof(context));
			_portalBaseUrl = configuration["Portal:BaseUrl"] ?? string.Empty;
		}

		public async Task<bool> SendResignationSubmittedAsync(long offboardId, int submittedBy)
		{
			if (offboardId <= 0) throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
			if (submittedBy <= 0) throw new ArgumentException("Invalid submittedBy.", nameof(submittedBy));

			var offboard = await _context.EmployeeOffboards
				.AsNoTracking()
				.Include(o => o.Emp)
				.FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive);

			if (offboard == null)
			{
				AppLogger.Warn($"[OFFBOARD][Email][ResignationSubmitted] Offboarding not found. offboardId={offboardId}");
				return false;
			}

			// Determine recipients: reporting manager, HR (from email configuration), and submitter's personal email
			var employee = offboard.Emp;
			var reportingManagerEmail = string.Empty;
			if (employee?.ReportingTo != null)
			{
				var manager = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == employee.ReportingTo.Value);
				reportingManagerEmail = manager?.Email ?? string.Empty;
			}

			var toEmail = employee?.Email ?? offboard.PersonalEmail;

			// Load email templates/configs for resignation notification
			var companyId = offboard.CompanyId ?? employee?.CompanyId ?? Guid.Empty;
			var branchId = employee?.BranchId;

			var emailConfigs = await _emailConfigurationService.GetAsync(id: 0, companyId: companyId, branchId: branchId, ct: CancellationToken.None);
			if (emailConfigs == null)
			{
				AppLogger.Warn($"[OFFBOARD][Email][ResignationSubmitted] Email configuration not found. offboardId={offboardId}");
				return false;
			}

			var template = emailConfigs.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.EmployeeOffboardingModule && ec.SubModuleName == ModuleConstants.EmployeeOffboardingSubModule_ResignationSubmitted	);
			if (template == null)
			{
				AppLogger.Warn($"[OFFBOARD][Email][ResignationSubmitted] Template not found. offboardId={offboardId}");
				return false;
			}

			// Prepare email body and subject
			var employeeName = employee?.UserName ?? offboard.EmpId.ToString();
			var subject = template.Subject.Replace("{{ResignationDate}}", offboard.ResignationDate.ToString("yyyy-MM-dd"));
			var body = template.Body
				.Replace("{{EmployeeName}}", employeeName)
				.Replace("{{ResignationDate}}", offboard.ResignationDate.ToString("yyyy-MM-dd"))
				.Replace("{{PortalUrl}}", _portalBaseUrl);

			try
			{
				// Send confirmation to employee
				if (!string.IsNullOrWhiteSpace(toEmail))
				{
					await _emailSender.SendEmail(toEmail, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
					AppLogger.Info($"[OFFBOARD][Email][ResignationSubmitted] Sent to employee - offboardId={offboardId}, To={toEmail}");
				}

				return true;
			}
			catch (Exception ex)
			{
				AppLogger.Error($"[OFFBOARD][Email][ResignationSubmitted] Failed - offboardId={offboardId}, Error={ex.Message}", ex);
				return false;
			}
		}

		public async Task<bool> SendRelievingLetterAsync(long offboardId, string letterUrl, string? emailTo, int sentBy)
		{
			if (offboardId <= 0)
				throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
			if (string.IsNullOrWhiteSpace(letterUrl))
				throw new ArgumentException("Invalid letterUrl.", nameof(letterUrl));
			if (sentBy <= 0)
				throw new ArgumentException("Invalid sentBy.", nameof(sentBy));

			var offboard = await _context.EmployeeOffboards
				.AsNoTracking()
				.Include(o => o.Emp)
				.FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive);

			if (offboard == null)
				throw new KeyNotFoundException("Offboarding record not found.");

			var toEmail = string.IsNullOrWhiteSpace(emailTo) ? offboard.PersonalEmail : emailTo;
			if (string.IsNullOrWhiteSpace(toEmail))
			{
				AppLogger.Warn($"[OFFBOARD][Email][RelievingLetter] Aborted - recipient email empty. offboardId={offboardId}");
				return false;
			}

			var companyId = offboard.CompanyId ?? offboard.Emp.CompanyId;
			var branchId = offboard.Emp.BranchId;

			var emailConfig = await _emailConfigurationService.GetAsync(id: 0, companyId: companyId, branchId: branchId, ct: CancellationToken.None);
			if (emailConfig == null)
			{
				AppLogger.Warn($"[OFFBOARD][Email][RelievingLetter] Aborted - email configuration not found. offboardId={offboardId}");
				return false;
			}

			var template = emailConfig.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.EmployeeOffboardingModule && ec.SubModuleName == ModuleConstants.EmployeeOffboardingSubModule_RelievingLetter);
			if (template == null)
			{
				AppLogger.Warn($"[OFFBOARD][Email][RelievingLetter] Aborted - template not found. offboardId={offboardId}");
				return false;
			}

			var employeeName = offboard.Emp?.UserName ?? offboard.EmpId.ToString();
			var subject = template.Subject.Replace("{{EmployeeName}}", employeeName);
			var body = template.Body
				.Replace("{{EmployeeName}}", employeeName)
                .Replace("{{FileUrl}}", letterUrl)
                .Replace("{{FileName}}", Path.GetFileName(letterUrl) ?? "Relieving Letter")
                .Replace("{{PortalUrl}}", _portalBaseUrl);

			try
			{
				await _emailSender.SendEmail(toEmail, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
				AppLogger.Info($"[OFFBOARD][Email][RelievingLetter] Sent - offboardId={offboardId}, To={toEmail}");
				return true;
			}
			catch (Exception ex)
			{
				AppLogger.Error($"[OFFBOARD][Email][RelievingLetter] Failed - offboardId={offboardId}, To={toEmail}, Error: {ex.Message}", ex);
				return false;
			}
		}

        public async Task<bool> SendApprovalRequestAsync(long offboardId, string approvalType, int initiatedBy)
        {
            if (offboardId <= 0) throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
            if (initiatedBy <= 0) throw new ArgumentException("Invalid initiatedBy.", nameof(initiatedBy));

            var offboard = await _context.EmployeeOffboards
                .AsNoTracking()
                .Include(o => o.Emp)
                .FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive);

            if (offboard == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ApprovalRequest] Offboarding not found. offboardId={offboardId}");
                return false;
            }

            var employee = offboard.Emp;

            // Determine approver ids from approvals created for this offboarding so emails are sent to the actual approvers
            var approverIds = await _context.OffboardApprovals
                .AsNoTracking()
                .Where(a => a.OffboardId == offboardId && a.IsActive && (string.IsNullOrWhiteSpace(approvalType) || a.ApprovalType == approvalType))
                .Select(a => a.ApproverId)
                .Distinct()
                .ToListAsync();

            var approverUsers = new List<(int UserId, string Email, string UserName)>();
            if (approverIds.Any())
            {
                approverUsers = await _context.Users
                    .AsNoTracking()
                    .Where(u => approverIds.Contains(u.UserId) && !string.IsNullOrWhiteSpace(u.Email))
                    .Select(u => new { u.UserId, u.Email, u.UserName })
                    .ToListAsync()
                    .ContinueWith(t => t.Result.Select(x => (x.UserId, x.Email!, x.UserName!)).ToList());
            }

            var companyId = offboard.CompanyId ?? employee?.CompanyId ?? Guid.Empty;
            var branchId = employee?.BranchId;

            var emailConfigs = await _emailConfigurationService.GetAsync(id: 0, companyId: companyId, branchId: branchId, ct: CancellationToken.None);
            if (emailConfigs == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ApprovalRequest] Email configuration not found. offboardId={offboardId}");
                return false;
            }

            var template = emailConfigs.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.EmployeeOffboardingModule && ec.SubModuleName == ModuleConstants.EmployeeOffboardingSubModule_ApprovalRequest);
            if (template == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ApprovalRequest] Template not found. offboardId={offboardId}");
                return false;
            }

            var employeeName = employee?.UserName ?? offboard.EmpId.ToString();
            var approverName = approverUsers.Any() ? string.Join(", ", approverUsers.Select(a => a.UserName)) : "Approver";

            var subject = template.Subject
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{ApprovalType}}", approvalType);

			var body = template.Body
				.Replace("{{ApproverName}}", approverName)
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{ResignationDate}}", offboard.ResignationDate.ToString("yyyy-MM-dd"))
				.Replace("{{EmploymentEndDate}}", offboard.EmploymentEndDate.ToString("yyyy-MM-dd"))
                .Replace("{{EmployeeRemarks}}", GetShortRemarks(offboard.EmployeeRemarks))
                .Replace("{{ApprovalType}}", approvalType)
                .Replace("{{PortalUrl}}", _portalBaseUrl);

            try
            {
                // If approvers identified, send each approver an email (sent by the approver)
                if (approverUsers.Any())
                {
                    foreach (var approver in approverUsers)
                    {
                        try
                        {
                            await _emailSender.SendEmail(approver.Email, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
                            AppLogger.Info($"[OFFBOARD][Email][ApprovalRequest] Sent to approver - offboardId={offboardId}, ApproverId={approver.UserId}, To={approver.Email}");
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[OFFBOARD][Email][ApprovalRequest] Failed sending to approver {approver.UserId} - offboardId={offboardId}, Error={ex.Message}", ex);
                        }
                    }
                }
                else
                {
                    // Fallback: send to configured ToAddress (HR) if no approver users found
                    if (!string.IsNullOrWhiteSpace(template.ToAddress))
                    {
                        await _emailSender.SendEmail(template.ToAddress, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
                        AppLogger.Info($"[OFFBOARD][Email][ApprovalRequest] Sent to HR - offboardId={offboardId}, To={template.ToAddress}");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[OFFBOARD][Email][ApprovalRequest] Failed - offboardId={offboardId}, Error={ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> SendExitInterviewInvitationAsync(long offboardId, int invitedBy)
        {
            if (offboardId <= 0) throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
            if (invitedBy <= 0) throw new ArgumentException("Invalid invitedBy.", nameof(invitedBy));

            var offboard = await _context.EmployeeOffboards
                .AsNoTracking()
                .Include(o => o.Emp)
                .FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive);

            if (offboard == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ExitInterviewInvitation] Offboarding not found. offboardId={offboardId}");
                return false;
            }

            var employee = offboard.Emp;
            var toEmail = employee?.PersonalEmail ?? offboard.PersonalEmail;
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                AppLogger.Warn($"[OFFBOARD][Email][ExitInterviewInvitation] Recipient email missing. offboardId={offboardId}");
                return false;
            }

            var companyId = offboard.CompanyId ?? employee?.CompanyId ?? Guid.Empty;
            var branchId = employee?.BranchId;

            var emailConfigs = await _emailConfigurationService.GetAsync(id: 0, companyId: companyId, branchId: branchId, ct: CancellationToken.None);
            if (emailConfigs == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ExitInterviewInvitation] Email configuration not found. offboardId={offboardId}");
                return false;
            }

            var template = emailConfigs.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.EmployeeOffboardingModule && ec.SubModuleName == ModuleConstants.EmployeeOffboardingSubModule_ExitInterviewInvitation);
            if (template == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ExitInterviewInvitation] Template not found. offboardId={offboardId}");
                return false;
            }

            var employeeName = employee?.UserName ?? offboard.EmpId.ToString();
            var subject = template.Subject
                .Replace("{{EmployeeName}}", employeeName);

            var body = template.Body
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{EmploymentEndDate}}", offboard.EmploymentEndDate.ToString("yyyy-MM-dd"))
                .Replace("{{PortalUrl}}", _portalBaseUrl);

            try
            {
                await _emailSender.SendEmail(toEmail, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
                AppLogger.Info($"[OFFBOARD][Email][ExitInterviewInvitation] Sent - offboardId={offboardId}, To={toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[OFFBOARD][Email][ExitInterviewInvitation] Failed - offboardId={offboardId}, To={toEmail}, Error={ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> SendExitInterviewReminderAsync(long offboardId, int reminderBy)
        {
            if (offboardId <= 0) throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
            if (reminderBy <= 0) throw new ArgumentException("Invalid reminderBy.", nameof(reminderBy));

            var offboard = await _context.EmployeeOffboards
                .AsNoTracking()
                .Include(o => o.Emp)
                .FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive);

            if (offboard == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ExitInterviewReminder] Offboarding not found. offboardId={offboardId}");
                return false;
            }

            var employee = offboard.Emp;
            var toEmail = employee?.PersonalEmail ?? offboard.PersonalEmail;
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                AppLogger.Warn($"[OFFBOARD][Email][ExitInterviewReminder] Recipient email missing. offboardId={offboardId}");
                return false;
            }

            var companyId = offboard.CompanyId ?? employee?.CompanyId ?? Guid.Empty;
            var branchId = employee?.BranchId;

            var emailConfigs = await _emailConfigurationService.GetAsync(id: 0, companyId: companyId, branchId: branchId, ct: CancellationToken.None);
            if (emailConfigs == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ExitInterviewReminder] Email configuration not found. offboardId={offboardId}");
                return false;
            }

            var template = emailConfigs.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.EmployeeOffboardingModule && ec.SubModuleName == ModuleConstants.EmployeeOffboardingSubModule_ExitInterviewReminder);
            if (template == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ExitInterviewReminder] Template not found. offboardId={offboardId}");
                return false;
            }

            var employeeName = employee?.UserName ?? offboard.EmpId.ToString();
            var subject = template.Subject
                .Replace("{{EmployeeName}}", employeeName);

            var body = template.Body
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{PortalUrl}}", _portalBaseUrl);

            try
            {
                await _emailSender.SendEmail(toEmail, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
                AppLogger.Info($"[OFFBOARD][Email][ExitInterviewReminder] Sent - offboardId={offboardId}, To={toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[OFFBOARD][Email][ExitInterviewReminder] Failed - offboardId={offboardId}, To={toEmail}, Error={ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> SendRevokeSubmittedAsync(long offboardId, int submittedBy)
        {
            if (offboardId <= 0) throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
            if (submittedBy <= 0) throw new ArgumentException("Invalid submittedBy.", nameof(submittedBy));

            var offboard = await _context.EmployeeOffboards
                .AsNoTracking()
                .Include(o => o.Emp)
                .FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive);

            if (offboard == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][RevokeSubmitted] Offboarding not found. offboardId={offboardId}");
                return false;
            }

            var employee = offboard.Emp;
            var employeeName = employee?.UserName ?? offboard.EmpId.ToString();

            // Determine recipients: employee personal email and reporting manager
            var reportingManagerEmail = string.Empty;
            if (employee?.ReportingTo != null)
            {
                var manager = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == employee.ReportingTo.Value);
                reportingManagerEmail = manager?.Email ?? string.Empty;
            }

            var toEmail = employee?.PersonalEmail ?? offboard.PersonalEmail;
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                AppLogger.Warn($"[OFFBOARD][Email][RevokeSubmitted] Recipient email missing. offboardId={offboardId}");
                return false;
            }

            // load template
            var companyId = offboard.CompanyId ?? employee?.CompanyId ?? Guid.Empty;
            var branchId = employee?.BranchId;

            var emailConfigs = await _emailConfigurationService.GetAsync(id: 0, companyId: companyId, branchId: branchId, ct: CancellationToken.None);
            if (emailConfigs == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][RevokeSubmitted] Email configuration not found. offboardId={offboardId}");
                return false;
            }

            var template = emailConfigs.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.EmployeeOffboardingModule && ec.SubModuleName == ModuleConstants.EmployeeOffboardingSubModule_RevokeSubmitted);
            if (template == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][RevokeSubmitted] Template not found. offboardId={offboardId}");
                return false;
            }

            var subject = template.Subject.Replace("{{EmployeeName}}", employeeName);
            var body = template.Body
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{ResignationDate}}", offboard.ResignationDate.ToString("yyyy-MM-dd"))
                .Replace("{{PortalUrl}}", _portalBaseUrl);

            try
            {
                // Send confirmation to employee
                if (!string.IsNullOrWhiteSpace(toEmail))
                {
                    await _emailSender.SendEmail(toEmail, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
                    AppLogger.Info($"[OFFBOARD][Email][RevokeSubmitted] Sent to employee - offboardId={offboardId}, To={toEmail}");
                }

                if (!string.IsNullOrWhiteSpace(reportingManagerEmail))
                {
                    await _emailSender.SendEmail(reportingManagerEmail, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
                    AppLogger.Info($"[OFFBOARD][Email][RevokeSubmitted] Sent to manager - offboardId={offboardId}, To={reportingManagerEmail}");
                }

                if (!string.IsNullOrWhiteSpace(template.ToAddress))
                {
                    await _emailSender.SendEmail(template.ToAddress, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
                    AppLogger.Info($"[OFFBOARD][Email][RevokeSubmitted] Sent to HR - offboardId={offboardId}, To={template.ToAddress}");
                }

                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[OFFBOARD][Email][RevokeSubmitted] Failed - offboardId={offboardId}, Error={ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> SendApprovalDecisionAsync(long offboardId, string approvalType, string decision, int decisionBy, string? feedback = null)
        {
            if (offboardId <= 0) throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
            if (decisionBy <= 0) throw new ArgumentException("Invalid decisionBy.", nameof(decisionBy));
            if (string.IsNullOrWhiteSpace(decision)) throw new ArgumentException("Invalid decision.", nameof(decision));

            var offboard = await _context.EmployeeOffboards
                .AsNoTracking()
                .Include(o => o.Emp)
                .FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive);

            if (offboard == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ApprovalDecision] Offboarding not found. offboardId={offboardId}");
                return false;
            }

            var employee = offboard.Emp;
            var toEmail = employee?.PersonalEmail ?? offboard.PersonalEmail;
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                AppLogger.Warn($"[OFFBOARD][Email][ApprovalDecision] Recipient email missing. offboardId={offboardId}");
                return false;
            }

            var companyId = offboard.CompanyId ?? employee?.CompanyId ?? Guid.Empty;
            var branchId = employee?.BranchId;

            var emailConfigs = await _emailConfigurationService.GetAsync(id: 0, companyId: companyId, branchId: branchId, ct: CancellationToken.None);
            if (emailConfigs == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ApprovalDecision] Email configuration not found. offboardId={offboardId}");
                return false;
            }

            var template = emailConfigs.FirstOrDefault(ec => ec.ModuleName == ModuleConstants.EmployeeOffboardingModule && ec.SubModuleName == ModuleConstants.EmployeeOffboardingSubModule_ApprovalDecision);
            if (template == null)
            {
                AppLogger.Warn($"[OFFBOARD][Email][ApprovalDecision] Template not found. offboardId={offboardId}");
                return false;
            }

            var employeeName = employee?.UserName ?? offboard.EmpId.ToString();
            var subject = template.Subject
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{ApprovalType}}", string.IsNullOrWhiteSpace(approvalType) ? "N/A" : approvalType)
                .Replace("{{Decision}}", decision);

            var body = template.Body
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{ApprovalType}}", string.IsNullOrWhiteSpace(approvalType) ? "N/A" : approvalType)
                .Replace("{{Decision}}", decision)
                .Replace("{{Feedback}}", string.IsNullOrWhiteSpace(feedback) ? "N/A" : feedback)
                .Replace("{{PortalUrl}}", _portalBaseUrl);

            try
            {
                await _emailSender.SendEmail(toEmail, subject, body, template.ToAddress, template.CcAddress, template.BccAddress);
                AppLogger.Info($"[OFFBOARD][Email][ApprovalDecision] Sent - offboardId={offboardId}, Decision={decision}, To={toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[OFFBOARD][Email][ApprovalDecision] Failed - offboardId={offboardId}, To={toEmail}, Error={ex.Message}", ex);
                return false;
            }
        }

        private static string GetShortRemarks(string? remarks)
        {
            if (string.IsNullOrWhiteSpace(remarks))
                return "N/A";

            var words = remarks.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return "N/A";

            var take = Math.Min(3, words.Length);
            return string.Join(' ', words.Take(take)) + (words.Length > take ? "..." : "");
        }
    }
}
