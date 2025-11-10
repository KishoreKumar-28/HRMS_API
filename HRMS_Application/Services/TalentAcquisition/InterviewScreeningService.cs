using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class InterviewService : IInterviewService
    {
        private readonly IInterviewRepository _repo;
        private readonly IAuditRepository _auditRepo;
        private readonly IEmailSender _emailSender;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserManagementService _userRepo;
        public InterviewService(IInterviewRepository repo, IAuditRepository auditRepo, IEmailSender emailSender, CurrentUserAccessor currentUser, IUserManagementService user)
        {
            _repo = repo;
            _auditRepo = auditRepo;
            _emailSender = emailSender;
            _currentUser = currentUser;
            _userRepo = user;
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
                JobTitle = c.JobTitle,
                CandidateName = c.CandidateName,
                Gender = c.Gender,
                ResumeName = c.ResumeName,
                ResumeUrl = c.ResumeUrl,
                Dob = c.Dob,
                EmailId = c.EmailId,
                ContactNumber = c.ContactNumber,
                HighestQualification = c.HighestQualification,
                Specialization = c.Specialization,
                Institution = c.Institution,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                EducationStartDate = c.EducationStartDate,
                EducationEndDate = c.EducationEndDate,
                Percentage = c.Percentage,
                CurrentCtc = c.CurrentCtc,
                ExpectedCtc = c.ExpectedCtc,
                CompanyName = c.CompanyName,
                NoticePeriod = c.NoticePeriod,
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

                // Map Interviews
                Interviews = c.Interviews
                    .Where(i => i.IsActive && (!interviewStatusId.HasValue || i.StatusId == interviewStatusId.Value))
                    .Select(i => new InterviewDto
                    {
                        InterviewId = i.InterviewId,
                        CandidateScreeningId = i.CandidateScreeningId,
                        InterviewModeId = i.InterviewModeId,
                        InterviewModeName = i.InterviewMode?.InterviewModeName,
                        ScheduledDate = i.ScheduledDate,
                        InterviewRound = i.InterviewRound,
                        PrimaryInterviewer = i.PrimaryInterviewer,
                        SecondaryInterviewer = i.SecondaryInterviewer,
                        FromTime = i.FromTime,
                        ToTime=i.ToTime,
                        MeetingLink = i.MeetingLink,
                        IsActive = i.IsActive,
                        StatusId = i.StatusId,
                        Status = i.Status?.StatusAction,
                        CreatedAt = i.CreatedAt,
                        UpdatedAt = i.UpdatedAt
                    })
                    .ToList()
            });

            return new PagedResult<CandidateScreeningDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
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

            if (statusId != 4)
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

            // ✅ Step 5: Audit log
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

            // ✅ Step 6: Send email notifications
            var candidateInfo = await _repo.GetCandidateEmailAsync(dto.CandidateScreeningId, ct);
            var interviewerInfo = await _repo.GetUserEmailAsync(dto.PrimaryInterviewer, ct);
            var interviewMode = await _repo.GetInterviewModeNameAsync(dto.InterviewModeId, ct);

            string meetingMessage = !string.IsNullOrEmpty(dto.MeetingLink)
                ? $"<p><b>Meeting Link:</b> {dto.MeetingLink}</p>"
                : "<p>Looking forward to meeting you in person at our office.</p>";

            // Send email to interviewer
            if (!string.IsNullOrEmpty(interviewerInfo.Email))
            {
                string subject = $"New Interview Scheduled - Candidate {candidateInfo.CandidateName}";
                string body = $@"
        <p>Hello {interviewerInfo.UserName},</p>
        <p>An interview has been scheduled for candidate <b>{candidateInfo.CandidateName}</b>.</p>
        <p><b>Round:</b> {dto.InterviewRound}</p>
        <p><b>Type:</b> {interviewMode}</p>
        <p><b>Date:</b> {dto.ScheduledDate:dd-MMM-yyyy}</p>
        {meetingMessage}
        <p>Regards,<br/>HRMS System</p>";

                await _emailSender.SendEmailAsync(interviewerInfo.Email, subject, body, ct);
            }

            // Send email to candidate
            if (!string.IsNullOrEmpty(candidateInfo.Email))
            {
                string subject = $"Interview Round {dto.InterviewRound} Scheduled - {candidateInfo.CandidateName}";
                string body = $@"
        <!DOCTYPE html>
        <html lang='en'>
        <head>
        <meta charset='UTF-8'>
        <style>
            body {{ font-family: 'Segoe UI', Arial, sans-serif; background-color: #f8f9fa; margin: 0; padding: 0; color: #333; }}
            .email-container {{ max-width: 600px; background-color: #ffffff; margin: 30px auto; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.1); overflow: hidden; }}
            .header {{ background-color: #0052cc; color: #fff; text-align: center; padding: 20px 10px; }}
            .header h2 {{ margin: 0; font-size: 22px; font-weight: 600; }}
            .content {{ padding: 25px 30px; line-height: 1.6; }}
            .content p {{ font-size: 15px; margin-bottom: 15px; }}
            .details {{ background-color: #f1f4f8; padding: 15px; border-radius: 8px; margin-top: 10px; }}
            .footer {{ background-color: #f8f9fa; text-align: center; font-size: 13px; color: #666; padding: 15px 10px; border-top: 1px solid #eee; }}
        </style>
        </head>
        <body>
            <div class='email-container'>
                <div class='header'><h2>Interview Invitation</h2></div>
                <div class='content'>
                    <p>Dear <b>{candidateInfo.CandidateName}</b>,</p>
                    <p>Congratulations! You have been shortlisted for the next round of interviews at <b>HRMS</b>.</p>
                    <div class='details'>
                        <p><b>Round:</b> {dto.InterviewRound}</p>
                        <p><b>Mode:</b> {interviewMode}</p>
                        <p><b>Date:</b> {dto.ScheduledDate:dd-MMM-yyyy}</p>
                        {meetingMessage}
                    </div>
                    <p>We’re excited to meet you and learn more about your background and experience.</p>
                    <p>Wishing you the very best of luck!</p>
                </div>
                <div class='footer'>
                    <p>Warm regards,<br/><b>HRMS Recruitment Team</b></p>
                    <p style='font-size:12px;'>This is an automated email. Please do not reply.</p>
                </div>
            </div>
        </body>
        </html>";

                await _emailSender.SendEmailAsync(candidateInfo.Email, subject, body, ct);
            }

            AppLogger.Info($"[Service] Interview created successfully. InterviewId={entity.InterviewId}, Email notifications sent.");
            return true;
        }

        public async Task<bool> UpdateInterviewAsync(
             InterviewUpdateDto dto,
             int loggedInUserId,
             CancellationToken ct = default)
                {
            // Fetch existing interview
            var entity = await _repo.GetByIdAsync(dto.InterviewId, ct);
            if (entity == null) return false;

            // Store old interviewer IDs before modification
            var oldPrimaryId = entity.PrimaryInterviewer;
            var oldSecondaryId = entity.SecondaryInterviewer;
            var statusId = await _repo.GetCandidateStatusIdAsync(dto.CandidateScreeningId, ct);
            if (statusId == null)
                throw new InvalidOperationException("Candidate not found or inactive.");

            if (statusId != 4)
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

            // Capture old snapshot for audit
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

            // Update details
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

            // Capture new snapshot for audit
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

            // --- EMAIL LOGIC BELOW ---

            // Fetch new and old users
            var newPrimaryUser = await _userRepo.GetUserByIdAsync(dto.PrimaryInterviewer, ct);
            var newSecondaryUser = dto.SecondaryInterviewer.HasValue
                ? await _userRepo.GetUserByIdAsync(dto.SecondaryInterviewer.Value, ct)
                : null;

            var oldPrimaryUser = oldPrimaryId != dto.PrimaryInterviewer
                ? await _userRepo.GetUserByIdAsync(oldPrimaryId, ct)
                : null;

            var oldSecondaryUser = (oldSecondaryId.HasValue && oldSecondaryId != dto.SecondaryInterviewer)
                ? await _userRepo.GetUserByIdAsync(oldSecondaryId.Value, ct)
                : null;

            string subject = $"Interview Update - {entity.InterviewRound} Round ({entity.ScheduledDate:dd MMM yyyy})";

            string interviewDetails = $@"
            <p><strong>Interview Round:</strong> {entity.InterviewRound}</p>
            <p><strong>Scheduled Date:</strong> {entity.ScheduledDate:dddd, dd MMM yyyy}</p>
            <p><strong>Time:</strong> {entity.FromTime} - {entity.ToTime}</p>
            <p><strong>Meeting Link:</strong> <a href='{entity.MeetingLink}'>{entity.MeetingLink}</a></p>
    ";

            try
            {
                // --- New Primary ---
                if (newPrimaryUser?.Email is not null)
                {
                    string body = $@"
                <p>Dear {newPrimaryUser.UserName},</p>
                <p>You have been assigned as the <strong>Primary Interviewer</strong> for the following interview:</p>
                {interviewDetails}
                <p>Please ensure your availability.</p>
                <p>Regards,<br/>HR Team</p>";

                    await _emailSender.SendEmailAsync(newPrimaryUser.Email, subject, body, ct);
                }

                // --- Old Primary (replaced) ---
                if (oldPrimaryUser?.Email is not null)
                {
                    string body = $@"
                <p>Dear {oldPrimaryUser.UserName},</p>
                <p>This is to inform you that you have been replaced as the <strong>Primary Interviewer</strong> for the following interview:</p>
                {interviewDetails}
                <p>Thank you for your cooperation.</p>
                <p>Regards,<br/>HR Team</p>";

                    await _emailSender.SendEmailAsync(oldPrimaryUser.Email, subject, body, ct);
                }

                // --- New Secondary ---
                if (newSecondaryUser?.Email is not null)
                {
                    string body = $@"
                <p>Dear {newSecondaryUser.UserName},</p>
                <p>You have been assigned as the <strong>Secondary Interviewer</strong> for the following interview:</p>
                {interviewDetails}
                <p>Please ensure your availability.</p>
                <p>Regards,<br/>HR Team</p>";

                    await _emailSender.SendEmailAsync(newSecondaryUser.Email, subject, body, ct);
                }

                // --- Old Secondary (replaced) ---
                if (oldSecondaryUser?.Email is not null)
                {
                    string body = $@"
                <p>Dear {oldSecondaryUser.UserName},</p>
                <p>This is to inform you that you have been replaced as the <strong>Secondary Interviewer</strong> for the following interview:</p>
                {interviewDetails}
                <p>Thank you for your cooperation.</p>
                <p>Regards,<br/>HR Team</p>";

                    await _emailSender.SendEmailAsync(oldSecondaryUser.Email, subject, body, ct);
                }

                AppLogger.Info($"[Interview] Emails sent successfully for InterviewId={entity.InterviewId}.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Interview] Failed to send interview update emails: {ex}");
            }

            AppLogger.Info($"[Service] Interview updated successfully. InterviewId={entity.InterviewId}");
            return true;
        }


        public async Task<bool> DeleteInterviewAsync(
        int interviewId,
        int loggedInUserId,
        string? reasonToDelete,
        CancellationToken ct = default)
        {
            // Fetch the entity
            var entity = await _repo.GetByIdAsync(interviewId, ct);
            if (entity == null) return false;

            // Setup JsonSerializer options to ignore circular references
            var jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };

            // Create old snapshot for audit
            var oldSnapshot = JsonSerializer.Serialize(entity, jsonOptions);

            // Soft delete
            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            // Create new snapshot for audit
            var newSnapshot = JsonSerializer.Serialize(entity, jsonOptions);

            // Add audit log
            var auditId = await _auditRepo.AddAsync(
                nameof(Interview),
                entity.InterviewId.ToString(),
                oldSnapshot,
                newSnapshot,
                reasonToDelete ?? "Interview soft deleted",
                loggedInUserId,
                ct);

            // Save the audit reference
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
                        Dob = candidate.Dob,
                        EmailId = candidate.EmailId,
                        ContactNumber = candidate.ContactNumber,
                        Institution=candidate.Institution,
                        StartDate=candidate.StartDate,
                        EndDate=candidate.EndDate,
                        CurrentCtc=candidate.CurrentCtc,
                        ExpectedCtc=candidate.CurrentCtc,
                        NoticePeriod=candidate.NoticePeriod,
                        JobTitle=candidate.JobTitle,
                        Percentage=candidate.Percentage,
                        EducationStartDate=candidate.EducationStartDate,
                        EducationEndDate=candidate.EducationEndDate,
                        ResumeName=candidate.ResumeName,
                        ResumeUrl=candidate.ResumeUrl,
                        HighestQualification = candidate.HighestQualification,
                        Specialization = candidate.Specialization,
                        Location = candidate.Location,
                        HrRemark = candidate.Hrremark,
                        EmployeeSource = candidate.EmployeeSource,
                        ReferralEmployeeId = candidate.ReferralEmployeeId,
                        StatusId = candidate.StatusId,
                        Status = candidate.Status?.StatusAction,
                        CreatedAt = candidate.CreatedAt,
                        CreatedBy = candidate.CreatedBy,
                        CreatedByName = candidate.CreatedByNavigation?.UserName,
                        EditedAt = candidate.EditedAt,
                        EditedBy = candidate.EditedBy,
                        EditedByName = candidate.EditedByNavigation?.UserName,
                        IsActive = candidate.IsActive,
                        Interviews = g.Select(i => new InterviewDto
                        {
                            InterviewId = i.InterviewId,
                            CandidateScreeningId = i.CandidateScreeningId,
                            InterviewModeId = i.InterviewModeId,
                            InterviewModeName = i.InterviewMode?.InterviewModeName,
                            ScheduledDate = i.ScheduledDate,
                            InterviewRound = i.InterviewRound,
                            FromTime = i.FromTime,
                            ToTime = i.ToTime,
                            Feedback = i.Feedback,
                            StatusId = i.StatusId,
                            Status = i.Status?.StatusAction,
                            PrimaryInterviewer = i.PrimaryInterviewer,
                            SecondaryInterviewer = i.SecondaryInterviewer,
                            MeetingLink = i.MeetingLink,
                            IsInterviewComplete=i.IsInterviewComplete,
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

            if (success)
                AppLogger.Info($"[Service] Interview feedback updated. InterviewId={dto.InterviewId}, StatusId={dto.StatusId}");

            return success;
        }

    }
}
