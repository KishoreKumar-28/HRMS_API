using Azure;
using Azure.Communication.Email;
using HRMS_Domain.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Email
{
    public interface IAcsEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string bodyHtml, CancellationToken ct = default);
        Task SendEmail(
        string primaryToEmail,
        string subject,
        string bodyHtml,
        string? toFromConfig = null,
        string? ccFromConfig = null,
        string? bccFromConfig = null,
        string? fromAddress = null, 
        string? fromName = null,
        CancellationToken ct = default,
        Dictionary<string, KeyValuePair<string, string>>? attachments = null);
    }
    public sealed class AcsEmailSender : IAcsEmailSender
    {
        private readonly EmailClient _emailClient;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public AcsEmailSender(string endpoint, string accessKey, string fromEmail, string fromName)
        {
            _emailClient = new EmailClient(new Uri(endpoint), new AzureKeyCredential(accessKey));
            _fromEmail = fromEmail;
            _fromName = fromName;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string bodyHtml, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentException("Recipient email is required");

            var emailMessage = new EmailMessage(
                senderAddress: _fromEmail,
                content: new EmailContent(subject)
                {
                    Html = bodyHtml
                },
                recipients: new EmailRecipients(
                    new[] { new EmailAddress(toEmail) }
                )
            );

            try
            {
                var response = await _emailClient.SendAsync(
                    WaitUntil.Completed,
                    emailMessage,
                    ct);

                AppLogger.Info($"[ACS Email] Email sent to {toEmail}");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[ACS Email] Failed to send email: {ex.Message}");
                throw;
            }
        }

        public async Task SendEmail(
            string primaryToEmail,
            string subject,
            string bodyHtml,
            string? toFromConfig = null,
            string? ccFromConfig = null,
            string? bccFromConfig = null,
            string? fromAddress = null,
            string? fromName = null,
            CancellationToken ct = default,
            Dictionary<string, KeyValuePair<string, string>>? attachments = null)
        {
            if (string.IsNullOrWhiteSpace(primaryToEmail) &&
                string.IsNullOrWhiteSpace(toFromConfig))
            {
                throw new ArgumentException("At least one recipient (To) email is required");
            }
           
            string senderEmail = !string.IsNullOrWhiteSpace(fromAddress)
                ? fromAddress
                : _fromEmail;

            var toList = new List<EmailAddress>();

            if (!string.IsNullOrWhiteSpace(primaryToEmail))
                toList.Add(new EmailAddress(primaryToEmail.Trim()));

            if (!string.IsNullOrWhiteSpace(toFromConfig))
            {
                toList.AddRange(
                    toFromConfig
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(t => new EmailAddress(t)));
            }

            
            List<EmailAddress>? ccList = null;
            if (!string.IsNullOrWhiteSpace(ccFromConfig))
            {
                ccList = ccFromConfig
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(c => new EmailAddress(c))
                    .ToList();
            }

            List<EmailAddress>? bccList = null;
            if (!string.IsNullOrWhiteSpace(bccFromConfig))
            {
                bccList = bccFromConfig
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(b => new EmailAddress(b))
                    .ToList();
            }
        
            var emailContent = new EmailContent(
                string.IsNullOrWhiteSpace(subject) ? "HRMS Notification" : subject)
            {
                Html = bodyHtml
            };
    
            var emailMessage = new EmailMessage(
                senderAddress: senderEmail,
                content: emailContent,
                recipients: new EmailRecipients(
                    to: toList,
                    cc: ccList,
                    bcc: bccList
                )
            );
          
            if (attachments != null && attachments.Count > 0)
            {
                foreach (var att in attachments)
                {
                    if (string.IsNullOrWhiteSpace(att.Key) ||
                        string.IsNullOrWhiteSpace(att.Value.Key) ||
                        string.IsNullOrWhiteSpace(att.Value.Value))
                    {
                        AppLogger.Warn($"[ACS Email] Invalid attachment skipped: {att.Key}");
                        continue;
                    }

                    emailMessage.Attachments.Add(
                        new EmailAttachment(
                            att.Key,               
                            att.Value.Key,         
                            BinaryData.FromString(att.Value.Value) 
                        ));
                }
            }

            try
            {
                await _emailClient.SendAsync(
                    WaitUntil.Completed,
                    emailMessage,
                    ct);

                AppLogger.Info(
                    $"[ACS Email] Sent | From={senderEmail} | To={string.Join(",", toList.Select(t => t.Address))}");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[ACS Email] Failed: {ex.Message}");
                throw;
            }
        }

    }
}
