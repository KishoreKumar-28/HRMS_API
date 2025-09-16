using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Email
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string bodyHtml, CancellationToken ct = default);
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
                throw new InvalidOperationException($"Email sending failed: {response.StatusCode} | {respBody}");
            }
        }
    }
}
