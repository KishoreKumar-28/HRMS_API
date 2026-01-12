using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.OnboardingMangement;
using Microsoft.AspNetCore.Http;

namespace HRMS_Application.Services.OnboardingMangement
{
    /// <summary>
    /// Provides onboarding management operations for candidates, including retrieving onboarding users and updating
    /// their date of joining information.
    /// </summary>
    /// <remarks>This service acts as an application layer for onboarding-related functionality, delegating
    /// data access to an underlying repository. It is typically used by higher-level components to manage candidate
    /// onboarding workflows within a company.</remarks>
    public class OnboardingManagerService : IOnboardingManagerService
    {
        private readonly IOnboardingManagerRepository _onboardingManagerRepository;
        private readonly IUserManagementService _userManagementService;
        private readonly IPreviousEmploymentService _previousEmploymentService;
        private readonly IPreofferApprovalService _preofferApprovalService;
        private readonly IOnboardingEmailService _onboardingEmailService;
        private readonly IPersonalDataService _personalDataService;

        public OnboardingManagerService(
            IOnboardingManagerRepository onboardingManagerRepository,
            IUserManagementService userManagementService,
            IPreviousEmploymentService previousEmploymentService,
            IPreofferApprovalService preofferApprovalService,
            IOnboardingEmailService onboardingEmailService,
            IPersonalDataService personalDataService)
        {
            _onboardingManagerRepository = onboardingManagerRepository;
            _userManagementService = userManagementService;
            _previousEmploymentService = previousEmploymentService;
            _preofferApprovalService = preofferApprovalService ?? throw new ArgumentNullException(nameof(preofferApprovalService));
            _onboardingEmailService = onboardingEmailService ?? throw new ArgumentNullException(nameof(onboardingEmailService));
            _personalDataService = personalDataService ?? throw new ArgumentNullException(nameof(personalDataService));
        }

        /// <inheritdoc />
        public async Task<PagedResult<CandidateMrfDto>> GetOnboardingUsers(Guid companyId, PaginationQuery query, int? branchId = null)
        {
            var candidatesToOnboard = await _onboardingManagerRepository.GetAllCandidatesForOnboardingAsync(companyId, query, branchId);
            return candidatesToOnboard;
        }

        /// <inheritdoc />
        public async Task<PagedResult<PreofferApprovalAllUsersDto>> GetPreofferApprovalsPendingUsersAsync(Guid companyId, string type, PaginationQuery query, string? searchText = null)
        {
            type = DocumentTypeConstants.Preoffer;
            var result = await _preofferApprovalService.GetPreofferApprovalsAllUsersListAsync(companyId, type, searchText, query.PageNumber, query.PageSize, "asc");
            return result;
        }

        /// <inheritdoc />
        public async Task<PagedResult<CandidateDojDto>> GetCandidatesDoj(Guid companyId, PaginationQuery query, string? searchText = null)
        {
            return await _onboardingManagerRepository.GetCandidatesDojAsync(companyId, query, searchText);
        }

        /// <inheritdoc />
        public async Task<bool> UpdateCandidatesDojAsync(UpdateCandidateDojRequest request)
        {
            return await _onboardingManagerRepository.UpdateCandidatesDojAsync(request);
        }


        /// <inheritdoc />
        public async Task<bool> UpdateCandidateDojAsync(UpdateSingleCandidateDojRequest request)
        {
            return await _onboardingManagerRepository.UpdateCandidateDojAsync(request);
        }

        /// <inheritdoc />
        public async Task<UserInDto?> FetchCandidateDetailsForWorkforceAsync(int candidateId, Guid companyId)
        {
            return await _onboardingManagerRepository.FetchCandidateDetailsForWorkforceAsync(candidateId, companyId);
        }

        /// <inheritdoc />
        public async Task<CreateWorkforceResponse?> CreateWorkforceFromCandidateAsync(CreateWorkforceFromCandidateRequest request, int createdBy)
        {
            try
            {
                // First, get the company ID of the user creating the workforce
                var creatorUser = await _userManagementService.GetUserByIdAsync(createdBy, ct: CancellationToken.None);
                if (creatorUser == null)
                {
                    AppLogger.Warn($"Creator user not found: {createdBy}");
                    return new CreateWorkforceResponse
                    {
                        UserId = 0,
                        TempUserId = 0,
                        StatusCode = StatusCodes.Status401Unauthorized,
                        Message = $"Creator user not found: {createdBy}",
                        ExperienceRecordsSaved = 0,
                        PersonalDataSaved = false,
                        UserDetails = null
                    };
                }

                // Fetch candidate details for workforce creation
                var candidateDetails = await _onboardingManagerRepository.FetchCandidateDetailsForWorkforceAsync(
                    request.CandidateId, creatorUser.CompanyId);

                if (candidateDetails == null)
                {
                    AppLogger.Warn($"Candidate details not found for CandidateId: {request.CandidateId}");
                    return new CreateWorkforceResponse
                    {
                        UserId = 0,
                        TempUserId = 0,
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Candidate details not found for CandidateId: {request.CandidateId}",
                        ExperienceRecordsSaved = 0,
                        PersonalDataSaved = false,
                        UserDetails = null
                    };
                }

                // Verify no duplicate user creation - check if workforce already exists for this candidate
                if (candidateDetails.TempUserId.HasValue)
                {
                    var existingUser = await _userManagementService.GetUserByTempIdAsync(
                        candidateDetails.TempUserId.Value, CancellationToken.None);

                    if (existingUser != null)
                    {
                        AppLogger.Warn($"Workforce already exists for CandidateId: {request.CandidateId}, " +
                                     $"TempUserId: {candidateDetails.TempUserId.Value}, " +
                                     $"Existing UserId: {existingUser.UserId}");
                        
                        return new CreateWorkforceResponse
                        {
                            UserId = existingUser.UserId,
                            TempUserId = candidateDetails.TempUserId.Value,
                            StatusCode = StatusCodes.Status409Conflict,
                            Message = $"Workforce user already exists with ID: {existingUser.UserId}. Duplicate creation prevented.",
                            ExperienceRecordsSaved = 0,
                            PersonalDataSaved = false,
                            UserDetails = new CreatedUserDetails
                            {
                                UserId = existingUser.UserId,
                                UserName = existingUser.UserName,
                                Email = existingUser.Email,
                                CompanyId = existingUser.CompanyId,
                                JoiningDate = existingUser.JoiningDate
                            }
                        };
                    }
                }
                else
                {
                    AppLogger.Warn($"TempUserId is null for CandidateId: {request.CandidateId}. " +
                                 "Cannot verify duplicate user creation.");
                }

                // Apply any overrides provided in the request
                if (request.Overrides != null)
                {
                    ApplyWorkforceOverrides(candidateDetails, request.Overrides);
                }

                // Ensure the created by user is set for audit purposes
                candidateDetails.ReasonToEdit = request.Overrides?.ReasonToEdit ?? "Workforce created from candidate onboarding";

                // Create the user using UserManagementService
                var newUserId = await _userManagementService.CreateUserAsync(candidateDetails);

                if (newUserId <= 0)
                {
                    AppLogger.Error($"Failed to create user for CandidateId: {request.CandidateId}");
                    return new CreateWorkforceResponse
                    {
                        UserId = 0,
                        TempUserId = candidateDetails.TempUserId ?? 0,
                        StatusCode = StatusCodes.Status500InternalServerError,
                        Message = $"Failed to create user for CandidateId: {request.CandidateId}",
                        ExperienceRecordsSaved = 0,
                        PersonalDataSaved = false,
                        UserDetails = null
                    };
                }

                // Fetch and save candidate experience as previous employment
                var experiencesSaved = await SaveCandidateExperienceAsPreviousEmploymentAsync(
                    request.CandidateId, newUserId, createdBy);

                // Fetch and save candidate personal data
                var personalDataSaved = await SaveCandidatePersonalDataAsync(
                    request.CandidateId, newUserId, createdBy, creatorUser.CompanyId);

                // Update the UserInDto with the new UserId for the response
                candidateDetails.UserId = newUserId;

                AppLogger.Info($"Successfully created workforce for CandidateId: {request.CandidateId}, New UserId: {newUserId}, TempUserId: {candidateDetails.TempUserId} , Experience records saved: {experiencesSaved}, Personal data saved: {personalDataSaved}");

                return new CreateWorkforceResponse
                {
                    UserId = newUserId,
                    TempUserId = candidateDetails.TempUserId ?? 0,
                    StatusCode = StatusCodes.Status201Created,
                    Message = $"Workforce user created successfully with ID: {newUserId}",
                    ExperienceRecordsSaved = experiencesSaved,
                    PersonalDataSaved = personalDataSaved,
                    UserDetails = new CreatedUserDetails
                    {
                        UserId = newUserId,
                        UserName = candidateDetails.UserName,
                        Email = candidateDetails.Email,
                        CompanyId = candidateDetails.CompanyId,
                        JoiningDate = candidateDetails.JoiningDate
                    }
                };
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error creating workforce for CandidateId: {request.CandidateId}. Error: {ex.Message}");
                return new CreateWorkforceResponse
                {
                    UserId = 0,
                    TempUserId = 0,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error creating workforce: {ex.Message}",
                    ExperienceRecordsSaved = 0,
                    PersonalDataSaved = false,
                    UserDetails = null
                };
            }
        }

        /// <summary>
        /// Applies workforce overrides to the candidate details.
        /// </summary>
        /// <param name="userDetails">The candidate details to modify.</param>
        /// <param name="overrides">The overrides to apply.</param>
        private static void ApplyWorkforceOverrides(UserInDto userDetails, WorkforceOverrides overrides)
        {
            if (!string.IsNullOrWhiteSpace(overrides.UserName))
                userDetails.UserName = overrides.UserName;

            if (!string.IsNullOrWhiteSpace(overrides.Email))
                userDetails.Email = overrides.Email;

            if (overrides.ReportingTo.HasValue)
                userDetails.ReportingTo = overrides.ReportingTo.Value;

            if (overrides.ShiftId.HasValue)
                userDetails.ShiftId = overrides.ShiftId.Value;

            if (overrides.TeamId.HasValue)
                userDetails.TeamId = overrides.TeamId.Value;

            if (overrides.BranchId.HasValue)
                userDetails.BranchId = overrides.BranchId.Value;

            if (overrides.DepartmentId.HasValue)
                userDetails.DepartmentId = overrides.DepartmentId.Value;

            if (overrides.RoleId.HasValue)
                userDetails.RoleId = overrides.RoleId.Value;

            if (overrides.GradeId.HasValue)
                userDetails.GradeId = overrides.GradeId.Value;

            if (!string.IsNullOrWhiteSpace(overrides.ReasonToEdit))
                userDetails.ReasonToEdit = overrides.ReasonToEdit;
        }

        /// <summary>
        /// Fetches candidate experience records and saves them as previous employment for the new user.
        /// </summary>
        /// <param name="candidateId">The candidate ID to fetch experience for.</param>
        /// <param name="newUserId">The newly created user ID.</param>
        /// <param name="createdBy">The user ID who is creating the records.</param>
        /// <returns>Number of experience records successfully saved.</returns>
        private async Task<int> SaveCandidateExperienceAsPreviousEmploymentAsync(int candidateId, int newUserId, int createdBy)
        {
            try
            {
                // Fetch candidate experience records
                var candidateExperiences = await _onboardingManagerRepository.GetCandidateExperienceAsync(candidateId);

                if (!candidateExperiences.Any())
                {
                    AppLogger.Info($"No experience records found for CandidateId: {candidateId}");
                    return 0;
                }

                int savedCount = 0;

                // Convert and save each experience record
                foreach (var experience in candidateExperiences)
                {
                    try
                    {
                        // Validate required fields - StartDate must be present for valid previous employment
                        if (!experience.StartDate.HasValue)
                        {
                            AppLogger.Warn($"Skipping experience record for CandidateId: {candidateId}, Company: {experience.CompanyName} - StartDate is null");
                            continue;
                        }

                        // Convert DateOnly to DateTime with UTC kind for DB compatibility
                        var fromDate = DateTime.SpecifyKind(
                            experience.StartDate.Value.ToDateTime(TimeOnly.MinValue),
                            DateTimeKind.Utc);

                        DateTime? toDate = experience.EndDate.HasValue
                            ? DateTime.SpecifyKind(
                                experience.EndDate.Value.ToDateTime(TimeOnly.MinValue),
                                DateTimeKind.Utc)
                            : null;

                        var previousEmploymentDto = new PreviousEmploymentInDto
                        {
                            UserId = newUserId,
                            CompanyName = !string.IsNullOrWhiteSpace(experience.CompanyName) 
                                ? experience.CompanyName 
                                : "Not Specified",
                            FromDate = fromDate,
                            ToDate = toDate,
                            RoleId = null,
                            DesignationId = null,
                            Salary = null, // Not available in CandidateExperience
                            FunctionalArea = experience.Experience, // Using Experience field as functional area
                            Location = experience.Address,
                            Others = $"Job Title: {experience.JobTitle ?? "N/A"}" +
                                   (string.IsNullOrWhiteSpace(experience.ContactInfo) ? "" : $", Contact: {experience.ContactInfo}")
                        };

                        var result = await _previousEmploymentService.CreatePreviousEmploymentAsync(
                            previousEmploymentDto, createdBy, CancellationToken.None);

                        if (result)
                        {
                            savedCount++;
                            AppLogger.Info($"Successfully saved experience record for CandidateId: {candidateId}, Company: {experience.CompanyName}");
                        }
                        else
                        {
                            AppLogger.Warn($"Failed to save experience record for CandidateId: {candidateId}, Company: {experience.CompanyName}");
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log inner exception for better debugging
                        var innerMessage = ex.InnerException?.Message ?? "No inner exception";
                        AppLogger.Error($"Error saving individual experience record for CandidateId: {candidateId}, Company: {experience.CompanyName}. Error: {ex.Message}. Inner Exception: {innerMessage}");
                    }
                }

                AppLogger.Info($"Saved {savedCount} out of {candidateExperiences.Count} experience records for CandidateId: {candidateId}");
                return savedCount;
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? "No inner exception";
                AppLogger.Error($"Error saving candidate experience as previous employment for CandidateId: {candidateId}. Error: {ex.Message}. Inner Exception: {innerMessage}");
                return 0;
            }
        }

        /// <summary>
        /// Fetches candidate personal data and saves it for the new user.
        /// </summary>
        /// <param name="candidateId">The candidate ID to fetch personal data for.</param>
        /// <param name="newUserId">The newly created user ID.</param>
        /// <param name="createdBy">The user ID who is creating the workforce.</param>
        /// <param name="companyId">The company ID.</param>
        /// <returns>True if personal data was successfully saved, false otherwise.</returns>
        private async Task<bool> SaveCandidatePersonalDataAsync(int candidateId, int newUserId, int createdBy, Guid companyId)
        {
            try
            {
                // Fetch candidate personal data
                var personalData = await _onboardingManagerRepository.GetCandidatePersonalDataAsync(candidateId);

                if (personalData == null)
                {
                    AppLogger.Warn($"No personal data found for CandidateId: {candidateId}");
                    return false;
                }

                // Set the new user ID
                personalData.UserId = newUserId;

                // Save personal data using the overload that accepts createdBy and companyId parameters
                // This avoids dependency on CurrentUserAccessor which requires HTTP context
                var result = await _personalDataService.CreatePersonalDataAsync(
                    personalData, createdBy, companyId, CancellationToken.None);

                if (result)
                {
                    AppLogger.Info($"Successfully saved personal data for CandidateId: {candidateId}, UserId: {newUserId}");
                }
                else
                {
                    AppLogger.Warn($"Failed to save personal data for CandidateId: {candidateId}, UserId: {newUserId}");
                }

                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error saving candidate personal data for CandidateId: {candidateId}. Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendReminderToPendingDocsCandidatesAsync(SendReminderToPendingDocsCandidatesRequest request, Guid companyId)
        {
            if (request == null || request.CandidateId <= 0)
                return false;

            try
            {
                // Get candidate preoffer approval details
                var type = DocumentTypeConstants.Preoffer;
                var candidateDetails = await _preofferApprovalService.GetPreofferApprovalsAllUsersListAsync(companyId, type, null, 1, int.MaxValue, "asc");
                
                var candidate = candidateDetails.Items.FirstOrDefault(c => c.UserId == request.CandidateId);
                if (candidate == null)
                {
                    AppLogger.Warn($"Candidate with userId {request.CandidateId} not found in preoffer approvals.");
                    return false;
                }

                await _onboardingEmailService.SendPendingDocsReminder(candidate);
                AppLogger.Info($"Successfully sent pending docs reminder to userId {request.CandidateId}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error sending pending docs reminder to userId {request.CandidateId}: {ex.Message}", ex);
                return false;
            }
        }

        /// <inheritdoc />
        public async Task<PagedResult<AppointmentStatusDto>> GetAppointmentStatusAsync(Guid companyId, PaginationQuery query, string? searchText = null)
        {
            return await _onboardingManagerRepository.GetAppointmentStatusAsync(companyId, query, searchText);
        }
    }
}
