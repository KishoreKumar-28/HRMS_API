using Azure.Core;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Masters;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using System.Text.Json;
using System.Text.RegularExpressions;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class CandidateScreeningService : ICandidateScreeningService
    {
        private readonly ICandidateScreeningRepo _candidateRepo;
        private readonly IAuditRepository _auditRepo;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserManagementService _userManagementService;
        private readonly IEmailSender _emailSender;
        private readonly IEmployeePrefix _employeePrefixRepo;
        private readonly INotificationService _notificationService;

        public CandidateScreeningService(ICandidateScreeningRepo candidateRepo, IAuditRepository auditRepo, CurrentUserAccessor currentUser, IUserManagementService userManagementService, IEmailSender emailSender, IEmployeePrefix employeePrefix, INotificationService notificationService)
        {
            _candidateRepo = candidateRepo;
            _auditRepo = auditRepo;
            _currentUser = currentUser;
            _employeePrefixRepo = employeePrefix;
            _userManagementService = userManagementService;
            _emailSender = emailSender;
            _notificationService = notificationService;
        }

        public async Task<PagedResult<CandidateScreeningDto>> GetCandidateListAsync(
     int loggedInUserId,
     int? candidateId = null,
     int? mrfId = null,
     bool? isActive = true,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching candidates. User={loggedInUserId}, Candidate={candidateId}, MRF={mrfId}, Search={searchText}");

            var (data, _) = await _candidateRepo.GetCandidateListAsync(
                candidateId: candidateId,
                mrfId: mrfId,
                isActive: isActive ?? true,
                pageNo: pageNo,
                pageSize: pageSize,
                ct: ct
            );
            data = data.Where(c => c.IsActive).ToList();
            data = data.Where(c => c.CreatedBy == loggedInUserId).ToList();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                data = data.Where(c =>
                    (c.CandidateName ?? "").ToLower().Contains(lowerSearch) ||
                    (c.EmailId ?? "").ToLower().Contains(lowerSearch) ||
                    (c.ContactNumber ?? "").ToLower().Contains(lowerSearch) ||
                    (c.HighestQualification ?? "").ToLower().Contains(lowerSearch) ||
                    (c.Location ?? "").ToLower().Contains(lowerSearch) ||
                    (c.EmployeeSource ?? "").ToLower().Contains(lowerSearch)
                ).ToList();
            }


            int totalCount = data.Count();


            data = data
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = data.Select(c => new CandidateScreeningDto
            {
                CandidateId = c.CandidateId,
                Mrfid = c.Mrfid,
                CandidateName = c.CandidateName,
                Gender = c.Gender,
                EmailId = c.EmailId,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                ReferralEmployeeId = c.ReferralEmployeeId,
                ContactNumber = c.ContactNumber,
                ResumeName = c.ResumeName,
                ResumeUrl = c.ResumeUrl,
                Dob = c.Dob,
                JobTitle = c.JobTitle,
                Experience = c.Experience,
                CompanyName = c.CompanyName,
                NoticePeriod = c.NoticePeriod,
                EducationStartDate = c.EducationStartDate,
                EducationEndDate = c.EducationEndDate,
                Percentage = c.Percentage,
                HighestQualification = c.HighestQualification,
                Specialization = c.Specialization,
                Institution = c.Institution,
                CurrentCtc = c.CurrentCtc,
                ExpectedCtc = c.ExpectedCtc,
                Location = c.Location,
                Hrremark = c.Hrremark,
                DepartmentId = c.DepartmentId,
                DepartmentName = c.Department?.DepartmentName,
                StatusId = c.StatusId,
                Status = c.Status?.StatusAction ?? string.Empty,
                Reason = c.Reason,
                EmployeeSource = c.EmployeeSource,
                OverallStatusId = c.OverallStatusId,
                OverallStatusName = c.OverallStatus?.StatusAction ?? string.Empty,
                IsActive = c.IsActive,
                IsAddCandidate = c.IsAddCandidate,
                CreatedBy = c.CreatedBy,
                CreatedByName = c.CreatedByNavigation?.UserName,
                EditedAt = c.EditedAt,
                EditedBy = c.EditedBy,
                EditedByName = c.EditedByNavigation?.UserName,

                // Map Interviews
                Interviews = c.Interviews?.Select(i => new InterviewDto
                {
                    InterviewId = i.InterviewId,
                    CandidateScreeningId = i.CandidateScreeningId,
                    InterviewModeId = i.InterviewModeId,
                    InterviewModeName = i.InterviewMode?.InterviewModeName,
                    ScheduledDate = i.ScheduledDate,
                    InterviewRound = i.InterviewRound,
                    Feedback = i.Feedback ?? string.Empty,
                    Status = i.Status?.StatusAction ?? string.Empty,
                    StatusId = i.StatusId,
                    PrimaryInterviewer = i.PrimaryInterviewer,
                    SecondaryInterviewer = i.SecondaryInterviewer,
                    FromTime = i.FromTime,
                    ToTime = i.ToTime,
                    MeetingLink = i.MeetingLink,
                    IsActive = i.IsActive,
                    CreatedBy = i.CreatedBy,
                    CreatedByName = i.CreatedByNavigation?.UserName,
                    CreatedAt = i.CreatedAt,
                    EditedBy = i.EditedBy,
                    EditedByName = i.EditedByNavigation?.UserName,
                    UpdatedAt = i.UpdatedAt
                }).ToList() ?? new List<InterviewDto>(),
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
             }).ToList() ?? new List<CandidateExperienceDto>()
            }).ToList();
            return new PagedResult<CandidateScreeningDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
        public async Task<CandidateScreeningDto?> GetByIdAsync(int candidateId, CancellationToken ct = default)
        {
            var entity = await _candidateRepo.GetByIdAsync(candidateId, ct);

            if (entity == null) return null;

            return new CandidateScreeningDto
            {
                CandidateId = entity.CandidateId,
                Mrfid = entity.Mrfid,

                ResumeName = entity.ResumeName,
                ResumeUrl = entity.ResumeUrl,

                CandidateName = entity.CandidateName,
                Gender = entity.Gender,
                Dob = entity.Dob,
                Experience = entity.Experience,
                JobTitle = entity.JobTitle,
                EmailId = entity.EmailId,
                EducationStartDate = entity.EducationStartDate,
                EducationEndDate = entity.EducationEndDate,
                Percentage = entity.Percentage,
                ContactNumber = entity.ContactNumber,
                HighestQualification = entity.HighestQualification,
                Specialization = entity.Specialization,
                Institution = entity.Institution,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                CurrentCtc = entity.CurrentCtc,
                ExpectedCtc = entity.ExpectedCtc,
                CompanyName = entity.CompanyName,
                NoticePeriod = entity.NoticePeriod,
                Location = entity.Location,
                Hrremark = entity.Hrremark,
                EmployeeSource = entity.EmployeeSource,
                ReferralEmployeeId = entity.ReferralEmployeeId,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                CreatedByName = entity.CreatedByNavigation?.UserName,
                EditedAt = entity.EditedAt,
                EditedBy = entity.EditedBy,
                EditedByName = entity.EditedByNavigation?.UserName,
                IsActive = entity.IsActive,
                IsAddCandidate = entity.IsAddCandidate,
            };
        }

        public async Task<bool> CreateCandidateAsync(CandidateScreeningInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));


            var maxPositions = await _candidateRepo.GetNoOfPositionsAsync(dto.Mrfid, ct);

            if (!maxPositions.HasValue)
                throw new Exception("Invalid MRF ID");

            var currentCount = await _candidateRepo.GetActiveCandidateCountByMrfIdAsync(dto.Mrfid, ct);

            if (currentCount >= maxPositions.Value)
                throw new Exception($"Cannot add candidate. MRF has only {maxPositions.Value} positions.");


            var entity = new CandidateScreening
            {
                Mrfid = dto.Mrfid,
                ResumeName = dto.ResumeName,
                ResumeUrl = dto.ResumeUrl,
                CandidateName = dto.CandidateName,
                Gender = dto.Gender,
                Dob = dto.Dob,
                EmailId = dto.EmailId,
                DepartmentId = dto.DepartmentId,
                ContactNumber = dto.ContactNumber,
                EducationStartDate = dto.EducationStartDate?.ToUniversalTime(),
                EducationEndDate = dto.EducationEndDate?.ToUniversalTime(),
                Percentage = dto.Percentage,
                HighestQualification = dto.HighestQualification,
                Specialization = dto.Specialization,
                Institution = dto.Institution,
                StartDate = dto.StartDate.ToUniversalTime(),
                EndDate = dto.EndDate.ToUniversalTime(),
                CurrentCtc = dto.CurrentCtc,
                ExpectedCtc = dto.ExpectedCtc,
                CompanyName = dto.CompanyName,
                NoticePeriod = dto.NoticePeriod,
                Experience = dto.Experience,
                JobTitle = dto.JobTitle,
                Location = dto.Location,
                CompanyId = _currentUser.CompanyId(),
                BranchId = (short?)_currentUser.BranchId(),
                Hrremark = dto.Hrremark,
                EmployeeSource = dto.EmployeeSource,
                ReferralEmployeeId = dto.ReferralEmployeeId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = loggedInUserId,
                IsActive = true,
                IsAddCandidate = true
            };

            await _candidateRepo.SaveAsync(entity, ct);


            var auditData = new
            {
                entity.CandidateId,
                entity.Mrfid,
                entity.CandidateName,
                entity.EmailId,
                entity.ContactNumber,
                entity.HighestQualification,
                entity.Experience,
                entity.IsActive,
                entity.IsAddCandidate,
                entity.CreatedAt,
                entity.CreatedBy
            };

            await _auditRepo.AddAsync(
                nameof(CandidateScreening),
                entity.CandidateId.ToString(),
                null,
                JsonSerializer.Serialize(auditData),
                "Created candidate screening record",
                loggedInUserId,
                ct
            );

            return true;
        }

        public async Task<bool> UpdateCandidateAsync(CandidateScreeningInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (!dto.CandidateId.HasValue)
                throw new ArgumentException("CandidateId is required for update.");
            var entity = await _candidateRepo.GetByIdAsync(dto.CandidateId.Value, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Candidate {dto.CandidateId} not found.");
            var isApprovedByHrManager = await _candidateRepo.IsApprovedByHrManagerAsync(dto.CandidateId.Value, ct);
            if (isApprovedByHrManager)
                throw new InvalidOperationException("Cannot update candidate after HR Manager approval.");
            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.CandidateId,
                entity.CandidateName,
                entity.EmailId,
                entity.ContactNumber,
                entity.JobTitle,
                entity.CompanyName,
                entity.ExpectedCtc,
                entity.CurrentCtc,
                entity.IsActive
            });
            entity.Mrfid = dto.Mrfid;
            entity.CompanyId = _currentUser.CompanyId();
            entity.BranchId = (short?)_currentUser.BranchId();
            entity.ResumeName = dto.ResumeName;
            entity.ResumeUrl = dto.ResumeUrl;
            entity.JobTitle = dto.JobTitle;
            entity.CandidateName = dto.CandidateName;
            entity.DepartmentId = dto.DepartmentId;
            entity.Gender = dto.Gender;
            entity.Dob = dto.Dob;
            entity.EmailId = dto.EmailId;
            entity.ContactNumber = dto.ContactNumber;
            entity.HighestQualification = dto.HighestQualification;
            entity.EducationStartDate = dto.EducationStartDate?.ToUniversalTime();
            entity.EducationEndDate = dto.EducationEndDate?.ToUniversalTime();
            entity.Percentage = dto.Percentage;
            entity.Specialization = dto.Specialization;
            entity.Institution = dto.Institution;
            entity.StartDate = dto.StartDate.ToUniversalTime();
            entity.EndDate = dto.EndDate.ToUniversalTime();
            entity.CurrentCtc = dto.CurrentCtc;
            entity.CompanyName = dto.CompanyName;
            entity.NoticePeriod = dto.NoticePeriod;
            entity.Experience = dto.Experience;
            entity.ExpectedCtc = dto.ExpectedCtc;
            entity.Location = dto.Location;
            entity.Hrremark = dto.Hrremark;
            entity.EmployeeSource = dto.EmployeeSource;
            entity.ReferralEmployeeId = dto.ReferralEmployeeId;
            entity.EditedAt = DateTime.UtcNow.ToUniversalTime();
            entity.EditedBy = loggedInUserId;
            entity.IsActive = true;
            entity.IsAddCandidate = true;
            await _candidateRepo.UpdateAsync(entity, ct);
            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.CandidateId,
                entity.CandidateName,
                entity.EmailId,
                entity.ContactNumber,
                entity.JobTitle,
                entity.CompanyName,
                entity.ExpectedCtc,
                entity.CurrentCtc,
                entity.IsActive
            });
            await _auditRepo.AddAsync(
                nameof(CandidateScreening),
                entity.CandidateId.ToString(),
                oldSnapshot,
                newSnapshot,
                dto.ReasonToEdit ?? "Updated the candidate details",
                loggedInUserId,
                ct
            );

            return true;
        }

        public async Task<bool> DeleteCandidateAsync(
    int candidateId,
    int loggedInUserId,
    CancellationToken ct = default)
        {

            var entity = await _candidateRepo.GetByIdAsync(candidateId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Candidate {candidateId} not found.");
            var isApproved = await _candidateRepo.IsApprovedByHrManagerAsync(candidateId, ct);
            if (isApproved)
                throw new InvalidOperationException("Candidate approved by HR Manager cannot be deleted.");


            var oldSnapshot = JsonSerializer.Serialize(new
            {
                entity.CandidateId,
                entity.CandidateName,
                entity.EmailId,
                entity.StatusId,
                entity.CreatedAt,
                entity.IsActive
            });
            entity.IsActive = false;
            entity.EditedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
            entity.EditedBy = loggedInUserId;
            await _candidateRepo.UpdateAsync(entity, ct);
            var newSnapshot = JsonSerializer.Serialize(new
            {
                entity.CandidateId,
                entity.CandidateName,
                entity.EmailId,
                entity.StatusId,
                entity.IsActive,
                entity.EditedAt
            });
            await _auditRepo.AddAsync(
                nameof(CandidateScreening),
                entity.CandidateId.ToString(),
                oldSnapshot,
                newSnapshot,
                reasonText: "Soft deleted candidate screening record.",
                loggedInUserId,
                ct);

            return true;
        }

        public async Task<PagedResult<CandidateScreeningDtos>> GetCandidateListAsyncs(
     int loggedInUserId,
     Guid companyId,
     short branchId,
     int? candidateId = null,
     int? mrfId = null,
     int? statusId = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            var (data, totalCount) = await _candidateRepo.GetCandidateListAsyncs(
                companyId,
                branchId,
                candidateId,
                mrfId,
                isActive: true, // Force only active records
                statusId,
                searchText,
                pageNo,
                pageSize,
                ct);

            var result = data.Select(c => new CandidateScreeningDtos
            {
                CandidateId = c.CandidateId,
                Mrfid = c.Mrfid,
                CandidateName = c.CandidateName,
                EmailId = c.EmailId,
                Dob = c.Dob,
                Gender = c.Gender,
                JobTitle = c.JobTitle,
                Specialization = c.Specialization,
                ResumeName = c.ResumeName,
                ResumeUrl = c.ResumeUrl,
                ContactNumber = c.ContactNumber,
                HighestQualification = c.HighestQualification,
                EducationStartDate = c.EducationStartDate,
                EducationEndDate = c.EducationEndDate,
                Percentage = c.Percentage,
                CurrentCtc = c.CurrentCtc,
                ExpectedCtc = c.ExpectedCtc,
                CompanyName = c.CompanyName,
                NoticePeriod = c.NoticePeriod,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Experience = c.Experience,
                Location = c.Location,
                DepartmentId = c.DepartmentId,
                DepartmentName = c.Department?.DepartmentName,
                Hrremark = c.Hrremark,
                EmployeeSource = c.EmployeeSource,
                ReferralEmployeeId = c.ReferralEmployeeId,
                OverallStatusId = c.OverallStatusId,
                OverallStatusName = c.OverallStatus?.StatusAction ?? string.Empty,
                IsActive = c.IsActive,
                IsAddCandidate = c.IsAddCandidate,
                CreatedBy = c.CreatedBy,
                CreatedByName = c.CreatedByNavigation?.UserName,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                EditedBy = c.EditedBy,
                EditedByName = c.EditedByNavigation?.UserName,
                StatusId = c.StatusId,
                status = c.Status?.StatusAction ?? string.Empty,
                Reason = c.Reason,
                Interviews = c.Interviews?.Select(i => new InterviewDto
                {
                    InterviewId = i.InterviewId,
                    CandidateScreeningId = i.CandidateScreeningId,
                    InterviewModeId = i.InterviewModeId,
                    InterviewModeName = i.InterviewMode?.InterviewModeName,
                    ScheduledDate = i.ScheduledDate,
                    InterviewRound = i.InterviewRound,
                    Feedback = i.Feedback ?? string.Empty,
                    Status = i.Status?.StatusAction ?? string.Empty,
                    StatusId = i.StatusId,
                    PrimaryInterviewer = i.PrimaryInterviewer,
                    SecondaryInterviewer = i.SecondaryInterviewer,
                    FromTime = i.FromTime,
                    ToTime = i.ToTime,
                    MeetingLink = i.MeetingLink,
                    IsActive = i.IsActive,
                    CreatedBy = i.CreatedBy,
                    CreatedByName = i.CreatedByNavigation?.UserName,
                    CreatedAt = i.CreatedAt,
                    EditedBy = i.EditedBy,
                    EditedByName = i.EditedByNavigation?.UserName,
                    UpdatedAt = i.UpdatedAt
                }).ToList() ?? new List<InterviewDto>(),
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
        }).ToList() ?? new List<CandidateExperienceDto>()
            }).ToList();


            return new PagedResult<CandidateScreeningDtos>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> ApproveCandidateAsync(
    int loggedInUserId,
    CandidateApprovalRequest request,
    CancellationToken ct = default)
        {
            var candidate = await _candidateRepo.GetByIdAsync(request.CandidateId, ct);
            if (candidate == null)
                return false;

            // update candidate
            candidate.StatusId = request.StatusId;
            candidate.ApprovedBy = loggedInUserId;
            candidate.Reason = request.Reason;
            candidate.EditedAt = DateTime.UtcNow;
            candidate.EditedBy = loggedInUserId;

            await _candidateRepo.SaveAsync(ct);

            var auditData = new
            {
                candidate.CandidateId,
                candidate.Mrfid,
                candidate.StatusId,
                candidate.ApprovedBy,
                candidate.EditedAt,
                candidate.EditedBy
            };

            string reason = string.IsNullOrWhiteSpace(request.Reason)
                ? "Candidate approval status updated."
                : request.Reason;

            await _auditRepo.AddAsync(
                nameof(CandidateScreening),
                candidate.CandidateId.ToString(),
                null,
                JsonSerializer.Serialize(auditData),
                reason,
                loggedInUserId,
                ct
            );



            var createdByUser = await _userManagementService.GetUserByIdAsync(candidate.CreatedBy, ct)
                ?? throw new KeyNotFoundException("Creator of candidate not found.");
            var updatedByUser = await _userManagementService.GetUserByIdAsync(loggedInUserId, ct)
                ?? throw new KeyNotFoundException("Approving user not found.");
            var companyId = createdByUser.CompanyId;
            var branchId = createdByUser.BranchId;
            var statusText = $"StatusId {request.StatusId}";
            string title = $"Candidate {statusText}";
            string message = $"{updatedByUser.UserName} has updated the candidate (MRF: '{candidate.Mrfid}') status to {statusText}.";
            var recipientIds = new List<int> { createdByUser.UserId };

            await _notificationService.SendNotificationsAsync(
                companyId,
                branchId,
                ModuleConstants.CanidateScreening,
                ModuleConstants.CanidateApprove,
                recipientIds,
                title,
                message,
                NotificationActions.VIEW_PROFILE,
                candidate.CandidateId.ToString(),
                ct
            );

            AppLogger.Info($"[ApproveCandidateAsync] Notification sent to UserId={createdByUser.UserId} for CandidateId={candidate.CandidateId}");

            return true;
        }

        public async Task<ApprovalResponse> ApproveWholeCandidateAsync(
    int loggedInUserId,
    CandidateWholeApprovalRequest request,
    CancellationToken ct = default)
        {
            var candidate = await _candidateRepo.GetByIdAsync(request.CandidateId, ct);
            if (candidate == null)
                return new ApprovalResponse { Success = false, Message = "Candidate not found" };

            if (candidate.IsOfferReleased.HasValue)
            {
                return new ApprovalResponse
                {
                    Success = false,
                    Message = "You have already approved/rejected this candidate"
                };
            }

            candidate.IsOfferReleased = request.IsOfferReleased;
            candidate.EditedBy = loggedInUserId;
            candidate.EditedAt = DateTime.UtcNow;

            User? userToCreate = null;
            string? plainPassword = null;

            if (request.IsOfferReleased == true)
            {
                var companyId = _currentUser.CompanyId();
                var empTypeId = 7;


                var existPrefix = await _employeePrefixRepo.GetPrefixesAsync(companyId, empTypeId, true, "asc", ct);
                if (!existPrefix.Any())
                    throw new ArgumentException($"No active prefix configured for Company & Employee type");

                var prefix = existPrefix.First();
                int nextNumber = prefix.Sequence + 1;
                string employeeCode = $"{prefix.Prefix}{nextNumber:D3}";
                var normalizedEmployeeCode = Guard.Normalize(employeeCode);
                await _employeePrefixRepo.UpdateSequenceAsync(companyId, empTypeId, nextNumber, loggedInUserId, ct);
                plainPassword = "Welcome@123";
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);


                userToCreate = new User
                {
                    EmployeeCode = normalizedEmployeeCode?.ToUpperInvariant()
                                ?? throw new ArgumentException("Employee code cannot be null or empty.", nameof(normalizedEmployeeCode)),
                    UserName = candidate.CandidateName,
                    Email = candidate.EmailId,
                    DepartmentId = candidate.DepartmentId,
                    Password = hashedPassword,
                    EmpTypeId = empTypeId,
                    CompanyId = companyId,
                    IsConfirmed = false,
                    IsProbation = true,
                    JoiningDate = DateOnly.FromDateTime(DateTime.UtcNow),
                    CreatedBy = loggedInUserId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    Gender = candidate.Gender ?? "N/A",
                    FirstLogin = true
                };
            }

            var result = await _candidateRepo.ApproveWholeCandidateAsync(candidate, userToCreate, ct);
            return new ApprovalResponse
            {
                Success = result,
                Message = request.IsOfferReleased ? "Candidate approved successfully" : "Candidate rejected successfully"
            };
        }
        public async Task<bool> UpdateCandidateOverallStatusAsync(
          int loggedInUserId,
          UpdateCandidateOverallStatusRequest request,
          CancellationToken ct = default)
        {

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var candidate = await _candidateRepo.GetByIdAsync(request.CandidateId, ct);
            if (candidate == null)
                throw new KeyNotFoundException($"Candidate with ID {request.CandidateId} not found.");


            var oldData = new
            {
                candidate.CandidateId,
                candidate.OverallStatusId,
                candidate.StatusId,
                candidate.EditedBy,
                candidate.EditedAt
            };


            candidate.OverallStatusId = request.OverallStatusId;
            candidate.EditedBy = loggedInUserId;
            candidate.EditedAt = DateTime.UtcNow;


            await _candidateRepo.UpdateAsync(candidate, ct);


            var newData = new
            {
                candidate.CandidateId,
                candidate.OverallStatusId,
                candidate.StatusId,
                candidate.EditedBy,
                candidate.EditedAt
            };


            var reasonText = string.IsNullOrWhiteSpace(request.Reason)
                ? "Candidate overall status updated"
                : request.Reason;

            var auditId = await _auditRepo.AddAsync(
                nameof(CandidateScreening),
                candidate.CandidateId.ToString(),
                oldValue: oldData,
                newValue: newData,
                reasonText,
                loggedInUserId,
                ct
            );

            await _candidateRepo.UpdateAsync(candidate, ct);

            return true;
        }
        private static CandidateExperienceDto ToDto(CandidateExperience e) =>
                   new CandidateExperienceDto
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
                   };


        public async Task<CandidateExperienceDto?> GetByExperienceIdAsync(int experienceId, CancellationToken ct = default)
        {
            var e = await _candidateRepo.GetByExperienceIdAsync(experienceId, ct);
            return e == null ? null : ToDto(e);
        }

        public async Task<IEnumerable<CandidateExperienceDto>> GetByCandidateIdAsync(int candidateId, CancellationToken ct = default)
        {
            var list = await _candidateRepo.GetByCandidateIdAsync(candidateId, ct);
            return list.Select(ToDto);
        }

        public async Task<IEnumerable<CandidateExperienceDto>> CreateManyAsync(
    IEnumerable<CreateCandidateExperienceDto> dtos,
    int loggedInUserId,
    CancellationToken ct = default)
        {
            if (dtos == null || !dtos.Any())
                return Array.Empty<CandidateExperienceDto>();

            if (loggedInUserId <= 0)
                throw new UnauthorizedAccessException("Invalid logged-in user.");

            var entities = dtos.Select(d => new CandidateExperience
            {
                Experience = string.IsNullOrWhiteSpace(d.Experience) ? null : Regex.Replace(d.Experience.Trim(), @"\s+", " "),
                JobTitle = string.IsNullOrWhiteSpace(d.JobTitle) ? null : Regex.Replace(d.JobTitle.Trim(), @"\s+", " "),
                CompanyName = string.IsNullOrWhiteSpace(d.CompanyName) ? null : Regex.Replace(d.CompanyName.Trim(), @"\s+", " "),
                StartDate = d.StartDate,
                EndDate = d.EndDate,
                Address = d.Address,
                ContactInfo = d.ContactInfo,
                CandidateId = d.CandidateId,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            }).ToList();

            await _candidateRepo.AddRangeAsync(entities, ct);
            await _candidateRepo.SaveChangesAsync(ct);

            return entities.Select(ToDto);
        }



        public async Task<bool> UpdateAsync(int experienceId, UpdateCandidateExperienceDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (loggedInUserId <= 0)
                throw new UnauthorizedAccessException("Invalid logged-in user.");

            var entity = await _candidateRepo.GetByExperienceIdAsync(experienceId, ct);
            if (entity == null) return false;

            entity.Experience = dto.Experience ?? entity.Experience;
            entity.JobTitle = dto.JobTitle ?? entity.JobTitle;
            entity.CompanyName = dto.CompanyName ?? entity.CompanyName;
            entity.StartDate = dto.StartDate ?? entity.StartDate;
            entity.EndDate = dto.EndDate ?? entity.EndDate;
            entity.Address = dto.Address ?? entity.Address;
            entity.ContactInfo = dto.ContactInfo ?? entity.ContactInfo;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;
            entity.IsActive = true;

            await _candidateRepo.UpdateAsync(entity, ct);
            await _candidateRepo.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteAsync(int experienceId, int userId, CancellationToken ct = default)
        {
            var entity = await _candidateRepo.GetByExperienceIdAsync(experienceId, ct);
            if (entity == null) return false;
            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _candidateRepo.UpdateAsync(entity, ct);
            await _candidateRepo.SaveChangesAsync(ct);

            return true;
        }

    }

}

