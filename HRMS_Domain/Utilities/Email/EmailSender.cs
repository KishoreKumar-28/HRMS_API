using HRMS_Domain.Utilities.CustomException;
using HRMS_Domain.Utilities.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
//using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Email
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string bodyHtml, CancellationToken ct = default);
        Task SendEmail(string primaryToEmail, string subject, string bodyHtml, string? toFromConfig = null, string? ccFromConfig = null, string? bccFromConfig = null, string? fromAddress = null, string? fromName = null, CancellationToken ct = default, Dictionary<string, KeyValuePair<string, string>>? attachments = null);
    }

    public sealed class EmailSender : IEmailSender
    {
        private readonly string _apiKey;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public EmailSender(string apiKey, string fromEmail, string fromName)
        {
            _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            _fromEmail = fromEmail ?? throw new ArgumentNullException(nameof(fromEmail));
            _fromName = fromName ?? "HRMS System";
        }

        public async Task SendEmailAsync(string toEmail, string subject, string bodyHtml, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentException("Recipient email is required");

            var client = new SendGridClient(_apiKey);
            var from = new EmailAddress(_fromEmail, _fromName);
            var to = new EmailAddress(toEmail);

            var msg = MailHelper.CreateSingleEmail(from, to, subject, null, bodyHtml);
            var response = await client.SendEmailAsync(msg, ct);

            if (!response.IsSuccessStatusCode)
            {
                var respBody = await response.Body.ReadAsStringAsync(ct);
                throw new EmailSendFailedException($"Email sending failed: {response.StatusCode}", (int)response.StatusCode, respBody);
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
            CancellationToken ct = default, Dictionary<string, KeyValuePair<string, string>>? attachments = null)
        {
            if (string.IsNullOrWhiteSpace(primaryToEmail) && string.IsNullOrWhiteSpace(toFromConfig))
                throw new ArgumentException("At least one recipient (To) email is required");

            var client = new SendGridClient(_apiKey);

            var senderAddress = !string.IsNullOrWhiteSpace(fromAddress) ? fromAddress : _fromEmail;
            var senderName = !string.IsNullOrWhiteSpace(fromName) ? fromName : _fromName;

            var from = new EmailAddress(senderAddress, senderName);

            var toEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(primaryToEmail))
            {
                foreach (var t in primaryToEmail.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    toEmails.Add(t);
            }

            if (!string.IsNullOrWhiteSpace(toFromConfig))
            {
                foreach (var t in toFromConfig.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    toEmails.Add(t);
            }

            var ccList = new List<EmailAddress>();
            var bccList = new List<EmailAddress>();

            if (!string.IsNullOrWhiteSpace(ccFromConfig))
            {
                ccList.AddRange(ccFromConfig.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(c => new EmailAddress(c)));
            }

            if (!string.IsNullOrWhiteSpace(bccFromConfig))
            {
                bccList.AddRange(bccFromConfig.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(b => new EmailAddress(b)));
            }
            List<Attachment> sgAttachments = new List<Attachment>();
            if (attachments != null&& attachments.Count>0)
            {
                AppLogger.Info($"[EmailSender] Attachments found: {attachments.Count} files.");
                foreach(var att in attachments)
                {
                    //var bytes = Encoding.UTF8.GetBytes(att.Value);
                    //var base64Content = Convert.ToBase64String(bytes);
                    if(string.IsNullOrWhiteSpace(att.Value.Value)|| string.IsNullOrWhiteSpace(att.Key)|| string.IsNullOrWhiteSpace(att.Value.Key))
                    {
                        AppLogger.Warn($"[EmailSender] Attachment '{att.Key}' has empty content. Skipping this attachment.");
                        continue;
                    }
                   
                    sgAttachments.Add(new Attachment
                    {
                        Content = att.Value.Value,
                        Filename = att.Key,
                        Type = att.Value.Key,
                        Disposition = "attachment"
                    });
                  
                }
            }

            var msg = new SendGridMessage
            {
                From = from,
                Subject = string.IsNullOrWhiteSpace(subject) ? "HRMS Notification" : subject,
                HtmlContent = bodyHtml
                
            };
            if(sgAttachments.Count>0)
            {
                msg.AddAttachments(sgAttachments);
            }

            msg.AddTos(toEmails.Select(e => new EmailAddress(e)).ToList());
            if (ccList.Any()) msg.AddCcs(ccList);
            if (bccList.Any()) msg.AddBccs(bccList);

            var response = await client.SendEmailAsync(msg, ct);

            if (!response.IsSuccessStatusCode)
            {
                var respBody = await response.Body.ReadAsStringAsync(ct);
                AppLogger.Error($"[EmailSender] Email sending failed | From={senderAddress} ({senderName}) | To={string.Join(",", toEmails)} | StatusCode={response.StatusCode} | ResponseBody={respBody}");
                throw new EmailSendFailedException($"Email sending failed: {response.StatusCode}", (int)response.StatusCode, respBody);
            }

            AppLogger.Info($"[EmailSender] Email sent | From={senderAddress} ({senderName}) | To={string.Join(",", toEmails)}");
        }

    }  
}
