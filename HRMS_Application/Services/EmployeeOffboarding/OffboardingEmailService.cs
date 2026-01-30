using HRMS_Application.Interfaces.Email;
using HRMS_Domain.Utilities.Email;
using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Utilities.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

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

			// NOTE: Module/submodule constants for Offboarding are not present yet; using literal keys.
			var template = emailConfig.FirstOrDefault(ec => ec.ModuleName == "EmployeeOffboarding" && ec.SubModuleName == "RelievingLetter");
			if (template == null)
			{
				AppLogger.Warn($"[OFFBOARD][Email][RelievingLetter] Aborted - template not found. offboardId={offboardId}");
				return false;
			}

			var employeeName = offboard.Emp?.UserName ?? offboard.EmpId.ToString();
			var subject = template.Subject.Replace("{{EmployeeName}}", employeeName);
			var body = template.Body
				.Replace("{{EmployeeName}}", employeeName)
				.Replace("{{LetterUrl}}", letterUrl)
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
	}
}
