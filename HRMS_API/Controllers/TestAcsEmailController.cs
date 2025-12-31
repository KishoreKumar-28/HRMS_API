using HRMS_Domain.Utilities.Email;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestAcsEmailController : ControllerBase
    {
        private readonly IAcsEmailSender _emailSender;

        public TestAcsEmailController(IAcsEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        /// <summary>
        /// Test Azure Communication Service Email
        /// </summary>
        /// <param name="toEmail">Recipient email address</param>
        [HttpPost("send")]
        public async Task<IActionResult> SendTestEmail(
            [FromQuery] string toEmail,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                return BadRequest("Recipient email is required.");

            string subject = "ACS Email Test - HRMS";
            string bodyHtml = @"
                <h2>Azure Communication Service Email Test</h2>
                <p>This is a test email sent from <b>Kryptos HRMS</b>.</p>
                <p>If you received this email, ACS Email is working correctly ✅</p>
                <br/>
                <p><b>Regards,</b><br/>HRMS Support Team</p>
            ";

            await _emailSender.SendEmailAsync(
                toEmail,
                subject,
                bodyHtml,
                ct
            );

            return Ok(new
            {
                Message = "Test email sent successfully using Azure Communication Service.",
                To = toEmail
            });
        }
    }
}
