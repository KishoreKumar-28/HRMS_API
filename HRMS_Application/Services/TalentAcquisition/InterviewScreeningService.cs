using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.Notifications;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using OpenXmlPowerTools;
using System.Text.Json;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class InterviewService : IInterviewService
    {
        private readonly IInterviewRepository _repo;
        private readonly IMRFRepo _mrfrepo;
        private readonly IAuditRepository _auditRepo;
        private readonly IEmailSender _emailSender;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserManagementService _userRepo;
        private readonly INotificationConfigurationService _notificationConfigurationService;
        private readonly INotificationService _notification;
        private readonly IStatusRepository _statusRepository;
        public InterviewService(IInterviewRepository repo, IAuditRepository auditRepo, IEmailSender emailSender, CurrentUserAccessor currentUser, IUserManagementService user, INotificationConfigurationService notificationConfigurationService, IMRFRepo mRFRepo, INotificationService notification,IStatusRepository statusRepository)
        {
            _repo = repo;
            _auditRepo = auditRepo;
            _emailSender = emailSender;
            _currentUser = currentUser;
            _mrfrepo = mRFRepo;
            _userRepo = user;
            _notification = notification;
            _notificationConfigurationService = notificationConfigurationService;
            _statusRepository = statusRepository;
        }

        public async Task<PagedResult<CandidateScreeningDto>> GetCandidatesWithInterviewsAsync(
      int? candidateScreeningId,
      bool? isActive,
      int? interviewStatusId,
      string? searchText,
      int pageNo,
      int pageSize,
      Guid companyId,
      short? branchId,
      CancellationToken ct = default)
        {
            var (items, totalCount) = await _repo.GetCandidatesWithInterviewsAsync(
                candidateScreeningId,
                isActive,
                interviewStatusId,
                searchText,
                companyId,
                branchId,
                pageNo,
                pageSize,
                ct);

            var result = items.Select(c => new CandidateScreeningDto
            {
                CandidateId = c.CandidateId,
                Mrfid = c.Mrfid,
                DepartmentId = c.DepartmentId,
                CandidateName = c.CandidateName,
                Gender = c.Gender,
                ResumeName = c.ResumeName ?? "",
                ResumeUrl = c.ResumeUrl ?? "",
                //Dob = c.Dob,
                EmailId = c.EmailId,
                ContactNumber = c.ContactNumber,
                HighestQualification = c.HighestQualification,
                Specialization = c.Specialization,
                Institution = c.Institution,
                //EducationStartDate = c.EducationStartDate,
                //EducationEndDate = c.EducationEndDate,
                Percentage = c.Percentage,
                CurrentCtc = c.CurrentCtc,
                ExpectedCtc = c.ExpectedCtc,
                NoticePeriod = c.NoticePeriod ?? "",
                Location = c.Location,
                Hrremark = c.Hrremark,
                EmployeeSource = c.EmployeeSource,
                ReferralEmployeeId = c.ReferralEmployeeId,
                StatusId = c.StatusId,
                Status = c.Status?.StatusAction ?? string.Empty,
                IsActive = c.IsActive,
                IsAddCandidate = c.IsAddCandidate,
                CreatedAt = c.CreatedAt,
                CreatedBy = c.CreatedBy,
                EditedAt = c.EditedAt,
                EditedBy = c.EditedBy,

                // Map Interviews (existing)
                Interviews = c.Interviews
        .Where(i => i.IsActive && (!interviewStatusId.HasValue || i.StatusId == interviewStatusId.Value))
        .Select(i => new InterviewDto
        {
            InterviewId = i.InterviewId,
            CandidateScreeningId = i.CandidateScreeningId,
            InterviewModeId = i.InterviewModeId,
            InterviewModeName = i.InterviewMode?.InterviewModeName ?? "",
            ScheduledDate = i.ScheduledDate,
            InterviewRound = i.InterviewRound,
            PrimaryInterviewerId = i.PrimaryInterviewer,
            PrimaryInterviewerName = i.PrimaryInterviewerNavigation.UserName,
            SecondaryInterviewerId = i.SecondaryInterviewer,
            SecondaryIterviewerName = i.SecondaryInterviewerNavigation?.UserName??"",
            FromTime = i.FromTime ?? "",
            ToTime = i.ToTime ?? "",
            MeetingLink = i.MeetingLink,
            IsActive = i.IsActive,
            StatusId = i.StatusId,
            Status = i.Status?.StatusAction ?? "",
            CreatedAt = i.CreatedAt,
            UpdatedAt = i.UpdatedAt
        })
        .ToList(),

                Experiences = c.CandidateExperiences?
        .Where(e => e.IsActive)
        .OrderByDescending(e => e.StartDate)
        .Select(e => new CandidateExperienceDto
        {
            ExperienceId = e.ExperienceId,
            Experience = e.Experience,
            JobTitle = e.JobTitle,
            CompanyName = e.CompanyName,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            Address = e.Address,
            ContactInfo = e.ContactInfo,
            CandidateId = e.CandidateId,
            CreatedBy = e.CreatedBy,
            EditedBy = e.EditedBy,
            CreatedAt = e.CreatedAt,
            EditedAt = e.EditedAt,
            IsActive = e.IsActive
        })
        .ToList() ?? new List<CandidateExperienceDto>()
            }).ToList();

            return new PagedResult<CandidateScreeningDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public string FormatTime(string? time)
        {
            if (string.IsNullOrWhiteSpace(time))
                return string.Empty;

            // Try parsing common time formats
            if (DateTime.TryParse(time, out var parsedTime))
                return parsedTime.ToString("hh.mm tt");

            return time; // fallback if parsing fails
        }

        public string GetInterviewLocation(string interviewMode)
        {
            return interviewMode switch
            {
                InterviewModeConstants.FaceToFace => InterviewLocationConstants.Office,
                InterviewModeConstants.Virtual => InterviewLocationConstants.Online,
                InterviewModeConstants.Telephonic => InterviewLocationConstants.Phone,
                _ => string.Empty
            };
        }

        public async Task<bool> CreateInterviewAsync(
    InterviewCreateDto dto,
    int loggedInUserId,
    CancellationToken ct = default)
        {
            
            var statusId = await _repo.GetCandidateStatusIdAsync(dto.CandidateScreeningId, ct);
            if (statusId == null)
                throw new InvalidOperationException("Candidate not found or inactive.");

            var status = await _statusRepository.GetStatusByAction(StatusConstants.Approved, ct);
            int approvedStatusId = status?.StatusId ?? throw new Exception("Approved status not found in the system.");
            if (statusId != approvedStatusId)
                throw new InvalidOperationException("Interview can only be scheduled for Approved candidates.");

           
            var hasRejectedInterview = await _repo.HasRejectedInterviewAsync(dto.CandidateScreeningId, ct);
            if (hasRejectedInterview)
                throw new InvalidOperationException("Cannot schedule an interview for a candidate with a previously rejected interview.");

           
            var isPrimaryBusy = await _repo.IsInterviewerBusyAsync(
                dto.PrimaryInterviewer,
                dto.ScheduledDate,
                dto.FromTime,
                dto.ToTime,
                null,
                ct);

            if (isPrimaryBusy)
                throw new InvalidOperationException("Primary interviewer is already assigned to another interview at this time.");

            if (dto.SecondaryInterviewer.HasValue)
            {
                var isSecondaryBusy = await _repo.IsInterviewerBusyAsync(
                    dto.SecondaryInterviewer.Value,
                    dto.ScheduledDate,
                    dto.FromTime,
                    dto.ToTime,
                    null,
                    ct);

                if (isSecondaryBusy)
                    throw new InvalidOperationException("Secondary interviewer is already assigned to another interview at this time.");
            }
            if (dto.SecondaryInterviewer == 0)
                dto.SecondaryInterviewer = null;

            var entity = new Interview
            {
                CandidateScreeningId = dto.CandidateScreeningId,
                InterviewModeId = dto.InterviewModeId,
                ScheduledDate = dto.ScheduledDate,
                InterviewRound = dto.InterviewRound,
                PrimaryInterviewer = dto.PrimaryInterviewer,
                SecondaryInterviewer = dto.SecondaryInterviewer,
                FromTime = dto.FromTime,
                ToTime = dto.ToTime,
                MeetingLink = dto.MeetingLink,
                CompanyId = _currentUser.CompanyId(),
                BranchId = (short?)_currentUser.BranchId(),
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.SaveAsync(entity, ct);

            // Audit
            var auditData = new
            {
                entity.InterviewId,
                entity.CandidateScreeningId,
                entity.InterviewModeId,
                entity.ScheduledDate,
                entity.InterviewRound,
                entity.PrimaryInterviewer,
                entity.SecondaryInterviewer,
                entity.FromTime,
                entity.ToTime,
                entity.MeetingLink,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.IsActive
            };

            var auditId = await _auditRepo.AddAsync(
                nameof(Interview),
                entity.InterviewId.ToString(),
                null,
                auditData,
                "Created new interview",
                loggedInUserId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
            _currentUser.CompanyId(),
            null,
            ModuleConstants.Interview,
            ModuleConstants.InterviewSchedule,
            ct
        );
            if (configs != null)
            {
                var config = configs.FirstOrDefault();
                if (config != null)
                {
                    string notifTitle = config?.Title ?? "";
                    string notifMessage = config?.Description ?? "";
                    string notifAction = config?.Action ?? NotificationActions.VIEW_PROFILE;

                    if (dto.PrimaryInterviewer > 0)
                    {
                        await _notification.SendNotificationAsync(
                            dto.PrimaryInterviewer, notifTitle, notifMessage, notifAction, entity.InterviewId.ToString(), ct);
                    }

                    if (dto.SecondaryInterviewer.HasValue && dto.SecondaryInterviewer.Value > 0)
                    {
                        await _notification.SendNotificationAsync(
                            dto.SecondaryInterviewer.Value, notifTitle, notifMessage, notifAction, entity.InterviewId.ToString(), ct);
                    }
                }
            }

            var candidateInfo = await _repo.GetCandidateEmailAsync(dto.CandidateScreeningId, ct);   
            var interviewerInfo = await _repo.GetUserEmailAsync(dto.PrimaryInterviewer, ct);
            
           
            var interviewMode = await _repo.GetInterviewModeNameAsync(dto.InterviewModeId, ct);    
            var companyName = _currentUser.CompanyName;
            if(interviewMode==InterviewModeConstants.Telephonic || interviewMode==InterviewModeConstants.FaceToFace)
                dto.MeetingLink = string.Empty; // Clear meeting link for non-virtual interviews
            var interviewLocation = GetInterviewLocation(interviewMode);
            var placeholders = new Dictionary<string, string?>
            {
                ["{CandidateName}"] = candidateInfo.CandidateName.ToString() ?? string.Empty,
                ["{InterviewRound}"] = dto.InterviewRound?.ToString() ?? string.Empty,
                ["{InterviewMode}"] = interviewMode.ToString() ?? string.Empty,
                ["{InterviewLocation}"] = interviewLocation ?? string.Empty,
                ["{Date}"] = dto.ScheduledDate.ToString("dd-MMM-yyyy"),
                ["{FromTime}"] = FormatTime(dto.FromTime?.ToString())?? string.Empty,
                ["{ToTime}"] = FormatTime(dto.ToTime?.ToString())?? string.Empty,
                ["{MeetingLink}"] = dto.MeetingLink ?? string.Empty,
                ["{InterviewerName}"] = interviewerInfo.UserName ?? string.Empty,
                ["{CompanyName}"] = companyName ?? string.Empty
            };
           

            static string ApplyPlaceholders(string template, Dictionary<string, string?> map)
            {
                if (string.IsNullOrEmpty(template)) return string.Empty;
                foreach (var kvp in map)
                    template = template.Replace(kvp.Key, kvp.Value ?? string.Empty);
                return template;
            }

            try
            {
                var interviewerTemplate = await _currentUser.GetEmailConfigurationAsync(
                    (Guid)entity.CompanyId,
                    null,
                    ModuleConstants.Interview,
                    ModuleConstants.InterviewSchedule,
                    ct);

                if (interviewerTemplate != null && !string.IsNullOrWhiteSpace(interviewerInfo.Email))
                {
                    var subject = ApplyPlaceholders(interviewerTemplate.Subject ?? string.Empty, placeholders);
                    var body = ApplyPlaceholders(interviewerTemplate.Body ?? string.Empty, placeholders);

                    var toAddr = string.IsNullOrWhiteSpace(interviewerTemplate.ToAddress) ? interviewerInfo.Email : interviewerTemplate.ToAddress;
                    var cc = interviewerTemplate.CcAddress;
                    var bcc = interviewerTemplate.BccAddress;
                    var from = interviewerTemplate.FromAddress;
                    var fromName = interviewerTemplate.FromName;

                    try
                    {
                        await _emailSender.SendEmail(
                          toAddr,
                          subject,
                          body,
                          toAddr,
                          cc,
                          bcc,
                          from,
                          fromName,
                          ct);
                        AppLogger.Info($"[Interview] Primary interviewer email sent successfully to {toAddr} for InterviewId={entity.InterviewId}");
                    }
                    catch(Exception ex)
                    {
                        AppLogger.Error($"[Interview] Failed to send primary interviewer email: {ex}");
                    }
                }
                if (dto.SecondaryInterviewer.HasValue && dto.SecondaryInterviewer.Value > 0)
                {
                    var secondaryInterviewerInfo = await _repo.GetUserEmailAsync((int)dto.SecondaryInterviewer, ct);

                    if (interviewerTemplate != null && !string.IsNullOrWhiteSpace(secondaryInterviewerInfo.Email))
                    {
                        var placeholdersSecondary = new Dictionary<string, string?>
                        {
                            ["{CandidateName}"] = candidateInfo.CandidateName.ToString() ?? string.Empty,
                            ["{InterviewRound}"] = dto.InterviewRound?.ToString() ?? string.Empty,
                            ["{InterviewMode}"] = interviewMode.ToString() ?? string.Empty,
                            ["{InterviewLocation}"] = interviewLocation ?? string.Empty,
                            ["{Date}"] = dto.ScheduledDate.ToString("dd-MMM-yyyy"),
                            ["{FromTime}"] = FormatTime(dto.FromTime?.ToString()) ?? string.Empty,
                            ["{ToTime}"] = FormatTime(dto.ToTime?.ToString()) ?? string.Empty,
                            ["{MeetingLink}"] = dto.MeetingLink ?? string.Empty,
                            ["{InterviewerName}"] = secondaryInterviewerInfo.UserName ?? string.Empty,
                            ["{CompanyName}"] = companyName ?? string.Empty
                        };

                        var subject = ApplyPlaceholders(interviewerTemplate.Subject ?? string.Empty, placeholdersSecondary);
                        var body = ApplyPlaceholders(interviewerTemplate.Body ?? string.Empty, placeholdersSecondary);

                        var toAddr = string.IsNullOrWhiteSpace(interviewerTemplate.ToAddress) ? secondaryInterviewerInfo.Email : interviewerTemplate.ToAddress;
                        var cc = interviewerTemplate.CcAddress;
                        var bcc = interviewerTemplate.BccAddress;
                        var from = interviewerTemplate.FromAddress;
                        var fromName = interviewerTemplate.FromName;
                        try
                        {
                            await _emailSender.SendEmail(
                              toAddr,
                              subject,
                              body,
                              toAddr,
                              cc,
                              bcc,
                              from,
                              fromName,
                              ct);
                            AppLogger.Info($"[Interview] Secondary interviewer email sent successfully to {toAddr} for InterviewId={entity.InterviewId}");
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[Interview] Failed to send secondary interviewer email: {ex}");
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Interview] Failed to send interviewer email: {ex}");
            }

            try
            {
                var candidateTemplate = await _currentUser.GetEmailConfigurationAsync(
                    (Guid)entity.CompanyId,
                    null,
                    ModuleConstants.Interview,
                    ModuleConstants.CandidateInterviewSchedule,
                    ct);

                if (candidateTemplate != null && !string.IsNullOrWhiteSpace(candidateInfo.Email))
                {
                    var subject = ApplyPlaceholders(candidateTemplate.Subject ?? string.Empty, placeholders);
                    var body = ApplyPlaceholders(candidateTemplate.Body ?? string.Empty, placeholders);

                    var toAddr = string.IsNullOrWhiteSpace(candidateTemplate.ToAddress) ? candidateInfo.Email : candidateTemplate.ToAddress;
                    var cc = candidateTemplate.CcAddress;
                    var bcc = candidateTemplate.BccAddress;
                    var from = candidateTemplate.FromAddress;
                    var fromName = candidateTemplate.FromName;
                    try
                    {
                        await _emailSender.SendEmail(
                         toAddr,
                         subject,
                         body,
                         toAddr,
                         cc,
                         bcc,
                         from,
                         fromName,
                         ct);
                        AppLogger.Info($"[Interview] Candidate email sent successfully to {toAddr} for InterviewId={entity.InterviewId}");
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[Interview] Failed to send candidate email: {ex}");
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Interview] Failed to send candidate email: {ex}");
            }

            AppLogger.Info($"[Service] Interview created successfully. InterviewId={entity.InterviewId}. Email notifications processed (template-only).");
            return true;
        }

        public async Task<bool> UpdateInterviewAsync(
     InterviewUpdateDto dto,
     int loggedInUserId,
     CancellationToken ct = default)
        {
           
            var entity = await _repo.GetByIdAsync(dto.InterviewId, ct);
            if (entity == null) return false;

            var oldPrimaryId = entity.PrimaryInterviewer;
            var oldSecondaryId = entity.SecondaryInterviewer;
            var statusId = await _repo.GetCandidateStatusIdAsync(dto.CandidateScreeningId, ct);
            if (statusId == null)
                throw new InvalidOperationException("Candidate not found or inactive.");
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Approved, ct);
            int approvedStatusId = status?.StatusId ?? throw new Exception("Approved status not found in the system.");
            if (statusId != approvedStatusId)
                throw new InvalidOperationException("Interview can only be scheduled for Approved candidates.");

            var hasRejectedInterview = await _repo.HasRejectedInterviewAsync(dto.CandidateScreeningId, ct);
            if (hasRejectedInterview)
                throw new InvalidOperationException("Cannot schedule an interview for a candidate with a previously rejected interview.");

            var isPrimaryBusy = await _repo.IsInterviewerBusyAsync(
                dto.PrimaryInterviewer,
                dto.ScheduledDate,
                dto.FromTime,
                dto.ToTime,
                dto.InterviewId,
                ct);

            if (isPrimaryBusy)
                throw new InvalidOperationException("Primary interviewer is already assigned to another interview at this time.");

            if (dto.SecondaryInterviewer.HasValue)
            {
                var isSecondaryBusy = await _repo.IsInterviewerBusyAsync(
                    dto.SecondaryInterviewer.Value,
                    dto.ScheduledDate,
                    dto.FromTime,
                    dto.ToTime,
                    dto.InterviewId,
                    ct);

                if (isSecondaryBusy)
                    throw new InvalidOperationException("Secondary interviewer is already assigned to another interview at this time.");
            }
            if (dto.SecondaryInterviewer == 0)
                dto.SecondaryInterviewer = null;
            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.InterviewId,
                entity.CandidateScreeningId,
                entity.InterviewModeId,
                entity.ScheduledDate,
                entity.InterviewRound,
                entity.PrimaryInterviewer,
                entity.SecondaryInterviewer,
                entity.FromTime,
                entity.ToTime,
                entity.MeetingLink,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.EditedBy,
                entity.UpdatedAt
            });

            entity.CandidateScreeningId = dto.CandidateScreeningId;
            entity.InterviewModeId = dto.InterviewModeId;
            entity.ScheduledDate = dto.ScheduledDate;
            entity.InterviewRound = dto.InterviewRound;
            entity.PrimaryInterviewer = dto.PrimaryInterviewer;
            entity.SecondaryInterviewer = dto.SecondaryInterviewer;
            entity.FromTime = dto.FromTime;
            entity.ToTime = dto.ToTime;
            entity.MeetingLink = dto.MeetingLink;
            entity.EditedBy = loggedInUserId;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.IsActive = true;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.InterviewId,
                entity.CandidateScreeningId,
                entity.InterviewModeId,
                entity.ScheduledDate,
                entity.InterviewRound,
                entity.PrimaryInterviewer,
                entity.SecondaryInterviewer,
                entity.MeetingLink,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.EditedBy,
                entity.UpdatedAt
            });

            var auditId = await _auditRepo.AddAsync(
                nameof(Interview),
                entity.InterviewId.ToString(),
                oldSnapshot,
                newSnapshot,
                dto.ReasonToEdit ?? "Updated interview details",
                loggedInUserId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);
            var newPrimaryUser = await _userRepo.GetUserByIdAsync(dto.PrimaryInterviewer, ct);
            var newSecondaryUser = dto.SecondaryInterviewer.HasValue
                ? await _userRepo.GetUserByIdAsync(dto.SecondaryInterviewer.Value, ct)
                : null;

            var oldPrimaryUser = (oldPrimaryId != dto.PrimaryInterviewer && oldPrimaryId > 0)
                ? await _userRepo.GetUserByIdAsync(oldPrimaryId, ct)
                : null;

            var oldSecondaryUser = (oldSecondaryId.HasValue && oldSecondaryId != dto.SecondaryInterviewer && oldSecondaryId.Value > 0)
                ? await _userRepo.GetUserByIdAsync(oldSecondaryId.Value, ct)
                : null;

            var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
           _currentUser.CompanyId(),
           null,
           ModuleConstants.Interview,
           ModuleConstants.InterviewSchedule,
           ct
       );
            if (configs != null)
            {
                var config = configs.FirstOrDefault();
                if (config != null)
                {
                    string notifTitle = config?.Title ?? "";
                    string notifMessage = config?.Description ?? "";
                    string notifAction = config?.Action ?? NotificationActions.VIEW_PROFILE;

                    if (dto.PrimaryInterviewer > 0)
                    {
                        await _notification.SendNotificationAsync(
                            dto.PrimaryInterviewer, notifTitle, notifMessage, notifAction, entity.InterviewId.ToString(), ct);
                    }

                    if (dto.SecondaryInterviewer.HasValue && dto.SecondaryInterviewer.Value > 0)
                    {
                        await _notification.SendNotificationAsync(
                            dto.SecondaryInterviewer.Value, notifTitle, notifMessage, notifAction, entity.InterviewId.ToString(), ct);
                    }
                }
            }

            var candidateInfo = await _repo.GetCandidateEmailAsync(entity.CandidateScreeningId, ct);
            var interviewerInfo = await _repo.GetUserEmailAsync(dto.PrimaryInterviewer, ct);
            var companyName = _currentUser.CompanyName;
            var interviewModeName = await _repo.GetInterviewModeNameAsync(entity.InterviewModeId, ct);
            if (interviewModeName == InterviewModeConstants.Telephonic || interviewModeName == InterviewModeConstants.FaceToFace)
                entity.MeetingLink = string.Empty; // Clear meeting link for non-virtual interviews
            var interviewLocation = GetInterviewLocation(interviewModeName);
            var placeholders = new Dictionary<string, string?>
            {
                ["{CandidateName}"] = candidateInfo.CandidateName.ToString() ?? string.Empty,
                ["{InterviewRound}"] = entity.InterviewRound?.ToString() ?? string.Empty,
                ["{InterviewMode}"] = interviewModeName.ToString() ?? string.Empty,
                ["{InterviewLocation}"] = interviewLocation ?? string.Empty,
                ["{Date}"] = entity.ScheduledDate.ToString("dd-MMM-yyyy"),
                ["{FromTime}"] = FormatTime(entity.FromTime.ToString())?? string.Empty,
                ["{ToTime}"] = FormatTime(entity.ToTime.ToString()) ?? string.Empty,
                ["{MeetingLink}"] = entity.MeetingLink ?? string.Empty,
                ["{CompanyName}"] = companyName ?? string.Empty,
                ["{InterviewerName}"] = interviewerInfo.UserName ?? string.Empty,
                ["{ReasonToEdit}"] = dto.ReasonToEdit ?? string.Empty
            };

            static string ApplyPlaceholders(string template, Dictionary<string, string?> map)
            {
                foreach (var kvp in map)
                    template = template.Replace(kvp.Key, kvp.Value ?? string.Empty);
                return template;
            }

            EmailConfiguration? assignTemplate = await _currentUser.GetEmailConfigurationAsync(
                (Guid)entity.CompanyId,
                null,
                ModuleConstants.Interview,
                ModuleConstants.InterviewReschedule,
                ct);

            EmailConfiguration? replacedTemplate = await _currentUser.GetEmailConfigurationAsync(
                (Guid)entity.CompanyId,
                null,
                ModuleConstants.Interview,
                ModuleConstants.InterviewScheduleReplaced,
                ct);

            EmailConfiguration? candidateRescheduleTemplate = await _currentUser.GetEmailConfigurationAsync(
                (Guid)entity.CompanyId,
                null,
                ModuleConstants.Interview,
                ModuleConstants.CandidateInterviewRescheduled,
                ct);

            // Helper for sending template emails
            async Task SendTemplateIfExistsAsync(EmailConfiguration? template, HRMS_Domain.Models.Entity.User? recipient)
            {
                if (template == null) return;
                if (recipient == null || string.IsNullOrWhiteSpace(recipient.Email)) return;

                var subject = ApplyPlaceholders(template.Subject ?? string.Empty, placeholders);
                var body = ApplyPlaceholders(template.Body ?? string.Empty, placeholders);

               

                await _emailSender.SendEmailAsync(recipient.Email, subject, body, ct);
            }
            await SendTemplateIfExistsAsync(assignTemplate, newPrimaryUser);
            await SendTemplateIfExistsAsync(assignTemplate, newSecondaryUser);
            if (oldPrimaryUser != null)
                await SendTemplateIfExistsAsync(replacedTemplate, oldPrimaryUser);

            if (oldSecondaryUser != null)
                await SendTemplateIfExistsAsync(replacedTemplate, oldSecondaryUser);

            if (candidateRescheduleTemplate != null && !string.IsNullOrWhiteSpace(candidateInfo.Email))
            {
                var subject = ApplyPlaceholders(candidateRescheduleTemplate.Subject ?? string.Empty, placeholders);
                var body = ApplyPlaceholders(candidateRescheduleTemplate.Body ?? string.Empty, placeholders);
                await _emailSender.SendEmailAsync(candidateInfo.Email, subject, body, ct);
            }
            return true;
        }

        public async Task<bool> DeleteInterviewAsync(
        int interviewId,
        int loggedInUserId,
        string? reasonToDelete,
        CancellationToken ct = default)
        {
           
            var entity = await _repo.GetByIdAsync(interviewId, ct);
            if (entity == null) return false;

           
            var jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };

            
            var oldSnapshot = JsonSerializer.Serialize(entity, jsonOptions);   
            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(entity, ct);    
            var newSnapshot = JsonSerializer.Serialize(entity, jsonOptions);         
            var auditId = await _auditRepo.AddAsync(
                nameof(Interview),
                entity.InterviewId.ToString(),
                oldSnapshot,
                newSnapshot,
                reasonToDelete ?? "Interview soft deleted",
                loggedInUserId,
                ct);
            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] Interview soft deleted successfully. InterviewId={entity.InterviewId}");
            return true;
        }


        public async Task<PagedResult<CandidateWithInterviewsDto>> GetCandidateInterviewsWithFeedbackAsync(
     int loggedInUserId,
     int? candidateId = null,
     int? interviewId = null,
     bool? isActive = true,
     int? statusId = null,
     bool? isInterviewComplete = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            var interviews = await _repo.GetInterviewsByInterviewerAsync(
         loggedInUserId,
         candidateId,
         interviewId,
         isActive,
         statusId,
         isInterviewComplete,
         searchText,
         ct);

            var grouped = interviews
                .GroupBy(i => i.CandidateScreeningId)
                .Select(g =>
                {
                    var candidate = g.First().CandidateScreening;
                    return new CandidateWithInterviewsDto
                    {
                        CandidateId = candidate.CandidateId,
                        CandidateName = candidate.CandidateName,
                        MrfId = candidate.Mrfid,
                        Gender = candidate.Gender,
                        //Dob = candidate.Dob,
                        EmailId = candidate.EmailId,
                        ContactNumber = candidate.ContactNumber,
                        Institution = candidate.Institution,
                        CurrentCtc = candidate.CurrentCtc,
                        ExpectedCtc = candidate.CurrentCtc,
                        NoticePeriod = candidate.NoticePeriod,
                        Percentage = candidate.Percentage,
                        //EducationStartDate = candidate.EducationStartDate,
                        //EducationEndDate = candidate.EducationEndDate,
                        ResumeName = candidate.ResumeName,
                        ResumeUrl = candidate.ResumeUrl,
                        HighestQualification = candidate.HighestQualification,
                        Specialization = candidate.Specialization,
                        Location = candidate.Location,
                        HrRemark = candidate.Hrremark,
                        EmployeeSource = candidate.EmployeeSource,
                        ReferralEmployeeId = candidate.ReferralEmployeeId,
                        StatusId = candidate.StatusId,
                        Status = candidate.Status?.StatusAction ?? "",
                        CreatedAt = candidate.CreatedAt,
                        CreatedBy = candidate.CreatedBy,
                        CreatedByName = candidate.CreatedByNavigation?.UserName ?? "",
                        EditedAt = candidate.EditedAt,
                        EditedBy = candidate.EditedBy,
                        EditedByName = candidate.EditedByNavigation?.UserName ?? "",
                        IsActive = candidate.IsActive,
                        AddressLine1 = candidate.AddressLine1 ?? "",
                        AddressLine2 = candidate.AddressLine2 ?? "",
                        AddressLine3 = candidate.AddressLine3 ?? "",
                        CityId = (short)candidate.CityId,
                        StateId = (short)candidate.StateId,
                        CountryId = (short)candidate.CountryId,
                        City = candidate.City?.CityName ?? "",
                        State = candidate.State?.StateName ?? "",
                        Country = candidate.Country?.CountryName ?? "",
                        AlternateContactNumber = candidate.AlternateContactNumber ?? "",
                        EmergencyContactPersonName = candidate.EmergencyContactPersonName ?? "",
                        EmergencyContactNumber = candidate.EmergencyContactNumber ?? "",
                        Domicile = candidate.Domicile ?? "",
                        PlaceOfBirth = candidate.PlaceOfBirth ?? "",
                        Religion = candidate.Religion ?? "",
                        Nationality = candidate.Nationality ?? "",
                        IsOfferReleased = candidate.IsOfferReleased,
                        Experiences = candidate.CandidateExperiences?
        .Where(e => e.IsActive)                    
        .OrderByDescending(e => e.StartDate)       
        .Select(e => new CandidateExperienceDto
        {
            ExperienceId = e.ExperienceId,
            Experience = e.Experience,
            JobTitle = e.JobTitle,
            CompanyName = e.CompanyName,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            Address = e.Address,
            ContactInfo = e.ContactInfo,
            CandidateId = e.CandidateId,
            CreatedBy = e.CreatedBy,
            EditedBy = e.EditedBy,
            CreatedAt = e.CreatedAt,
            EditedAt = e.EditedAt,
            IsActive = e.IsActive
        }).ToList() ?? new List<CandidateExperienceDto>(),
                        Interviews = g.Select(i => new InterviewDto
                        {
                            InterviewId = i.InterviewId,
                            CandidateScreeningId = i.CandidateScreeningId,
                            InterviewModeId = i.InterviewModeId,
                            InterviewModeName = i.InterviewMode?.InterviewModeName?? "",
                            ScheduledDate = i.ScheduledDate,
                            InterviewRound = i.InterviewRound,
                            FromTime = i.FromTime ?? "",
                            ToTime = i.ToTime ?? "",
                            Feedback = i.Feedback ?? "",
                            StatusId = i.StatusId,
                            Status = i.Status?.StatusAction ?? "",
                            PrimaryInterviewerId = i.PrimaryInterviewer,
                            PrimaryInterviewerName = i.PrimaryInterviewerNavigation.UserName,
                            SecondaryInterviewerId = i.SecondaryInterviewer,
                            SecondaryIterviewerName = i.SecondaryInterviewerNavigation?.UserName??"",
                            MeetingLink = i.MeetingLink,
                            IsInterviewComplete = i.IsInterviewComplete,
                            IsActive = i.IsActive,
                            CreatedAt = i.CreatedAt,
                            UpdatedAt = i.UpdatedAt
                        }).ToList()
                    };
                });

            var totalCount = grouped.Count();
            var items = grouped
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<CandidateWithInterviewsDto>
            {
                Items = items,
                TotalCount = totalCount
            };
        }

        public async Task<bool> UpdateInterviewFeedbackAsync(
     UpdateInterviewFeedbackDto dto,
     int loggedInUserId,
     CancellationToken ct = default)
        {
            var success = await _repo.UpdateFeedbackAndStatusAsync(
                dto.InterviewId, dto.Feedback, dto.StatusId, loggedInUserId, ct);

            if(loggedInUserId>0 && dto.InterviewId > 0)
            {
                var interview = await _repo.GetByIdAsync(dto.InterviewId, ct);
                if (interview != null)
                {

                    var interviewFeedbackTemplate = await _currentUser.GetEmailConfigurationAsync(
                   (Guid)interview.CompanyId,
                   null,
                   ModuleConstants.Interview,
                   ModuleConstants.InterviewFeedback,
                   ct);
                    if (interviewFeedbackTemplate != null)
                    {
                        var candidateInfo = await _repo.GetCandidateEmailAsync(interview.CandidateScreeningId, ct);
                        var hrInfo = await _userRepo.GetUserByIdAsync(interview.CreatedBy, ct);
                        var interviewerInfo = await _userRepo.GetUserByIdAsync(loggedInUserId, ct);
                        var interviewFeedbackBy = await _repo.GetUserEmailAsync(loggedInUserId, ct);
                        var interviewCreatedBy = await _repo.GetUserEmailAsync(interview.CreatedBy, ct);
                        var status = await _statusRepository.GetStatusById(dto.StatusId, ct);
                        var companyName = _currentUser.CompanyName;
                        var placeholders = new Dictionary<string, string?>
                        {
                            ["{CandidateName}"] = candidateInfo.CandidateName.ToString() ?? string.Empty,
                            ["{InterviewRound}"] = interview.InterviewRound?.ToString() ?? string.Empty,
                            ["{HRName}"] = hrInfo.UserName ?? string.Empty,
                            ["{FeedbackDateTime}"] = DateTime.UtcNow.ToString("dd-MMM-yyyy HH:mm"),
                            ["{Status}"] = status?.StatusAction ?? string.Empty,
                            ["{Feedback}"] = dto.Feedback ?? string.Empty,
                            ["{InterviewerName}"] = interviewerInfo.UserName ?? string.Empty,
                            ["{CompanyName}"] = companyName ?? string.Empty,
                            ["{ManagerName}"] = interviewFeedbackBy.UserName ?? string.Empty
                        };

                        static string ApplyPlaceholders(string template, Dictionary<string, string?> map)
                        {
                            if (string.IsNullOrEmpty(template)) return string.Empty;
                            foreach (var kvp in map)
                                template = template.Replace(kvp.Key, kvp.Value ?? string.Empty);
                            return template;
                        }

                        var subject = ApplyPlaceholders(interviewFeedbackTemplate.Subject ?? string.Empty, placeholders);
                        var body = ApplyPlaceholders(interviewFeedbackTemplate.Body ?? string.Empty, placeholders);

                        var toAddr = string.IsNullOrWhiteSpace(interviewFeedbackTemplate.ToAddress) ? interviewCreatedBy.Email : interviewFeedbackTemplate.ToAddress;
                        var cc = interviewFeedbackTemplate.CcAddress;
                        var bcc = interviewFeedbackTemplate.BccAddress;
                        var from = interviewFeedbackTemplate.FromAddress;
                        var fromName = interviewFeedbackTemplate.FromName;
                        try
                        {
                            await _emailSender.SendEmail(
                              toAddr,
                              subject,
                              body,
                              toAddr,
                              cc,
                              bcc,
                              from,
                              fromName,
                              ct);
                            AppLogger.Info($"[Interview] Interview feedback email sent successfully to {toAddr} for InterviewId={interview.InterviewId}");
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[Interview] Failed to send interview feedback email: {ex}");
                        }

                    }
                }
            }

            if (success)
                AppLogger.Info($"[Service] Interview feedback updated. InterviewId={dto.InterviewId}, StatusId={dto.StatusId}");

            return success;
        }

    }
}
