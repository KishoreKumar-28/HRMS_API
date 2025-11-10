using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Event;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Event;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        private readonly CurrentUserAccessor _user;

        public EventGreetingService(IEventGreetingRepository greetingRepo, IEventTemplateRepository templateRepo, IEmailSender emailSender, IUserManagement userManagement, IAuditRepository audit, INotificationService notificationService, INotificationConfigurationService notificationConfigurationService, CurrentUserAccessor currentUserAccessor)
        {
            _greetingRepo = greetingRepo;
            _templateRepo = templateRepo;
            _emailSender = emailSender;
            _userRepo = userManagement;
            _audit = audit;
            _notification = notificationService;   
            _user = currentUserAccessor;
        }


        public async Task<List<long>> SendGreetingAsync(EventGreetingDto dto, Guid companyId, int senderUserId, CancellationToken ct = default)
        { 
            var createdIds = new List<long>();

            if (dto.RecipientUserIds == null || !dto.RecipientUserIds.Any())
                throw new ValidationException("At least one recipient is required.");

            var template = await _templateRepo.GetByIdAsync(dto.TemplateId, ct)
                ?? throw new KeyNotFoundException("Template not found.");

            var sender = await _userRepo.GetByIdAsync(senderUserId, ct)
                ?? throw new KeyNotFoundException("Sender not found.");

            var masterName = template.EventsOption?.EventOptionName ?? "Greeting";

            var emailConfig = await _user.GetEmailConfigurationAsync(
                companyId,
                null,
                ModuleConstants.Events,
                ModuleConstants.Greetings,
                ct);

            if (emailConfig == null)
                throw new InvalidOperationException("Email configuration for Greetings not found.");
            
            foreach (var recipientId in dto.RecipientUserIds)
            {
                var recipient = await _userRepo.GetByIdAsync(recipientId, ct)
                    ?? throw new KeyNotFoundException($"Recipient {recipientId} not found.");
                
                string htmlBody = emailConfig.Body
                    .Replace("{{GreetingTitle}}", masterName)
                    .Replace("{{GreetingImageUrl}}", template.TemplateImageUrl ?? string.Empty)
                    .Replace("{{SenderName}}", sender.UserName ?? string.Empty)
                    .Replace("{{SenderDesignation}}", sender.Designation?.DesignationName ?? string.Empty)
                    .Replace("{{RecipientName}}", recipient.UserName ?? string.Empty)
                    .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString());

                string subject = emailConfig.Subject
                    .Replace("{{GreetingTitle}}", masterName)
                    .Replace("{{SenderName}}", sender.UserName ?? string.Empty);

                await _emailSender.SendEmail(
                    recipient.Email,
                    subject,
                    htmlBody,
                    emailConfig.ToAddress,
                    emailConfig.CcAddress,
                    emailConfig.BccAddress,
                    emailConfig.FromAddress,
                    emailConfig.FromName,
                    ct);

                var entity = new EventGreeting
                {
                    TemplateId = template.TemplateId,
                    RecipientUserId = recipientId,
                    SenderUserId = senderUserId,
                    CompanyId = companyId,
                    GreetingImageUrl = template.TemplateImageUrl,
                    SentNote = $"Sent {masterName} greeting to {recipient.UserName}",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                await _greetingRepo.AddAsync(entity, ct);
                createdIds.Add(entity.GreetingId);

                await _audit.AddAsync(
                    "EventGreeting",
                    entity.GreetingId.ToString(),
                    null,
                    new { entity.TemplateId, entity.RecipientUserId, entity.GreetingImageUrl },
                    "[SEND] Event Greeting Email Sent",
                    senderUserId,
                    ct
                );

                var notifConfig = await _user.GetByCompanyModuleAsync(
                    companyId,
                    null,
                    ModuleConstants.Events,
                    ModuleConstants.Greetings,
                    ct);

                string notifTitle = notifConfig?.Title ?? $"{masterName} 🎉";
                string notifMessage = notifConfig?.Description
                    ?? $"You have received a {masterName.ToLower()} greeting from {sender.UserName}.";
                string notifAction = notifConfig?.Action ?? NotificationActions.HOME_WHATS_NEW;

                await _notification.SendNotificationAsync(
                    recipient.UserId,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.GreetingId.ToString(),
                    ct
                );

                AppLogger.Info($"[SendGreetingAsync] Greeting sent to {recipient.UserName} (UserId={recipient.UserId})");
            }

            return createdIds;
        }


        public async Task<IEnumerable<EventGreetingGetDto>> GetSentGreetingsAsync(int senderId, Guid companyId, CancellationToken ct = default)
        {
            var entities = await _greetingRepo.GetSentGreetingsAsync(senderId, companyId, ct);
            return entities.Select(g => new EventGreetingGetDto
            {
                GreetingId = g.GreetingId,
                TemplateName = g.Template.TemplateName,
                EventOptionName = g.Template.EventsOption.EventOptionName,
                GreetingImageUrl = g.GreetingImageUrl,                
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
                GreetingImageUrl = g.GreetingImageUrl,                
                SenderName = g.SenderUser.UserName,
                RecipientName = g.RecipientUser.UserName,
                RecipientEmail = g.RecipientUser.Email,
                CreatedAt = g.CreatedAt
            });
        }


        private static string BuildHeading(string? masterName)
        {
            var key = (masterName ?? string.Empty)
                      .Trim()
                      .ToLowerInvariant()
                      .Replace(" card", "");

            return key switch
            {
                "birthday" => "Happy Birthday",
                "work anniversary" => "Happy Work Anniversary",
                "welcome" or "new joinee" => "Welcome Aboard",
                "wedding anniversary" => "Happy Wedding Anniversary",
                _ => "Best Wishes"
            };
        }


    }
}
