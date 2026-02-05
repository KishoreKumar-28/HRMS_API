using Azure.Core;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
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
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Masters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Engineering;
using OpenXmlPowerTools;
using System.ComponentModel.Design;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using static iTextSharp.text.pdf.events.IndexEvents;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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
        private readonly IPreOfferMasterRepo _preofferrepo;
        private readonly IMRFRepo _mrfrepo;
        private readonly IFileUploadService _fileUploadService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IPreofferApprovalService _preofferApprovalService;
        private readonly IUserManagement _userRepo;
        private readonly string? _portalBaseUrl;
        private readonly INotificationConfigurationService _notificationConfigurationService;
        private readonly IStatusRepository _statusRepository;
        private readonly IPreofferApproval _preofferApprovalRepo;


        public CandidateScreeningService(ICandidateScreeningRepo candidateRepo, IConfiguration config,IPreofferApprovalService preofferApprovalService, IUserManagement userRepo, IAuditRepository auditRepo, CurrentUserAccessor currentUser, IUserManagementService userManagementService, IEmailSender emailSender, IEmployeePrefix employeePrefix, INotificationService notificationService, IPreOfferMasterRepo preofferrepo, IMRFRepo mrfrepo, IFileUploadService fileUploadService, IHttpClientFactory httpClientFactory,IConfiguration configuration,INotificationConfigurationService notificationConfigurationService,IStatusRepository statusRepository,IPreofferApproval preofferApproval)
        {
            _candidateRepo = candidateRepo;
            _auditRepo = auditRepo;
            _currentUser = currentUser;
            _employeePrefixRepo = employeePrefix;
            _userManagementService = userManagementService;
            _emailSender = emailSender;
            _notificationService = notificationService;
            _preofferrepo = preofferrepo;
            _mrfrepo = mrfrepo;
            _fileUploadService = fileUploadService;
            _httpClientFactory= httpClientFactory;
            _configuration = configuration;
            _preofferApprovalService = preofferApprovalService;
            _userRepo = userRepo;
            _portalBaseUrl = config.GetValue<string>("Portal:BaseUrl");
            _notificationConfigurationService= notificationConfigurationService;
            _statusRepository=statusRepository;
            _preofferApprovalRepo= preofferApproval;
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

            var result = new List<CandidateScreeningDto>();

            foreach (var c in data)
            {
                Guid companyId = _currentUser.CompanyId();

                string preJoiningDocsStatus = await GetDocumentStatusAsync(companyId, "Pre-offer", c.CandidateId);
                string postJoiningDocsStatus = await GetDocumentStatusAsync(companyId, "Post-offer", c.CandidateId);

                string preApprovalStatus = await GetPreApprovalStatusAsync(companyId, "Pre-offer", c.CandidateId);
                string postJoiningApprovalStatus = await GetPreApprovalStatusAsync(companyId, "Post-offer", c.CandidateId);
                var tempUserId =(int)await GetTempUserIdAsync((int)c.CandidateId);
                string preOfferStatus =await _candidateRepo.IsPreofferReleased(tempUserId, ct);           
                string preOfferUpdateStatus = await _candidateRepo.IsPreofferUpdateStatus(tempUserId,ct);  

                var candidateDto = new CandidateScreeningDto
                {
                    CandidateId = c.CandidateId,
                    TempUserId= tempUserId,
                    Mrfid = c.Mrfid,
                    EmpTypeId=c.Mrf?.EmploymentTypeId ?? 0,
                    EmpTypeName=c.Mrf?.EmploymentType?.EmpTypeName ?? string.Empty,
                    ReportingManagerId=c.Mrf?.ReportingManagerId,
                    ReportingManagerName=c.Mrf?.ReportingManager?.UserName ?? string.Empty,
                    CandidateName = c.CandidateName,
                    Gender = c.Gender,
                    EmailId = c.EmailId,
                    ReferralEmployeeId = c.ReferralEmployeeId,
                    ContactNumber = c.ContactNumber,
                    ResumeName = c.ResumeName ?? string.Empty,
                    ResumeUrl = c.ResumeUrl ?? string.Empty,
                    NoticePeriod = c.NoticePeriod ?? string.Empty,
                    Percentage = c.Percentage,
                    HighestQualification = c.HighestQualification,
                    Specialization = c.Specialization,
                    Institution = c.Institution,
                    CurrentCtc = c.CurrentCtc,
                    ExpectedCtc = c.ExpectedCtc,
                    Location = c.Location,
                    Hrremark = c.Hrremark,
                    DepartmentId = c.DepartmentId,
                    DepartmentName = c.Department?.DepartmentName ?? string.Empty,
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
                    EducationStartDate = c.EducationStartDate,
                    EducationEndDate = c.EducationEndDate,

                    PreJoiningDocumentsStatus = preJoiningDocsStatus,
                    PostJoiningDocumentsStatus = postJoiningDocsStatus,
                    PreApprovalStatus = preApprovalStatus,
                    PreOfferStatus = preOfferStatus,
                    PreOfferUpdateStatus = preOfferUpdateStatus,
                    PostJoiningApprovalStatus = postJoiningApprovalStatus,

                    AddressLine1 = c.AddressLine1 ?? string.Empty,
                    AddressLine2 = c.AddressLine2 ?? string.Empty,
                    AddressLine3 = c.AddressLine3 ?? string.Empty,
                    CityId = c.CityId,
                    StateId = c.StateId,
                    CountryId = c.CountryId,
                    City = c.City?.CityName ?? string.Empty,
                    State = c.State?.StateName ?? string.Empty,
                    Country = c.Country?.CountryName ?? string.Empty,
                    AlternateContactNumber = c.AlternateContactNumber ?? string.Empty,
                    EmergencyContactPersonName = c.EmergencyContactPersonName ?? string.Empty,
                    EmergencyContactNumber = c.EmergencyContactNumber ?? string.Empty,
                    Domicile = c.Domicile ?? string.Empty,
                    PlaceOfBirth = c.PlaceOfBirth ?? string.Empty,
                    Religion = c.Religion ?? string.Empty,
                    Nationality = c.Nationality ?? string.Empty,
                    IsOfferReleased =c.IsOfferReleased??false,
                    // Interviews
                    Interviews = c.Interviews?.Select(i => new InterviewDto
                    {
                        InterviewId = i.InterviewId,
                        CandidateScreeningId = i.CandidateScreeningId,
                        InterviewModeId = i.InterviewModeId,
                        InterviewModeName = i.InterviewMode?.InterviewModeName ?? string.Empty,
                        ScheduledDate = i.ScheduledDate,
                        InterviewRound = i.InterviewRound,
                        Feedback = i.Feedback ?? string.Empty,
                        Status = i.Status?.StatusAction ?? string.Empty,
                        StatusId = i.StatusId,
                        PrimaryInterviewerId = i.PrimaryInterviewer,
                        PrimaryInterviewerName = i.PrimaryInterviewerNavigation.UserName,
                        SecondaryInterviewerId = i.SecondaryInterviewer,
                        SecondaryIterviewerName = i.SecondaryInterviewerNavigation?.UserName ?? "",
                        FromTime = i.FromTime ?? string.Empty,
                        ToTime = i.ToTime ?? string.Empty,
                        MeetingLink = i.MeetingLink,
                        IsActive = i.IsActive,
                        CreatedBy = i.CreatedBy,
                        CreatedByName = i.CreatedByNavigation?.UserName,
                        CreatedAt = i.CreatedAt,
                        EditedBy = i.EditedBy,
                        EditedByName = i.EditedByNavigation?.UserName,
                        UpdatedAt = i.UpdatedAt
                    }).ToList() ?? new List<InterviewDto>(),

                    // Experiences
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
                        }).ToList() ?? new List<CandidateExperienceDto>(),
                };

                result.Add(candidateDto);
            }

            return new PagedResult<CandidateScreeningDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        private async Task<int?> GetTempUserIdAsync(int candidateId)
        {
            var tempUser = await _candidateRepo.getTempUser(candidateId);
            return tempUser?.TempUserId??0;
        }

        private async Task<string> GetDocumentStatusAsync(Guid companyId, string type, int candidateId)
        {
            var tempUserId = await GetTempUserIdAsync(candidateId);

            if (tempUserId == null)
                return StatusConstants.Pending;

            return await _preofferApprovalService.CheckEmployeeDocumentStatus(
                companyId, tempUserId.Value, type
            );
        }

        private async Task<string> GetPreApprovalStatusAsync(Guid companyId, string type, int candidateId)
        {
            var tempUserId = await GetTempUserIdAsync(candidateId);

            if (tempUserId == null)
                return StatusConstants.Pending;

            return await _preofferApprovalService.CheckEmployeePreApprovalDocumentStatus(
                companyId, tempUserId.Value, type
            );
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
                //Dob = entity.Dob,
                EmailId = entity.EmailId,
                //EducationStartDate = entity.EducationStartDate,
                //EducationEndDate = entity.EducationEndDate,
                Percentage = entity.Percentage,
                ContactNumber = entity.ContactNumber,
                HighestQualification = entity.HighestQualification,
                Specialization = entity.Specialization,
                Institution = entity.Institution,
                CurrentCtc = entity.CurrentCtc,
                ExpectedCtc = entity.ExpectedCtc,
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
      
        public async Task<int> CreateCandidateAsync(CandidateScreeningInDto dto, int loggedInUserId, CancellationToken ct = default)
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
                //Dob = dto.Dob,
                EmailId = dto.EmailId,
                DepartmentId = dto.DepartmentId,
                ContactNumber = dto.ContactNumber,
                EducationStartDate = dto.EducationStartDate,
                EducationEndDate = dto.EducationEndDate,
                Percentage = dto.Percentage,
                HighestQualification = dto.HighestQualification,
                Specialization = dto.Specialization,
                Institution = dto.Institution,
                CurrentCtc = dto.CurrentCtc,
                ExpectedCtc = dto.ExpectedCtc,
                NoticePeriod = dto.NoticePeriod,
                Location = dto.Location,
                CompanyId = _currentUser.CompanyId(),
                BranchId = (short?)_currentUser.BranchId(),
                Hrremark = dto.Hrremark,
                EmployeeSource = dto.EmployeeSource,
                ReferralEmployeeId = dto.ReferralEmployeeId,
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                AddressLine3 = dto.AddressLine3,
                CityId = dto.CityId,
                StateId = dto.StateId,
                CountryId = dto.CountryId,
                AlternateContactNumber = dto.AlternateContactNumber,
                EmergencyContactPersonName = dto.EmergencyContactPersonName,
                EmergencyContactNumber = dto.EmergencyContactNumber,
                Domicile = dto.Domicile,
                PlaceOfBirth = dto.PlaceOfBirth,
                Religion = dto.Religion,
                Nationality= dto.Nationality,
              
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

            if (dto.Mrfid > 0)
            {
                var Mrf = await _mrfrepo.GetByIdAsync(dto.Mrfid, ct);
                if (Mrf != null)
                {
                    if (Mrf.CreatedBy > 0)
                    {
                        var createdByUser = await _userManagementService.GetUserByIdAsync(Mrf.CreatedBy, ct)
     ?? throw new KeyNotFoundException("Creator of MRF not found.");
                                var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
            (Guid)createdByUser.CompanyId,
            null,
            ModuleConstants.CandidateScreening,
            ModuleConstants.CandidateCreate,
            ct
        );
                        var config = configs.FirstOrDefault();

                        string notifTitle = config?.Title;
                        string notifMessage = config?.Description;
                        string notifAction = config?.Action ?? NotificationActions.VIEW_PROFILE;

                        await _notificationService.SendNotificationAsync(
                            createdByUser.UserId,
                            notifTitle,
                            notifMessage,
                            notifAction,
                            entity.CandidateId.ToString(),
                            ct
                        );


                    }
                }
            }
            
            return entity.CandidateId;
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
               
                entity.ExpectedCtc,
                entity.CurrentCtc,
                entity.IsActive
            });
            entity.Mrfid = dto.Mrfid;
            entity.CompanyId = _currentUser.CompanyId();
            entity.BranchId = (short?)_currentUser.BranchId();
            entity.ResumeName = dto.ResumeName;
            entity.ResumeUrl = dto.ResumeUrl;
           
            entity.CandidateName = dto.CandidateName;
            entity.DepartmentId = dto.DepartmentId;
            entity.Gender = dto.Gender;
            //entity.Dob = dto.Dob;
            entity.EmailId = dto.EmailId;
            entity.ContactNumber = dto.ContactNumber;
            entity.HighestQualification = dto.HighestQualification;
            entity.EducationStartDate = dto.EducationStartDate;
            entity.EducationEndDate = dto.EducationEndDate;
            entity.Percentage = dto.Percentage;
            entity.Specialization = dto.Specialization;
            entity.Institution = dto.Institution;
            entity.CurrentCtc = dto.CurrentCtc;
            entity.NoticePeriod = dto.NoticePeriod;
            entity.ExpectedCtc = dto.ExpectedCtc;
            entity.Location = dto.Location;
            entity.Hrremark = dto.Hrremark;
            entity.EmployeeSource = dto.EmployeeSource;
            entity.ReferralEmployeeId = dto.ReferralEmployeeId;
            entity.AddressLine1 = dto.AddressLine1;
            entity.AddressLine2 = dto.AddressLine2;
            entity.AddressLine3 = dto.AddressLine3;
            entity.CityId = dto.CityId;
            entity.StateId = dto.StateId;
            entity.CountryId = dto.CountryId;
            entity.AlternateContactNumber = dto.AlternateContactNumber;
            entity.EmergencyContactPersonName = dto.EmergencyContactPersonName;
            entity.EmergencyContactNumber = dto.EmergencyContactNumber;
            entity.Domicile = dto.Domicile;
            entity.PlaceOfBirth = dto.PlaceOfBirth;
            entity.Religion = dto.Religion;
            entity.Nationality = dto.Nationality;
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
            var (data, totalCount) = await _candidateRepo.GetCandidateListAsyncs(loggedInUserId,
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
                //Dob = c.Dob,
                Gender = c.Gender,
                Institution=c.Institution,
                Specialization = c.Specialization,
                ResumeName = c.ResumeName ?? string.Empty,
                ResumeUrl = c.ResumeUrl ?? string.Empty,
                ContactNumber = c.ContactNumber,
                HighestQualification = c.HighestQualification,
                EducationStartDate = c.EducationStartDate,
                EducationEndDate = c.EducationEndDate,
                Percentage = c.Percentage,
                CurrentCtc = c.CurrentCtc,
                ExpectedCtc = c.ExpectedCtc,     
                NoticePeriod = c.NoticePeriod ?? string.Empty,    
                Location = c.Location,
                DepartmentId = c.DepartmentId,
                DepartmentName = c.Department?.DepartmentName ?? string.Empty,
                Hrremark = c.Hrremark,
                EmployeeSource = c.EmployeeSource,
                ReferralEmployeeId = c.ReferralEmployeeId,
                OverallStatusId = c.OverallStatusId,
                OverallStatusName = c.OverallStatus?.StatusAction ?? string.Empty,
                IsActive = c.IsActive,
                IsAddCandidate = c.IsAddCandidate,
                CreatedBy = c.CreatedBy,
                CreatedByName = c.CreatedByNavigation?.UserName ?? string.Empty,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                EditedBy = c.EditedBy,
                EditedByName = c.EditedByNavigation?.UserName?? string.Empty,
                StatusId = c.StatusId,
                status = c.Status?.StatusAction ?? string.Empty,
                Reason = c.Reason,
                AddressLine1 = c.AddressLine1 ?? string.Empty,
                AddressLine2 = c.AddressLine2 ?? string.Empty,
                AddressLine3 = c.AddressLine3 ?? string.Empty,
                CityId = (short)c.CityId,
                StateId = (short)c.StateId,
                CountryId = (short)c.CountryId,
                City = c.City?.CityName,
                State= c.State?.StateName,
                Country = c.Country?.CountryName,
                AlternateContactNumber = c.AlternateContactNumber,
                EmergencyContactPersonName = c.EmergencyContactPersonName,
                EmergencyContactNumber = c.EmergencyContactNumber,
                Domicile = c.Domicile,
                PlaceOfBirth = c.PlaceOfBirth,
                Religion = c.Religion,
                Nationality = c.Nationality,
                IsOfferReleased = c.IsOfferReleased,
                Interviews = c.Interviews?.Select(i => new InterviewDto
                {
                    InterviewId = i.InterviewId,
                    CandidateScreeningId = i.CandidateScreeningId,
                    InterviewModeId = i.InterviewModeId,
                    InterviewModeName = i.InterviewMode?.InterviewModeName ?? string.Empty,
                    ScheduledDate = i.ScheduledDate,
                    InterviewRound = i.InterviewRound,
                    Feedback = i.Feedback ?? string.Empty,
                    Status = i.Status?.StatusAction ?? string.Empty,
                    StatusId = i.StatusId,
                    PrimaryInterviewerId = i.PrimaryInterviewer,
                    PrimaryInterviewerName = i.PrimaryInterviewerNavigation?.UserName ?? string.Empty,
                    SecondaryInterviewerId = i.SecondaryInterviewer,
                    SecondaryIterviewerName = i.SecondaryInterviewerNavigation?.UserName ?? string.Empty,
                    FromTime = i.FromTime ?? string.Empty,
                    ToTime = i.ToTime ?? string.Empty,
                    MeetingLink = i.MeetingLink,
                    IsActive = i.IsActive,
                    CreatedBy = i.CreatedBy,
                    CreatedByName = i.CreatedByNavigation?.UserName??string.Empty,
                    CreatedAt = i.CreatedAt,
                    EditedBy = i.EditedBy,
                    EditedByName = i.EditedByNavigation?.UserName ?? string.Empty,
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
            //var updatedByUser = await _userManagementService.GetUserByIdAsync(loggedInUserId, ct)
            //    ?? throw new KeyNotFoundException("Approving user not found.");
            //var companyId = createdByUser.CompanyId;
            //var branchId = createdByUser.BranchId;
            //var statusText = $"StatusId {request.StatusId}";
            //string title = $"Candidate {statusText}";
            //string message = $"{updatedByUser.UserName} has updated the candidate (MRF: '{candidate.Mrfid}') status to {statusText}.";
            //var recipientIds = new List<int> { createdByUser.UserId };

            //await _notificationService.SendNotificationsAsync(
            //    companyId,
            //    branchId,
            //    ModuleConstants.CandidateScreening,
            //    ModuleConstants.CandidateApprove,
            //    recipientIds,
            //    title,
            //    message,
            //    NotificationActions.VIEW_PROFILE,
            //    candidate.CandidateId.ToString(),
            //    ct
            //);
            var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
            (Guid)createdByUser.CompanyId,
            null,
            ModuleConstants.CandidateScreening,
            ModuleConstants.CandidateApprove,
            ct
        );
            var config = configs.FirstOrDefault();

            string notifTitle = config?.Title;
            string notifMessage = config?.Description;
            string notifAction = config?.Action ?? NotificationActions.VIEW_PROFILE;

            await _notificationService.SendNotificationAsync(
                createdByUser.UserId,
                notifTitle,
                notifMessage,
                notifAction,
                candidate.CandidateId.ToString(),
                ct
            );


            AppLogger.Info($"[ApproveCandidateAsync] Notification sent to UserId={createdByUser.UserId} for CandidateId={candidate.CandidateId}");

            return true;
        }
        public async Task<GenerateOfferResponse> GenerateAndSaveOfferFromPreofferTemplateAsync(
    GenerateOfferRequest request,
    int loggedInUserId,
    CancellationToken ct = default)
        {
            if (request == null)
                return new GenerateOfferResponse { Success = false, Message = "Request is empty." };

            if (request.CandidateId <= 0)
                return new GenerateOfferResponse { Success = false, Message = "Invalid candidate id." };

            // Get active template for company/branch
            var template = await _preofferrepo.GetActiveTemplateAsync(request.CompanyId, request.BranchId, ct);
            if (template == null)
                return new GenerateOfferResponse { Success = false, Message = "No template found for this company/branch." };

            // Get candidate
            var candidate = await _candidateRepo.GetByIdAsync(request.CandidateId, ct);
            if (candidate == null)
                return new GenerateOfferResponse { Success = false, Message = "Candidate not found." };

            // Optional: get MRF details if present (for job title etc.)
            string jobTitle = string.Empty;
            string recruiterName = string.Empty;
            if (candidate.Mrfid > 0)
            {
                var mrf = await _mrfrepo.GetByIdAsync(candidate.Mrfid, ct);
                if (mrf != null)
                {
                    jobTitle = mrf.PositionName ?? string.Empty;
                    
                }
            }

            // Build candidate of possible template URLs and try download (reuses your ResolveTemplateUrlsList)
            var triedUrls = ResolveTemplateUrlsList(template.TemplateUrl, template.TemplateName);
            // If template was stored directly (inline in DB) allow that too
            string templateTextFromDb = template.TemplateUrl; // optional: if your template entity has inline text
            byte[] downloadedBytes = null!;
            string contentType = string.Empty;
            string successfulUrl = null!;
            var http = _httpClientFactory.CreateClient();

            if (!string.IsNullOrWhiteSpace(templateTextFromDb))
            {
                // Template text present directly in DB — use it
                downloadedBytes = Encoding.UTF8.GetBytes(templateTextFromDb);
                contentType = "text/html";
            }
            else
            {
                // Try to download from any resolved URL
                foreach (var url in triedUrls)
                {
                    try
                    {
                        using var resp = await http.GetAsync(url, ct);
                        if (!resp.IsSuccessStatusCode)
                        {
                            AppLogger.Info($"Tried template URL '{url}' -> {resp.StatusCode}");
                            continue;
                        }

                        downloadedBytes = await resp.Content.ReadAsByteArrayAsync(ct);
                        contentType = resp.Content.Headers.ContentType?.MediaType ?? string.Empty;
                        successfulUrl = url;
                        AppLogger.Info($"Downloaded template from '{url}'");
                        break;
                    }
                    catch (OperationCanceledException)
                    {
                        return new GenerateOfferResponse { Success = false, Message = "Template download canceled." };
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Info($"Error downloading template from '{url}': {ex.Message}");
                        continue;
                    }
                }
            }

            if (downloadedBytes == null)
            {
                var msg = new StringBuilder();
                msg.AppendLine("Failed to load template (no inline text and no downloadable URL succeeded).");
                if (triedUrls?.Any() == true)
                {
                    msg.AppendLine("Tried URLs:");
                    foreach (var u in triedUrls) msg.AppendLine(u);
                }
                return new GenerateOfferResponse { Success = false, Message = msg.ToString() };
            }

            // Detect type (PDF/HTML/DOCX)
            bool isPdf = false, isHtml = false, isDocx = false;
            if (!string.IsNullOrWhiteSpace(contentType))
            {
                var ctLower = contentType.ToLowerInvariant();
                if (ctLower.Contains("pdf")) isPdf = true;
                if (ctLower.Contains("text") || ctLower.Contains("html")) isHtml = true;
                if (ctLower.Contains("officedocument") || ctLower.Contains("openxml")) isDocx = true;
            }

            if (!isPdf && downloadedBytes.Length > 4)
            {
                var header = Encoding.ASCII.GetString(downloadedBytes, 0, Math.Min(4, downloadedBytes.Length));
                if (header.StartsWith("%PDF")) isPdf = true;
                if (header.StartsWith("PK")) isDocx = true; // DOCX is a zip
                try
                {
                    var asText = Encoding.UTF8.GetString(downloadedBytes);
                    if (!isHtml && (asText.IndexOf("<html", StringComparison.OrdinalIgnoreCase) >= 0
                               || asText.IndexOf("<!doctype", StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        isHtml = true;
                    }
                }
                catch { }
            }

            // Helper: simple case-insensitive token replace
            static string ReplaceIgnoreCase(string input, string token, string replacement)
            {
                if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(token)) return input;
                return System.Text.RegularExpressions.Regex.Replace(
                    input,
                    System.Text.RegularExpressions.Regex.Escape(token),
                    _ => replacement ?? string.Empty,
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant
                );
            }

            // If PDF: upload original PDF bytes to blob and store URL
            if (isPdf)
            {
                try
                {
                    var base64Pdf = Convert.ToBase64String(downloadedBytes);
                    var fileName = $"offer_{request.CandidateId}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
                    string companyName = _currentUser?.CompanyName ?? request.CompanyId.ToString();
                    string branchName = request.BranchId.ToString();
                    string empCode = request.CandidateId.ToString();
                    string folderName = "offers";

                    var uploadedUrl = await _fileUploadService.UploadBase64FileAsync(base64Pdf, fileName, companyName, branchName, empCode, folderName);
                    if (string.IsNullOrWhiteSpace(uploadedUrl))
                        return new GenerateOfferResponse { Success = false, Message = "Upload failed: empty URL after uploading PDF." };

                    var offerStatus = new CandidateOfferStatus
                    {
                        CandidateId = request.CandidateId,
                        IsOfferReleased = true,
                        IsOfferAccepted = null,
                        OfferLetterUrl = uploadedUrl,
                        CompanyId = request.CompanyId,
                        BranchId = request.BranchId,
                        CreatedBy = loggedInUserId,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    };

                    await _candidateRepo.AddAsync(offerStatus, ct);

                    return new GenerateOfferResponse
                    {
                        Success = true,
                        Message = "PDF template uploaded and linked successfully.",
                        OfferLetterUrl = uploadedUrl
                    };
                }
                catch (Exception ex)
                {
                    return new GenerateOfferResponse { Success = false, Message = $"Failed to upload/save PDF template: {ex.Message}" };
                }
            }

            // DOCX: recommend using DOCX workflow (not implemented here)
            if (isDocx)
            {
                //return new GenerateOfferResponse
                //{
                //    Success = false,
                //    Message = "Template appears to be DOCX (binary). Use a DOCX templating workflow (OpenXML/DocX) to replace placeholders and then upload resulting file. This method currently supports filling HTML/text templates and copying PDFs."
                //};
            }

            // HTML / plain text handling: fill placeholders, upload to blob, save DB
            if (isHtml || !isHtml) // treat as text/html by default if not pdf/docx
            {
                string templateText;
                try
                {
                    templateText = Encoding.UTF8.GetString(downloadedBytes);
                }
                catch (Exception ex)
                {
                    return new GenerateOfferResponse { Success = false, Message = $"Failed to decode template text: {ex.Message}" };
                }

                if (string.IsNullOrWhiteSpace(templateText))
                    return new GenerateOfferResponse { Success = false, Message = "Template text is empty after decoding." };

                // Build placeholder dictionary (extend as needed)
                var placeholders = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
                {
                    ["{{CandidateName}}"] = candidate.CandidateName ?? "",
                    ["{{Location}}"] = candidate.Location ?? "",
                    ["{{OfferDate}}"] = DateTime.UtcNow.ToString("dd-MMM-yyyy"),
                    ["{{JoiningDate}}"] = (DateTime.UtcNow.AddDays(7).ToString("dd-MMM-yyyy")),
                    ["{{CompanyName}}"] = _currentUser?.CompanyName,
                    ["{{JobTitle}}"] = jobTitle ?? "",
                    ["{{RecruiterName}}"] = recruiterName ?? ""
                };
                string filled = templateText;
                foreach (var kv in placeholders)
                {
                    var key = kv.Key;
                    var value = kv.Value ?? string.Empty;
                    
                    filled = ReplaceIgnoreCase(filled, key, value);
                    var keyNoBraces = key.Trim('{', '}');
                    filled = ReplaceIgnoreCase(filled, $"{{{{{keyNoBraces}}}}}", value);
                }

              

                try
                {
                    var finalBytes = Encoding.UTF8.GetBytes(filled);
                    var base64Content = Convert.ToBase64String(finalBytes);
                    var fileName = $"offer_{request.CandidateId}_{DateTime.UtcNow:yyyyMMddHHmmss}.html";
                    string companyName = _currentUser?.CompanyName ?? request.CompanyId.ToString();
                    string branchName = request.BranchId.ToString();
                    string empCode = request.CandidateId.ToString();
                    string folderName = "offers";

                    var uploadedUrl = await _fileUploadService.UploadBase64FileAsync(base64Content, fileName, companyName, branchName, empCode, folderName);
                    if (string.IsNullOrWhiteSpace(uploadedUrl))
                        return new GenerateOfferResponse { Success = false, Message = "Upload failed: empty URL after uploading filled template." };

                    var offerStatus = new CandidateOfferStatus
                    {
                        CandidateId = request.CandidateId,
                        IsOfferReleased = true,
                        IsOfferAccepted = null,
                        OfferLetterUrl = uploadedUrl,
                        CompanyId = request.CompanyId,
                        BranchId = request.BranchId,
                        CreatedBy = loggedInUserId,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    };

                    await _candidateRepo.AddAsync(offerStatus, ct);

                    return new GenerateOfferResponse
                    {
                        Success = true,
                        Message = "Template filled, uploaded and linked successfully.",
                        OfferLetterUrl = uploadedUrl
                    };
                }
                catch (Exception ex)
                {
                    return new GenerateOfferResponse { Success = false, Message = $"Failed to upload/save filled template: {ex.Message}" };
                }
            }

            // Fallback (should not be reached)
            return new GenerateOfferResponse { Success = false, Message = "Unhandled template type." };
        }


        private List<string> ResolveTemplateUrlsList(string? templateUrl, string? templateName)
        {
            var triedUrls = new List<string>();
            var rawTemplateUrl = templateUrl?.Trim();
            var rawTemplateName = templateName?.Trim();

            if (!string.IsNullOrWhiteSpace(rawTemplateUrl) && Uri.IsWellFormedUriString(rawTemplateUrl, UriKind.Absolute))
                triedUrls.Add(rawTemplateUrl);

            if (!string.IsNullOrWhiteSpace(rawTemplateName) && Uri.IsWellFormedUriString(rawTemplateName, UriKind.Absolute)
                && !triedUrls.Contains(rawTemplateName))
                triedUrls.Add(rawTemplateName);

            var candidatePath = !string.IsNullOrWhiteSpace(rawTemplateUrl) ? rawTemplateUrl : rawTemplateName;

            static string JoinBaseAndPath(string baseUrl, string path) =>
                $"{baseUrl.TrimEnd('/')}/{path.TrimStart('/')}";

            if (string.IsNullOrWhiteSpace(candidatePath))
                return triedUrls.Distinct().ToList();

            if (candidatePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || candidatePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                if (!triedUrls.Contains(candidatePath))
                    triedUrls.Add(candidatePath);
                var encoded = EncodePathVariations(candidatePath);
                foreach (var u in encoded)
                    if (!triedUrls.Contains(u)) triedUrls.Add(u);

                return triedUrls.Distinct().ToList();
            }

            if (!Uri.IsWellFormedUriString(candidatePath, UriKind.Absolute))
            {
                var blobBase = _configuration["Blob:BaseUrl"]?.TrimEnd('/');
                if (!string.IsNullOrWhiteSpace(blobBase))
                {
                    var u = JoinBaseAndPath(blobBase, candidatePath);
                    if (!triedUrls.Contains(u)) triedUrls.Add(u);
                }

                var conn = _configuration["AzureBlob:ConnectionString"];
                var containerFromConfig = _configuration["AzureBlob:Hrms"] ?? _configuration["AzureBlob:Container"];
                if (!string.IsNullOrWhiteSpace(conn) && !string.IsNullOrWhiteSpace(containerFromConfig))
                {
                    var parts = conn.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    var accountPart = parts.FirstOrDefault(p => p.TrimStart().StartsWith("AccountName=", StringComparison.OrdinalIgnoreCase));
                    if (accountPart != null)
                    {
                        var account = accountPart.Split('=', 2)[1].Trim();
                        if (!string.IsNullOrWhiteSpace(account))
                        {
                            var baseUrl = $"https://{account}.blob.core.windows.net/{containerFromConfig.Trim().Trim('/')}";
                            var u = JoinBaseAndPath(baseUrl, candidatePath);
                            if (!triedUrls.Contains(u)) triedUrls.Add(u);
                        }
                    }
                }

                if (!candidatePath.Contains("://"))
                {
                    var maybe = "https://" + candidatePath.TrimStart('/');
                    if (Uri.IsWellFormedUriString(maybe, UriKind.Absolute) && !triedUrls.Contains(maybe))
                        triedUrls.Add(maybe);
                }
            }
            else
            {
                if (!triedUrls.Contains(candidatePath))
                    triedUrls.Add(candidatePath);
            }

            var extra = new List<string>();
            foreach (var u in triedUrls.ToList())
            {
                extra.AddRange(EncodePathVariations(u));
            }
            foreach (var u in extra)
                if (!triedUrls.Contains(u)) triedUrls.Add(u);

            return triedUrls.Distinct().ToList();
        }

        private List<string> EncodePathVariations(string url)
        {
            try
            {
                var uri = Uri.IsWellFormedUriString(url, UriKind.Absolute) ? new Uri(url) : new Uri("https://" + url.TrimStart('/'));

                var schemeAndHost = $"{uri.Scheme}://{uri.Host}";
                if (!uri.IsDefaultPort) schemeAndHost += $":{uri.Port}";

                var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(s => Uri.EscapeDataString(s));
                var encodedPath = string.Join('/', segments);

                var builder = $"{schemeAndHost}{(encodedPath.Length > 0 ? "/" + encodedPath : string.Empty)}";
                if (!string.IsNullOrEmpty(uri.Query)) builder += uri.Query;

                return new List<string> { builder };
            }
            catch
            {
                return new List<string>();
            }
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

            TempUser? userToCreate = null;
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


                userToCreate = new TempUser
                {
                    EmployeeCode = normalizedEmployeeCode?.ToUpperInvariant()
                                ?? throw new ArgumentException("Employee code cannot be null or empty.", nameof(normalizedEmployeeCode)),
                    UserName = candidate.CandidateName,
                    Email = candidate.EmailId,
                    DepartmentId = candidate.DepartmentId,
                    PasswordHash = hashedPassword,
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
            
            var lastTempUser= await _candidateRepo.GetTempUserByCandidateIdAsync(request.CandidateId, ct);
            bool hasTempUser = lastTempUser != null;
            if (hasTempUser)
            {
                var tempUser = lastTempUser!;
                var IsApprovedDocs=await _preofferApprovalRepo.CheckAllEmployeeDocumentPreapprovalStatusApproved(tempUser.TempUserId, tempUser.CompanyId,DocumentTypeConstants.Preoffer, ct);
                if (!IsApprovedDocs)
                {
                    AppLogger.Warn($"[UpdateCandidateOverallStatusAsync] CandidateId={candidate.CandidateId} as not all pre-offer documents are approved.");
                    string plainPassword = Guid.NewGuid().ToString().Substring(0, 8);
                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);
                    var result = await _candidateRepo.UpdateTempUserPasswordAsync(tempUser.TempUserId, hashedPassword, ct);
                    await SendTempUserEmailAsync(candidate, tempUser.EmployeeCode, tempUser.UserName, plainPassword, tempUser.CompanyId, (int)tempUser.BranchId, ct);

                    return result;
                }

            }

            var status = await _statusRepository.GetStatusByAction(StatusConstants.Approved, ct);
            int approvedStatusId = status?.StatusId ?? throw new Exception("Approved status not found in the system.");
            
           
            int APPROVED_STATUS_ID = approvedStatusId;

            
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

            string reasonText = string.IsNullOrWhiteSpace(request.Reason)
                ? "Candidate overall status updated"
                : request.Reason;

            await _auditRepo.AddAsync(
                tableName: nameof(CandidateScreening),
                recordId: candidate.CandidateId.ToString(),
                oldValue: oldData,
                newValue: newData,
                reasonText: reasonText,
                editedBy: loggedInUserId,
                ct: ct
            );

            if (request.OverallStatusId == APPROVED_STATUS_ID)
            {
                await CreateTempUserAsync(candidate, loggedInUserId, ct);
                
                var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
            _currentUser.CompanyId(),
            null,
            ModuleConstants.Interview,
            ModuleConstants.RecruitmentCandidate,
            ct
        );
                if (configs != null)
                {
                    var config = configs.FirstOrDefault();
                    if (config != null)
                    {
                        string notifTitle = config?.Title;
                        string notifMessage = config?.Description;
                        string notifAction = config?.Action ?? NotificationActions.VIEW_PROFILE;
                        var createdByUser = await _userManagementService.GetUserByIdAsync(candidate.CreatedBy, ct)
               ?? throw new KeyNotFoundException("Creator of candidate not found.");

                        try
                        {
                            await _notificationService.SendNotificationAsync(
                                createdByUser.UserId, notifTitle, notifMessage, notifAction, candidate.CandidateId.ToString(), ct);
                            AppLogger.Info($"[UpdateCandidateOverallStatusAsync] Notification sent to UserId={createdByUser.UserId} for CandidateId={candidate.CandidateId}");
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[UpdateCandidateOverallStatusAsync] Error sending notification to UserId={createdByUser.UserId} for CandidateId={candidate.CandidateId}", ex);
                        }

                    }
                }
            }

            return true;
        }

        private async Task CreateTempUserAsync(
    CandidateScreening candidate,
    int loggedInUserId,
    CancellationToken ct)
        {
            var loggedInUser = await _userRepo.GetByIdAsync(loggedInUserId, ct);
            if (loggedInUser == null)
                throw new Exception("Logged-in user not found.");

            Guid companyId = (Guid)loggedInUser.CompanyId;
            short branchId = (short)loggedInUser.BranchId;

            int nextTempUserId = await _candidateRepo.GetNextTempUserIdAsync();

            var existPrefix = await _employeePrefixRepo.GetPrefixesAsync(companyId, 7);
            if (!existPrefix.Any())
                throw new ArgumentException($"No active prefix configured for Company & Employee type");
            var prefix = existPrefix.FirstOrDefault();
            if (prefix == null)
                throw new InvalidOperationException("Prefix configuration not found. Cannot generate Employee Code.");

            string employeeCode = $"{prefix.Prefix}{nextTempUserId:D3}";

            string plainPassword = Guid.NewGuid().ToString().Substring(0, 8);
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);

            var tempUser = new TempUser
            {
                CandidateId = candidate.CandidateId,     
                EmployeeCode = employeeCode,
                UserName = candidate.CandidateName,
                Email = candidate.EmailId,
                DepartmentId = candidate.DepartmentId ?? 1,
                PasswordHash = hashedPassword,
                EmpTypeId = 7,
                CompanyId = companyId,
                BranchId = branchId,
                CreatedBy = loggedInUserId,   
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };


            await _candidateRepo.AddCandidate(tempUser, ct);

            await SendTempUserEmailAsync(candidate, employeeCode, employeeCode, plainPassword, companyId,branchId, ct);
        }
        private async Task SendTempUserEmailAsync(
    CandidateScreening candidate,
    string employeeCode,
    string loginUserName,
    string plainPassword,Guid companyId,int branchId,
    CancellationToken ct)
        {
            var emailConfig = await _currentUser.GetEmailConfigurationAsync(
                companyId,
                (short)branchId,
                ModuleConstants.TempUserCreationModule,
                ModuleConstants.TempUserCreationSubModule,
                ct);

            if (emailConfig == null)
                throw new InvalidOperationException("Email configuration for Temp User Creation not found.");

            string loginUrl = $"{_portalBaseUrl}login?tempUser=true&tempRedirectUrl=/temp/pre-joining-documents";

            string htmlBody = emailConfig.Body
                .Replace("{{UserName}}", candidate.CandidateName ?? string.Empty)
                .Replace("{{EmployeeCode}}", employeeCode)
                .Replace("{{LoginUserName}}", candidate.CandidateName ?? string.Empty)
                .Replace("{{Password}}", plainPassword)
                .Replace("{{LoginUrl}}", loginUrl)
                .Replace("{{ModuleName}}", "Employee Login Portal")
                .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString());

            try
            {
                await _emailSender.SendEmail(
                    candidate.EmailId,
                    emailConfig.Subject ?? "Your Kryptos HRMS Login Credentials",
                    htmlBody,
                    emailConfig.ToAddress,
                    emailConfig.CcAddress,
                    emailConfig.BccAddress,
                    emailConfig.FromAddress,
                    emailConfig.FromName,
                    ct);
                AppLogger.Info($"Temp user creation email sent to {candidate.EmailId}");
            }
            catch (Exception ex)
            {
                AppLogger.Error("Error sending temp user creation email", ex);
            }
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



        public async Task<bool> UpdateAsync(

       List<UpdateCandidateExperienceDto> dtoList,
       int loggedInUserId,
       CancellationToken ct = default)
        {
            bool updated = false;

            foreach (var item in dtoList)
            {
                // Fetch the specific experience for given candidate
                var entity = await _candidateRepo
                    .GetByExperienceIdAsync( item.ExperienceId, ct);

                if (entity == null)
                    continue;

                updated = true;

                // Apply updates from DTO
                entity.Experience = item.Experience ?? entity.Experience;
                entity.JobTitle = item.JobTitle ?? entity.JobTitle;
                entity.CompanyName = item.CompanyName ?? entity.CompanyName;
                entity.StartDate = item.StartDate ?? entity.StartDate;
                entity.EndDate = item.EndDate ?? entity.EndDate;
                entity.Address = item.Address ?? entity.Address;
                entity.ContactInfo = item.ContactInfo ?? entity.ContactInfo;

                entity.EditedBy = loggedInUserId;
                entity.EditedAt = DateTime.UtcNow;

                await _candidateRepo.UpdateAsync(entity, ct);
            }

            if (updated)
                await _candidateRepo.SaveChangesAsync(ct);

            return updated;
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

        public async Task<bool> UpdateCandidateIsOfferReleasedAsync(int loggedInUserId,
        int candidateId,
CancellationToken ct = default)
        {
            if (candidateId<=0)
                throw new ArgumentNullException("Please check the candidate id, may be incorrect or zero.");

            var candidate = await _candidateRepo.GetByIdAsync(candidateId, ct);
            if (candidate == null)
                throw new KeyNotFoundException($"Candidate with ID {candidateId} not found.");

            // ----- OLD DATA FOR AUDIT -----
            var oldData = new
            {
                candidate.CandidateId,
                candidate.IsOfferReleased,
                candidate.StatusId,
                candidate.EditedBy,
                candidate.EditedAt
            };

            // ----- UPDATE CANDIDATE -----
            candidate.IsOfferReleased = true;
            candidate.EditedBy = loggedInUserId;
            candidate.EditedAt = DateTime.UtcNow;

            await _candidateRepo.UpdateAsync(candidate, ct);

            // ----- NEW DATA FOR AUDIT -----
            var newData = new
            {
                candidate.CandidateId,
                candidate.IsOfferReleased,
                candidate.StatusId,
                candidate.EditedBy,
                candidate.EditedAt
            };

            string reasonText = "Candidate offer released and status updated";
    

            // ----- SAVE AUDIT -----
            var auditId=await _auditRepo.AddAsync(
                tableName: nameof(CandidateScreening),
                recordId: candidate.CandidateId.ToString(),
                oldValue: oldData,
                newValue: newData,
                reasonText: reasonText,
                editedBy: loggedInUserId,
                ct: ct
            );
            candidate.ReasonId = auditId;
            await _candidateRepo.UpdateAsync(candidate, ct);

            return true;
        }
       
    }

}

