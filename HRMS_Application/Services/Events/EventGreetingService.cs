using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Event;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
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
        private readonly INotificationConfigurationService _notificationConfigurationService;

        public EventGreetingService(IEventGreetingRepository greetingRepo, IEventTemplateRepository templateRepo, IEmailSender emailSender, IUserManagement userManagement, IAuditRepository audit, INotificationService notificationService, INotificationConfigurationService notificationConfigurationService)
        {
            _greetingRepo = greetingRepo;
            _templateRepo = templateRepo;
            _emailSender = emailSender;
            _userRepo = userManagement;
            _audit = audit;
            _notification = notificationService;
            _notificationConfigurationService = notificationConfigurationService;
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

            var masterName = template.EventsOption?.EventOptionName;
            string subject = $"{BuildHeading(masterName)} 🎉";

            var imageHtml = $@"
<div style='width:100%; text-align:center;'>
    <img src='{template.TemplateImageUrl}'
         alt='Greeting Image'
         style='max-width:100%; height:auto; border-radius:8px; display:block; margin:0 auto;' />
</div>

<!-- Signature Section -->
<div style='width:100%; font-family:Segoe UI, Arial, sans-serif; padding:20px 15px; box-sizing:border-box;'>
    <div style='max-width:600px; margin:0 auto; text-align:left;'>
        <p style='font-size:16px; color:#000; margin:0;'>With regards,</p>
        <p style='font-size:18px; font-weight:600; color:#da4a91; margin:4px 0;'>{sender.UserName}</p>
        <p style='font-size:14px; color:#555; margin:0;'>{sender.Designation?.DesignationName ?? ""}</p>
    </div>
</div>

<hr style='border:none; border-top:1px solid #eee; margin:10px 0 0;'/>
<p style='font-size:12px; color:#888; text-align:center;'>Sent via HRMS Greetings Module</p>";


            var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
                companyId,
                null,                
                ModuleConstants.Events,
                ModuleConstants.Greetings,
                ct
                );

            var config = configs.FirstOrDefault();

            if (config == null)
                AppLogger.Warn("[SendGreetingAsync] No NotificationConfiguration found for Events/EventGreeting — using defaults.");


            foreach (var recipientId in dto.RecipientUserIds)
            {
                var recipient = await _userRepo.GetByIdAsync(recipientId, ct)
                    ?? throw new KeyNotFoundException($"Recipient {recipientId} not found.");

                // Send email
                await _emailSender.SendEmailAsync(
                    recipient.Email,
                    subject,
                    imageHtml,
                    ct
                );

                // Save record in EventGreeting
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

                // Audit log
                await _audit.AddAsync(
                    "EventGreeting",
                    entity.GreetingId.ToString(),
                    null,
                    new { entity.TemplateId, entity.RecipientUserId, entity.GreetingImageUrl },
                    "[SEND] Event Greeting",
                    senderUserId,
                    ct
                );

                string notifTitle = config?.Title ?? subject;
                string notifMessage = config?.Description
                    ?? $"You have received a {masterName?.ToLower() ?? "special"} greeting from {sender.UserName}.";
                string notifAction = config?.Action ?? NotificationActions.HOME_WHATS_NEW;

                // Push notification
                await _notification.SendNotificationAsync(
                    recipient.UserId,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.GreetingId.ToString(),
                    ct
                );
                AppLogger.Info($"[SendGreetingAsync] Notification sent to recipient {recipient.UserName} (UserId={recipient.UserId})");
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
