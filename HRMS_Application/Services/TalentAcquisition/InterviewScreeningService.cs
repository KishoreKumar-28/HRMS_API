using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using System.Text.Json;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class InterviewService : IInterviewService
    {
        private readonly IInterviewRepository _repo;
        private readonly IAuditRepository _auditRepo;

        public InterviewService(IInterviewRepository repo, IAuditRepository auditRepo)
        {
            _repo = repo;
            _auditRepo = auditRepo;
        }

        public async Task<PagedResult<InterviewDto>> GetInterviewListAsync(
             int? interviewId, int? candidateScreeningId, bool? isActive,
             int pageNo, int pageSize, CancellationToken ct = default)
        {
            var (items, totalCount) = await _repo.GetInterviewListAsync(interviewId, candidateScreeningId, isActive, pageNo, pageSize, ct);

            var result = items.Select(i => new InterviewDto
            {
                InterviewId = i.InterviewId,
                CandidateScreeningId = i.CandidateScreeningId,
                InterviewType = i.InterviewType,
                ScheduledDate = i.ScheduledDate,
                InterviewRound = i.InterviewRound,
                PrimaryInterviewer = i.PrimaryInterviewer,
                SecondaryInterviewer = i.SecondaryInterviewer,
                IsMailToCandidate = i.IsMailToCandidate,
                MeetingLink = i.MeetingLink,
                IsActive = i.IsActive,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            });

            return new PagedResult<InterviewDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> CreateInterviewAsync(InterviewCreateDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            var entity = new Interview
            {
                CandidateScreeningId = dto.CandidateScreeningId,
                InterviewType = dto.InterviewType,
                ScheduledDate = dto.ScheduledDate,
                InterviewRound = dto.InterviewRound,
                PrimaryInterviewer = dto.PrimaryInterviewer,
                SecondaryInterviewer = dto.SecondaryInterviewer,
                IsMailToCandidate = dto.IsMailToCandidate,
                MeetingLink = dto.MeetingLink,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.SaveAsync(entity, ct);
            var auditData = new
            {
                entity.InterviewId,
                entity.CandidateScreeningId,
                entity.InterviewType,
                entity.ScheduledDate,
                entity.InterviewRound,
                entity.PrimaryInterviewer,
                entity.SecondaryInterviewer,
                entity.IsMailToCandidate,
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

            AppLogger.Info($"[Service] Interview created successfully. InterviewId={entity.InterviewId}");
            return true;
        }

        public async Task<bool> UpdateInterviewAsync(InterviewUpdateDto dto, int interviewId, int loggedInUserId, CancellationToken ct = default)
        {
           
            var entity = await _repo.GetByIdAsync(interviewId, ct);
            if (entity == null) return false;

            // Create a snapshot of the old state for audit
            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.InterviewId,
                entity.CandidateScreeningId,
                entity.InterviewType,
                entity.ScheduledDate,
                entity.InterviewRound,
                entity.PrimaryInterviewer,
                entity.SecondaryInterviewer,
                entity.IsMailToCandidate,
                entity.MeetingLink,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.EditedBy,
                entity.UpdatedAt
            });

            // Update the entity with new values
            entity.CandidateScreeningId = dto.CandidateScreeningId;
            entity.InterviewType = dto.InterviewType;
            entity.ScheduledDate = dto.ScheduledDate;
            entity.InterviewRound = dto.InterviewRound;
            entity.PrimaryInterviewer = dto.PrimaryInterviewer;
            entity.SecondaryInterviewer = dto.SecondaryInterviewer;
            entity.IsMailToCandidate = dto.IsMailToCandidate;
            entity.MeetingLink = dto.MeetingLink;
            entity.EditedBy = loggedInUserId;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.IsActive =true;

            // Save updated entity
            await _repo.UpdateAsync(entity, ct);

            // Create a snapshot of the new state for audit
            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.InterviewId,
                entity.CandidateScreeningId,
                entity.InterviewType,
                entity.ScheduledDate,
                entity.InterviewRound,
                entity.PrimaryInterviewer,
                entity.SecondaryInterviewer,
                entity.IsMailToCandidate,
                entity.MeetingLink,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.EditedBy,
                entity.UpdatedAt
            });

            // Add audit record
            var auditId = await _auditRepo.AddAsync(
                nameof(Interview),
                entity.InterviewId.ToString(),
                oldSnapshot,
                newSnapshot,
                "Updated interview",
                loggedInUserId,
                ct);

            // Link audit ID to the entity
            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] Interview updated successfully. InterviewId={entity.InterviewId}");
            return true;
        }


        public async Task<bool> DeleteInterviewAsync(int interviewId, int loggedInUserId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(interviewId, ct);
            if (entity == null) return false;

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            var auditId = await _auditRepo.AddAsync(
                nameof(Interview),
                entity.InterviewId.ToString(),
                oldSnapshot,
                newSnapshot,
                "Soft deleted interview",
                loggedInUserId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] Interview soft deleted successfully. InterviewId={entity.InterviewId}");
            return true;
        }
        public async Task<PagedResult<InterviewDto>> GetInterviewsForPrimaryInterviewerAsync(
      int loggedInUserId, bool? isActive, int pageNo, int pageSize, CancellationToken ct = default)
        {
            var (items, totalCount) = await _repo.GetInterviewByPrimaryInterviewerAsync(
                loggedInUserId, isActive, pageNo, pageSize, ct);

            var result = items.Select(i => new InterviewDto
            {
                InterviewId = i.InterviewId,
                CandidateScreeningId = i.CandidateScreeningId,
                InterviewType = i.InterviewType,
                ScheduledDate = i.ScheduledDate,
                InterviewRound = i.InterviewRound,
                Feedback = i.Feedback,
                StatusId = i.StatusId,
                Status = i.Status != null ? i.Status.StatusAction : null,

                PrimaryInterviewer = i.PrimaryInterviewer,
                SecondaryInterviewer = i.SecondaryInterviewer,
                IsMailToCandidate = i.IsMailToCandidate,
                MeetingLink = i.MeetingLink,
                IsActive = i.IsActive,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt,

                Candidate = i.CandidateScreening != null ? new CandidateScreeningDto
                {
                    CandidateId = i.CandidateScreening.CandidateId,
                    Mrfid = i.CandidateScreening.Mrfid,
                    Experience = i.CandidateScreening.Experience,
                    UploadResume = i.CandidateScreening.UploadResume,
                    WorkforceId = i.CandidateScreening.WorkforceId,
                    CandidateName = i.CandidateScreening.CandidateName,
                    Gender = i.CandidateScreening.Gender,
                    Dob = i.CandidateScreening.Dob,
                    EmailId = i.CandidateScreening.EmailId,
                    ContactNumber = i.CandidateScreening.ContactNumber,
                    HighestQualification = i.CandidateScreening.HighestQualification,
                    Specialization = i.CandidateScreening.Specialization,
                    Institution = i.CandidateScreening.Institution,
                    StartDate = i.CandidateScreening.StartDate,
                    EndDate = i.CandidateScreening.EndDate,
                    CurrentCtc = i.CandidateScreening.CurrentCtc,
                    ExpectedCtc = i.CandidateScreening.ExpectedCtc,
                    Location = i.CandidateScreening.Location,
                    Availability = i.CandidateScreening.Availability,
                    Hrremark = i.CandidateScreening.Hrremark,
                    EmployeeSource = i.CandidateScreening.EmployeeSource,
                    ReferralEmployeeId = i.CandidateScreening.ReferralEmployeeId,
                    StatusId = i.CandidateScreening.StatusId,
                    Status = i.CandidateScreening.Status != null ? i.CandidateScreening.Status.StatusAction : null,
                    CreatedAt = i.CandidateScreening.CreatedAt,
                    CreatedBy = i.CandidateScreening.CreatedBy,
                    CreatedByName = i.CandidateScreening.CreatedByNavigation?.UserName,
                    EditedAt = i.CandidateScreening.EditedAt,
                    EditedBy = i.CandidateScreening.EditedBy,
                    EditedByName = i.CandidateScreening.EditedByNavigation?.UserName,
                    IsActive = i.CandidateScreening.IsActive
                } : null
            });

            return new PagedResult<InterviewDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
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
