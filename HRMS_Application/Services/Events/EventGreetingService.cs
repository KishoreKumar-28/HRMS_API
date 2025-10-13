using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Infrastructure.Interfaces.Event;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Events
{
    public class EventGreetingService : IEventGreetingService
    {
        private readonly IEventGreetingRepository _greetingRepo;
        private readonly IEventTemplateRepository _templateRepo;        
        private readonly IEmailSender _emailSender;
        private readonly IUserManagement _userRepo;

        public EventGreetingService(IEventGreetingRepository greetingRepo, IEventTemplateRepository templateRepo, IEmailSender emailSender, IUserManagement userManagement)
        {
            _greetingRepo = greetingRepo;
            _templateRepo = templateRepo;
            _emailSender = emailSender;
            _userRepo = userManagement;
        }


        public async Task<long> SendGreetingAsync(EventGreetingDto dto, Guid companyId, int senderUserId, CancellationToken ct = default)
        {
            var template = await _templateRepo.GetByIdAsync(dto.TemplateId, ct)
                ?? throw new KeyNotFoundException("Template not found");
            
            var recipient = await _userRepo.GetByIdAsync(dto.RecipientUserId, ct)
                ?? throw new KeyNotFoundException("Recipient not found");

            var sender = await _userRepo.GetByIdAsync(senderUserId, ct)
                ?? throw new KeyNotFoundException("Sender not found");

            var dynamicContent = $@"
        <div style='text-align:left;padding:20px;'>
            <div style='display:flex;align-items:center;margin-bottom:15px;'>
                <img src='{recipient.ProfileImage}' alt='{recipient.UserName}' 
                     style='width:50px;height:50px;border-radius:50%;margin-right:10px;' />
                <div>
                    <strong>{recipient.UserName}</strong><br/>
                    <span style='font-size:13px;color:#555;'>{recipient.Designation.DesignationName}</span><br/>
                    <span style='font-size:12px;color:#777;'>{recipient.Email}</span>
                </div>
            </div>
            <h2 style='font-size:22px;color:#333;'>Wish you many more Happy {template.EventsOption.EventOptionName}, {recipient.UserName}!</h2>
            <p style='font-size:18px;color:#444;margin-top:10px;'>{dto.GreetingMessage}</p>
            <p style='font-size:14px;color:#888;margin-top:20px;'>— Sent by {sender.UserName}</p>
            <p style='font-size:14px;color:#888;margin-top:20px;'>— Sent by {sender.Designation.DesignationName}</p>
            <p style='font-size:14px;color:#888;margin-top:20px;'>— Sent by {sender.Email}</p>
        </div>";


            string rendered;
            if (template.TemplateHtml.Contains("{{DynamicContent}}"))
            {
                rendered = template.TemplateHtml.Replace("{{DynamicContent}}", dynamicContent);
            }
            else
            {
                
                rendered = template.TemplateHtml.Replace("</body>", $"{dynamicContent}</body>");
            }            

            await _emailSender.SendEmailAsync(
                recipient.Email,
                $"{template.EventsOption.EventOptionName} Greetings 🎉",
                rendered,
                ct
            );
            
            var entity = new EventGreeting
            {
                TemplateId = template.TemplateId,
                RecipientUserId = recipient.UserId,
                SenderUserId = senderUserId,
                CompanyId = companyId,
                GreetingMessage = dto.GreetingMessage,
                RenderedTemplate = rendered,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _greetingRepo.AddAsync(entity, ct);

            return entity.GreetingId;
        }

        public async Task<IEnumerable<EventGreetingGetDto>> GetSentGreetingsAsync(int senderId, Guid companyId, CancellationToken ct = default)
        {
            var entities = await _greetingRepo.GetSentGreetingsAsync(senderId, companyId, ct);
            return entities.Select(g => new EventGreetingGetDto
            {
                GreetingId = g.GreetingId,
                TemplateName = g.Template.TemplateName,
                EventOptionName = g.Template.EventsOption.EventOptionName,
                GreetingMessage = g.GreetingMessage,
                RenderedTemplate = g.RenderedTemplate,
                SenderName = g.SenderUser.UserName,
                RecipientName = g.RecipientUser.UserName,
                RecipientEmail = g.RecipientUser.Email,
                CreatedAt = g.CreatedAt
            });
        }

        public async Task<IEnumerable<EventGreetingGetDto>> GetReceivedGreetingsAsync(int recipientId, Guid companyId, CancellationToken ct = default)
        {
            var entities = await _greetingRepo.GetReceivedGreetingsAsync(recipientId, companyId, ct);
            return entities.Select(g => new EventGreetingGetDto
            {
                GreetingId = g.GreetingId,
                TemplateName = g.Template.TemplateName,
                EventOptionName = g.Template.EventsOption.EventOptionName,
                GreetingMessage = g.GreetingMessage,
                RenderedTemplate = g.RenderedTemplate,
                SenderName = g.SenderUser.UserName,
                RecipientName = g.RecipientUser.UserName,
                RecipientEmail = g.RecipientUser.Email,
                CreatedAt = g.CreatedAt
            });
        }


    }
}
