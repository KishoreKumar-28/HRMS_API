using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Event;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Infrastructure.Interfaces.Audit;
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
        private readonly IAuditRepository _audit;
        private readonly INotificationService _notification;

        public EventGreetingService(IEventGreetingRepository greetingRepo, IEventTemplateRepository templateRepo, IEmailSender emailSender, IUserManagement userManagement, IAuditRepository audit, INotificationService notificationService)
        {
            _greetingRepo = greetingRepo;
            _templateRepo = templateRepo;
            _emailSender = emailSender;
            _userRepo = userManagement;
            _audit = audit;
            _notification = notificationService;
        }


        public async Task<long> SendGreetingAsync(EventGreetingDto dto, Guid companyId, int senderUserId, CancellationToken ct = default)
        {
            var template = await _templateRepo.GetByIdAsync(dto.TemplateId, ct)
                ?? throw new KeyNotFoundException("Template not found");
            
            var recipient = await _userRepo.GetByIdAsync(dto.RecipientUserId, ct)
                ?? throw new KeyNotFoundException("Recipient not found");

            var sender = await _userRepo.GetByIdAsync(senderUserId, ct)
                ?? throw new KeyNotFoundException("Sender not found");

            var masterName = template.EventsOption?.EventOptionName; 
            var heading = BuildHeading(masterName, recipient.UserName);
            


            string rendered = template.TemplateHtml
                .Replace("{{RecipientProfileImage}}", recipient.ProfileImage ?? "")
                .Replace("{{RecipientName}}", recipient.UserName ?? "")
                .Replace("{{RecipientDesignation}}", recipient.Designation?.DesignationName ?? "")
                .Replace("{{RecipientEmail}}", recipient.Email ?? "")
                .Replace("{{Heading}}", heading ?? "")                
                .Replace("{{GreetingMessage}}", dto.GreetingMessage ?? "")
                .Replace("{{SenderName}}", sender.UserName ?? "")
                .Replace("{{SenderDesignation}}", sender.Designation?.DesignationName ?? "")
                .Replace("{{SenderEmail}}", sender.Email ?? "");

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

            await _audit.AddAsync(
                "EventGreeting",
                entity.GreetingId.ToString(),
                null,
                new { entity.TemplateId, entity.RecipientUserId, entity.GreetingMessage },
                "[SEND] Event Greeting",
                senderUserId,
                ct
                );

            await _notification.SendNotificationAsync(
                recipient.UserId,
                $"{heading} 🎉",
                $"You have received a {masterName?.ToLower() ?? "special"} greeting from {sender.UserName}.",
                NotificationActions.HOME_WHATS_NEW,
                entity.GreetingId.ToString(),
                ct
    );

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


        private static string BuildHeading(string? masterName, string recipientFirstName)
        {
            
            var key = (masterName ?? string.Empty)
                      .Trim()
                      .ToLowerInvariant()
                      .Replace(" card", "")           // "birthday card" -> "birthday"
                      .Replace("  ", " ");

            if (key.EndsWith("s") && !key.Equals("weddings")) key = key[..^1];

            // Map to the text you want
            return key switch
            {
                "birthday" => $"Happy Birthday, {recipientFirstName}!",
                "work anniversary" => $"Happy Work Anniversary, {recipientFirstName}!",
                "welcome" or "new joinee" => $"Welcome Aboard, {recipientFirstName}!",
                "wedding anniversary" => $"Happy Wedding Anniversary, {recipientFirstName}!",
                _ => $"Best Wishes, {recipientFirstName}!"
            };
        }


    }
}
