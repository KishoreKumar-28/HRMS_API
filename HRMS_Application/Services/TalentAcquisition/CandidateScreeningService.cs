using Azure.Core;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using System.Text.Json;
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

        public CandidateScreeningService(ICandidateScreeningRepo candidateRepo, IAuditRepository auditRepo, CurrentUserAccessor currentUser, IUserManagementService userManagementService, IEmailSender emailSender)
        {
            _candidateRepo = candidateRepo;
            _auditRepo = auditRepo;
            _currentUser = currentUser;
            _userManagementService = userManagementService;
            _emailSender = emailSender;
        }

        public async Task<PagedResult<CandidateScreeningDto>> GetCandidateListAsync(
     int loggedInUserId,
     int? candidateId = null,
     int? mrfId = null,
     bool? isActive = true, // default to only active records
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching candidates. User={loggedInUserId}, Candidate={candidateId}, MRF={mrfId}, Search={searchText}");

            // fetch data from repo
            var (data, totalCount) = await _candidateRepo.GetCandidateListAsync(
     candidateId: candidateId,
     mrfId: mrfId,
     isActive: true,   // always fetch only active candidates
     pageNo: pageNo,
     pageSize: pageSize,
     ct: ct
 );


            // only active records
            data = data.Where(c => c.IsActive).ToList();

            // optionally filter by logged-in user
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

                totalCount = data.Count();
            }

            var result = data.Select(c => new CandidateScreeningDto
            {
                CandidateId = c.CandidateId,
                Mrfid = c.Mrfid,
                CandidateName = c.CandidateName,
                EmailId = c.EmailId,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                ReferralEmployeeId = c.ReferralEmployeeId,
                ContactNumber = c.ContactNumber,
                UploadResume = c.UploadResume,
                TempWorkforceId = c.TempWorkforceId,
                ResumeName=c.ResumeName,
                ResumeUrl=c.ResumeUrl,
                Dob = c.Dob,
                Experience = c.Experience,
                CompanyName = c.CompanyName,
                NoticePeriod = c.NoticePeriod,
                EducationStartDate = c.EducationStartDate,
                EducationEndDate = c.EducationEndDate,
                Percentage = c.Percentage,
                HighestQualification = c.HighestQualification,
                CurrentCtc = c.CurrentCtc,
                ExpectedCtc = c.ExpectedCtc,
                Location = c.Location,
                Hrremark = c.Hrremark,
                Availability = c.Availability,
                Status = c.Status?.StatusAction ?? string.Empty,
                EmployeeSource = c.EmployeeSource,
                IsActive = c.IsActive,
                IsAddCandidate=c.IsAddCandidate,
                CreatedBy = c.CreatedBy,
                CreatedByName = c.CreatedByNavigation?.UserName,
                EditedAt = c.EditedAt,
                EditedBy = c.EditedBy,
                EditedByName = c.EditedByNavigation?.UserName,
                Interviews = c.Interviews?.Select(i => new InterviewDto
                {
                    InterviewId = i.InterviewId,
                    CandidateScreeningId = i.CandidateScreeningId,
                    InterviewType = i.InterviewType,
                    ScheduledDate = i.ScheduledDate,
                    InterviewRound = i.InterviewRound,
                    Feedback = i.Feedback ?? string.Empty,
                    Status = i.Status?.StatusAction ?? string.Empty,
                    StatusId = i.StatusId,
                    PrimaryInterviewer = i.PrimaryInterviewer,
                    SecondaryInterviewer = i.SecondaryInterviewer,
                    IsMailToCandidate = i.IsMailToCandidate,
                    MeetingLink = i.MeetingLink,
                    IsActive = i.IsActive,
                    CreatedBy = i.CreatedBy,
                    CreatedByName = i.CreatedByNavigation?.UserName,
                    CreatedAt = i.CreatedAt,
                    EditedBy = i.EditedBy,
                    EditedByName = i.EditedByNavigation?.UserName,
                    UpdatedAt = i.UpdatedAt
                }).ToList() ?? new List<InterviewDto>()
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
                UploadResume = entity.UploadResume,
                ResumeName = entity.ResumeName,
                ResumeUrl = entity.ResumeUrl,
                TempWorkforceId = entity.TempWorkforceId,
                CandidateName = entity.CandidateName,
                Gender = entity.Gender,
                Dob = entity.Dob,
                Experience=entity.Experience,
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
                CompanyName=entity.CompanyName,
                NoticePeriod =entity.NoticePeriod,
                Location = entity.Location,
                Availability = entity.Availability,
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
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            var entity = new CandidateScreening
            {
                Mrfid = dto.Mrfid,
                UploadResume = dto.UploadResume,
                ResumeName = dto.ResumeName,
                ResumeUrl = dto.ResumeUrl,
                TempWorkforceId = dto.TempWorkforceId,
                CandidateName = dto.CandidateName,
                Gender = dto.Gender,
                Dob = dto.Dob,
                EmailId = dto.EmailId,
                DepartmentId=dto.DepartmentId,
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
                CompanyName=dto.CompanyName,
                NoticePeriod=dto.NoticePeriod,
                Experience =dto.Experience,
                Location = dto.Location,
                CompanyId=_currentUser.CompanyId(),
                BranchId = (short?)_currentUser.BranchId(),
                Availability = dto.Availability,
                Hrremark = dto.Hrremark,
                EmployeeSource = dto.EmployeeSource,
                ReferralEmployeeId = dto.ReferralEmployeeId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = loggedInUserId,
                IsActive = true,
                IsAddCandidate=true,
            };
            await _candidateRepo.SaveAsync(entity, ct);
            var auditId = await _auditRepo.AddAsync(
                nameof(CandidateScreening),
                entity.CandidateId.ToString(),
                null,
                JsonSerializer.Serialize(entity, new JsonSerializerOptions { ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles }),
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

           
            var oldSnapshot = JsonSerializer.Serialize(entity);

           
            entity.Mrfid = dto.Mrfid;
            entity.CompanyId = _currentUser.CompanyId();
            entity.BranchId = (short?)_currentUser.BranchId();
            entity.UploadResume = dto.UploadResume;
            entity.ResumeName = dto.ResumeName;
           entity. ResumeUrl = dto.ResumeUrl;
            entity.TempWorkforceId = dto.TempWorkforceId;
            entity.CandidateName = dto.CandidateName;
            entity.DepartmentId = dto.DepartmentId;
            entity.Gender = dto.Gender;
            entity.Dob = dto.Dob;
            entity.EmailId = dto.EmailId;
            entity.Availability = dto.Availability;
            entity.ContactNumber = dto.ContactNumber;
            entity.HighestQualification = dto.HighestQualification;
            entity.EducationStartDate = dto.EducationStartDate;
            entity.EducationEndDate = dto.EducationEndDate;
            entity.Percentage = dto.Percentage;
            entity.Specialization = dto.Specialization;
            entity.Institution = dto.Institution;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.CurrentCtc = dto.CurrentCtc;
            entity.CompanyName = dto.CompanyName;
            entity.NoticePeriod = dto.NoticePeriod;
            entity.Experience = dto.Experience;
            entity.ExpectedCtc = dto.ExpectedCtc;
            entity.Location = dto.Location;
            entity.Availability = dto.Availability;
            entity.Hrremark = dto.Hrremark;
            entity.EmployeeSource = dto.EmployeeSource;
            entity.ReferralEmployeeId = dto.ReferralEmployeeId;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = loggedInUserId;
            entity.IsActive = true;
            entity.IsAddCandidate = true;

            await _candidateRepo.UpdateAsync(entity, ct);

           
            var newSnapshot = JsonSerializer.Serialize(entity);
            await _auditRepo.AddAsync(
                nameof(CandidateScreening),
                entity.CandidateId.ToString(),
                oldSnapshot,
                newSnapshot,
                "Updated candidate screening record",
                loggedInUserId,
                ct);

            return true;
        }


        public async Task<bool> DeleteCandidateAsync(int candidateId, int loggedInUserId, string reasonText, CancellationToken ct = default)
        {
            var entity = await _candidateRepo.GetByIdAsync(candidateId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Candidate {candidateId} not found.");

            
            var isApproved = await _candidateRepo.IsApprovedByHrManagerAsync(candidateId, ct);
            if (isApproved)
                throw new InvalidOperationException("Candidate approved by HR Manager cannot be deleted.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = loggedInUserId;

            await _candidateRepo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            await _auditRepo.AddAsync(
                nameof(CandidateScreening),
                entity.CandidateId.ToString(),
                oldSnapshot,
                newSnapshot,
                $"Soft deleted candidate screening record. Reason: {reasonText}",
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
                UploadResume=c.UploadResume,
                ResumeName=c.ResumeName,
                ResumeUrl=c.ResumeUrl,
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
                Availability = c.Availability,
                Hrremark = c.Hrremark,
                EmployeeSource = c.EmployeeSource,
                ReferralEmployeeId = c.ReferralEmployeeId,
                IsActive = c.IsActive,
                IsAddCandidate = c.IsAddCandidate,
                CreatedBy = c.CreatedBy,
                CreatedByName = c.CreatedByNavigation?.UserName,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                EditedBy = c.EditedBy,
                EditedByName = c.EditedByNavigation?.UserName,
                status = c.Status?.StatusAction ?? string.Empty,
                Interviews = c.Interviews?.Select(i => new InterviewDto
                {
                    InterviewId = i.InterviewId,
                    CandidateScreeningId = i.CandidateScreeningId,
                    InterviewType = i.InterviewType,
                    ScheduledDate = i.ScheduledDate,
                    InterviewRound = i.InterviewRound,
                    Feedback = i.Feedback ?? string.Empty,
                    Status = i.Status?.StatusAction ?? string.Empty,
                    StatusId = i.StatusId,
                    PrimaryInterviewer = i.PrimaryInterviewer,
                    SecondaryInterviewer = i.SecondaryInterviewer,
                    IsMailToCandidate = i.IsMailToCandidate,
                    MeetingLink = i.MeetingLink,
                    IsActive = i.IsActive,
                    CreatedBy = i.CreatedBy,
                    CreatedByName = i.CreatedByNavigation?.UserName,
                    CreatedAt = i.CreatedAt,
                    EditedBy = i.EditedBy,
                    EditedByName = i.EditedByNavigation?.UserName,
                    UpdatedAt = i.UpdatedAt
                }).ToList() ?? new List<InterviewDto>()
            }).ToList();

            return new PagedResult<CandidateScreeningDtos>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }




        public async Task<bool> ApproveCandidateAsync(int loggedInUserId, CandidateApprovalRequest request, CancellationToken ct = default)
        {
            var candidate = await _candidateRepo.GetByIdAsync(request.CandidateId, ct);

            if (candidate == null)
                return false;
            candidate.StatusId = request.StatusId;
            candidate.ApprovedBy = loggedInUserId; 
            candidate.EditedAt = DateTime.UtcNow;

            await _candidateRepo.SaveAsync(ct);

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

            if (candidate.IsSelected.HasValue)
            {
                return new ApprovalResponse
                {
                    Success = false,
                    Message = "You have already approved/rejected this candidate"
                };
            }

            candidate.IsSelected = request.IsSelelected;
            candidate.EditedBy = loggedInUserId;
            candidate.EditedAt = DateTime.UtcNow;

            User? userToCreate = null;
            string? plainPassword = null;

            if (request.IsSelelected == true)
            {
                var companyId = _currentUser.CompanyId();

                // Generate default password
                plainPassword = "Welcome@123";
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);

                userToCreate = new User
                {
                    UserName = candidate.CandidateName,
                    Email = candidate.EmailId,
                    DepartmentId = candidate.DepartmentId,
                    Password = hashedPassword,
                    EmpTypeId = 7,
                    CompanyId = companyId,
                    IsConfirmed = false,
                    IsProbation = true,
                    JoiningDate = DateOnly.FromDateTime(DateTime.UtcNow),
                    CreatedBy = loggedInUserId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
            }

            var result = await _candidateRepo.ApproveWholeCandidateAsync(candidate, userToCreate, ct);

            
            if (request.IsSelelected == true && userToCreate != null && !string.IsNullOrWhiteSpace(candidate.EmailId))
            {
                string subject = "Offer Letter - HRMS System";
                string bodyHtml = $@"
              <p>Dear {candidate.CandidateName},</p>
            <p>Congratulations! We are pleased to inform you that you have been selected.</p>
            <p>Your HRMS login details are:</p>
            <ul>
                <li><b>Username:</b> {userToCreate.Email}</li>
                <li><b>Password:</b> {plainPassword}</li>
            </ul>
            <p>Please change your password after logging in for the first time.</p>
            <br/>
            <p>Best Regards,</p>
            <p>HR Team</p>";

                await _emailSender.SendEmailAsync(candidate.EmailId, subject, bodyHtml, ct);
            }

            return new ApprovalResponse
            {
                Success = result,
                Message = request.IsSelelected ? "Candidate approved successfully" : "Candidate rejected successfully"
            };
        }




    }

}

