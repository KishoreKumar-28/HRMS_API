using HRMS_Application.Interfaces.TalentAcquisition;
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
        public InterviewService(IInterviewRepository repo, IAuditRepository auditRepo, IEmailSender emailSender, CurrentUserAccessor currentUser)
        {
            _repo = repo;
            _auditRepo = auditRepo;
            _emailSender = emailSender;
            _currentUser = currentUser;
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
                CompanyId=_currentUser.CompanyId(),
                BranchId = (short?)_currentUser.BranchId(),
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.SaveAsync(entity, ct);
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
            var candidateInfo = await _repo.GetCandidateEmailAsync(dto.CandidateScreeningId, ct);
            var interviewerInfo = await _repo.GetUserEmailAsync(dto.PrimaryInterviewer, ct);
            if (!string.IsNullOrEmpty(interviewerInfo.Email))
            {
                string subject = $"New Interview Scheduled - Candidate {candidateInfo.CandidateName}";
                string body = $@"
            <p>Hello {interviewerInfo.UserName},</p>
            <p>An interview has been scheduled for candidate <b>{candidateInfo.CandidateName}</b>.</p>
            <p><b>Round:</b> {dto.InterviewRound}</p>
            <p><b>Type:</b> {dto.InterviewModeId}</p>
            <p><b>Date:</b> {dto.ScheduledDate:dd-MMM-yyyy}</p>
            <p><b>Meeting Link:</b> {dto.MeetingLink}</p>
            <p>Regards,<br/>HRMS System</p>";

                await _emailSender.SendEmailAsync(interviewerInfo.Email, subject, body, ct);
            }
            if (!string.IsNullOrEmpty(candidateInfo.Email))
            {
                string subject = $"Congratulations! Your Interview Round {dto.InterviewRound} is Scheduled";
                string body = $@"
            <p>Hello {candidateInfo.CandidateName},</p>
            <p>Congratulations! You have been shortlisted for the next interview round.</p>
            <p><b>Round:</b> {dto.InterviewRound}</p>
            <p><b>Type:</b> {dto.InterviewModeId}</p>
            <p><b>Date:</b> {dto.ScheduledDate:dd-MMM-yyyy}</p>
            <p><b>Meeting Link:</b> {dto.MeetingLink}</p>
            <p>Best of luck!<br/>HRMS Recruitment Team</p>";

                await _emailSender.SendEmailAsync(candidateInfo.Email, subject, body, ct);
            }

            AppLogger.Info($"[Service] Interview created successfully. InterviewId={entity.InterviewId}, Email notifications sent.");
            return true;
        }


        public async Task<bool> UpdateInterviewAsync(InterviewUpdateDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(dto.InterviewId, ct);
            if (entity == null) return false;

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
            entity.UpdatedAt = DateTime.UtcNow.ToUniversalTime();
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
              dto.ReasonToEdit ?? "Updated the candidate details",
                loggedInUserId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] Interview updated successfully. InterviewId={entity.InterviewId}");
            return true;
        }
        public async Task<bool> DeleteInterviewAsync(
        int interviewId,
        int loggedInUserId,
        string? reasonToDelete, // pass reason from header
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
    string? searchText = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken ct = default)
        {
            var interviews = await _repo.GetInterviewsByInterviewerAsync(
                loggedInUserId, candidateId, interviewId, isActive, statusId, searchText, ct); 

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
