using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.OnboardingMangement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.OnboardingManagement
{
    /// <summary>
    /// Provides data access and management operations for onboarding candidates, including retrieval and update
    /// functionalities, within the HRMS system.
    /// </summary>
    /// <remarks>This repository implements onboarding-related methods for candidates, such as fetching paged
    /// candidate lists for onboarding and updating their date of joining. It is intended to be used by services or
    /// controllers that require onboarding data operations. All methods are asynchronous and interact with the
    /// underlying HRMS database context.</remarks>
    public class OnboardingManagerRepository : IOnboardingManagerRepository
    {
        private readonly HRMSDbContext _context;

        public OnboardingManagerRepository(HRMSDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<PagedResult<CandidateMrfDto>> GetAllCandidatesForOnboardingAsync(Guid companyId, PaginationQuery query, int? branchId = null)
        {
            try
            {
                // Get the "Accepted" status ID from the Status table
                var acceptedStatus = await _context.Statuses
                    .Where(s => s.StatusAction == StatusConstants.Accepted)
                    .Select(s => s.StatusId)
                    .FirstOrDefaultAsync();

                if (acceptedStatus == 0)
                {
                    AppLogger.Warn("Accepted status not found in Status table");
                    return new PagedResult<CandidateMrfDto>
                    {
                        Items = new List<CandidateMrfDto>(),
                        TotalCount = 0,
                        PageNo = query.PageNumber,
                        PageSize = query.PageSize
                    };
                }

                // Get all PreOfferEmployeeDetails with accepted post-offers for the company and branch
                var preofferQuery = _context.PreofferEmployeeDetails
                    .Include(ped => ped.TempUser)
                        .ThenInclude(tu => tu.Candidate)
                            .ThenInclude(c => c.Mrf)
                    .Where(ped => ped.PreofferStatusId == acceptedStatus && ped.IsActive == true);

                // Apply branchId filter if provided
                if (branchId.HasValue)
                {
                    preofferQuery = preofferQuery.Where(ped => ped.TempUser.BranchId == branchId.Value);
                }

                var preofferList = await preofferQuery
                    .Select(ped => new
                    {
                        PreofferDetail = ped,
                        CandidateId = ped.TempUser.CandidateId,
                        CandidateName = ped.TempUser.Candidate.CandidateName,
                        MrfId = ped.TempUser.Candidate.Mrfid,
                        MrfNumber = ped.TempUser.Candidate.Mrf != null ? ped.TempUser.Candidate.Mrf.MrfNumber : "N/A",
                        Position = ped.TempUser.Candidate.Mrf != null ? ped.TempUser.Candidate.Mrf.PositionName : "N/A",
                        HubLocation = ped.TempUser.Candidate.Mrf != null ? ped.TempUser.Candidate.Mrf.Location : "N/A",
                        TempUserId = ped.TempUserId
                    })
                    .ToListAsync();

                // Get permanent user records for these temp users (including employee code in single query)
                var tempUserIds = preofferList.Select(p => p.TempUserId).Distinct().ToList();
                var permanentUsers = await _context.Users
                    .Where(u => tempUserIds.Contains(u.TempUserId ?? 0) && u.IsActive == true)
                    .Select(u => new
                    {
                        u.TempUserId,
                        u.UserId,
                        u.CreatedAt,
                        u.CreatedBy,
                        u.EmployeeCode
                    })
                    .ToListAsync();

                var candidateMrfList = preofferList.Select(p =>
                {
                    var permanentUser = permanentUsers.FirstOrDefault(pu => pu.TempUserId == p.TempUserId);
                    return new CandidateMrfDto
                    {
                        MrfId = p.MrfId.ToString(),
                        MrfNumber = p.MrfNumber,
                        Position = p.Position,
                        HubLocation = p.HubLocation,
                        CandidateId = p.CandidateId.ToString(),
                        CandidateName = p.CandidateName,
                        IsWorkforceCreated = permanentUser != null,
                        WorkforceId = permanentUser?.UserId,
                        WorkforceCreatedAt = permanentUser?.CreatedAt,
                        WorkforceCreatedBy = permanentUser?.CreatedBy,
                        WorkforceEmployeeCode = permanentUser?.EmployeeCode,
                        CreatedAt = p.PreofferDetail.CreatedAt
                    };
                })
                .OrderByDescending(c => c.CreatedAt) // Order by most recent first
                .ToList();

                var totalCount = candidateMrfList.Count;
                var pagedList = candidateMrfList
                    .Skip((query.PageNumber - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .ToList();

                var branchFilter = branchId.HasValue ? $" with BranchId: {branchId.Value}" : string.Empty;
                AppLogger.Info($"Retrieved {totalCount} candidates for onboarding{branchFilter}. Page {query.PageNumber} of {(totalCount + query.PageSize - 1) / query.PageSize}");

                return new PagedResult<CandidateMrfDto>
                {
                    Items = pagedList,
                    TotalCount = totalCount,
                    PageNo = query.PageNumber,
                    PageSize = query.PageSize
                };
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error retrieving candidates for onboarding for CompanyId: {companyId}. Error: {ex.Message}");
                return new PagedResult<CandidateMrfDto>
                {
                    Items = new List<CandidateMrfDto>(),
                    TotalCount = 0,
                    PageNo = query.PageNumber,
                    PageSize = query.PageSize
                };
            }
        }

        /// <inheritdoc/>
        public async Task<PagedResult<CandidateDojDto>> GetCandidatesDojAsync(Guid companyId, PaginationQuery query, string? searchText = null)
        {
            var candidatesQuery = _context.TempUsers
                .Include(tu => tu.Candidate)
                    .ThenInclude(cs => cs.Mrf)
                .Include(tu => tu.PreofferEmployeeDetails)
                    .ThenInclude(ped => ped.Grade)
                .Include(tu => tu.Department)
                .Include(tu => tu.Branch)
                .Include(tu => tu.EmpType)
                .Include(tu => tu.Role)
                .Where(tu => tu.CompanyId == companyId && tu.IsActive);

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lowerSearchText = searchText.ToLower();
                candidatesQuery = candidatesQuery.Where(tu =>
                    (tu.Candidate.CandidateName != null && tu.Candidate.CandidateName.ToLower().Contains(lowerSearchText)) ||
                    (tu.EmployeeCode != null && tu.EmployeeCode.ToLower().Contains(lowerSearchText)) ||
                    (tu.Email != null && tu.Email.ToLower().Contains(lowerSearchText)) ||
                    (tu.Candidate.Mrf != null && tu.Candidate.Mrf.PositionName != null && tu.Candidate.Mrf.PositionName.ToLower().Contains(lowerSearchText)) ||
                    (tu.Candidate.ContactNumber != null && tu.Candidate.ContactNumber.Contains(searchText)) ||
                    (tu.Department != null && tu.Department.DepartmentName != null && tu.Department.DepartmentName.ToLower().Contains(lowerSearchText)) ||
                    (tu.Branch != null && tu.Branch.BranchName != null && tu.Branch.BranchName.ToLower().Contains(lowerSearchText)) ||
                    (tu.EmpType != null && tu.EmpType.EmpTypeName != null && tu.EmpType.EmpTypeName.ToLower().Contains(lowerSearchText)) ||
                    (tu.Candidate.HighestQualification != null && tu.Candidate.HighestQualification.ToLower().Contains(lowerSearchText)) ||
                    (tu.Candidate.Specialization != null && tu.Candidate.Specialization.ToLower().Contains(lowerSearchText)) ||
                    (tu.Candidate.Institution != null && tu.Candidate.Institution.ToLower().Contains(lowerSearchText)) ||
                    (tu.Candidate.Location != null && tu.Candidate.Location.ToLower().Contains(lowerSearchText)) ||
                    (tu.Role != null && tu.Role.RoleName != null && tu.Role.RoleName.ToLower().Contains(lowerSearchText))
                );
            }

            var candidatesWithDoj = await candidatesQuery
                .Select(tu => new CandidateDojDto
                {
                    CandidateId = tu.CandidateId.ToString(),
                    Name = tu.Candidate.CandidateName ?? "Unknown",
                    Designation = tu.Candidate.Mrf != null ? tu.Candidate.Mrf.PositionName : "N/A",
                    OfferStatus = tu.Candidate.IsOfferReleased == true ? StatusConstants.Accepted : StatusConstants.Pending,
                    UpdateDOJ = tu.JoiningDate
                })
                .ToListAsync();

            var totalCount = candidatesWithDoj.Count;
            var pagedList = candidatesWithDoj
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            return new PagedResult<CandidateDojDto>
            {
                Items = pagedList,
                TotalCount = totalCount,
                PageNo = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateCandidatesDojAsync(UpdateCandidateDojRequest request)
        {
            if (request == null)
            {
                AppLogger.Warn("UpdateCandidatesDojAsync: Request is null");
                return false;
            }

            if (request.CandidateIds == null || request.CandidateIds.Count == 0)
            {
                AppLogger.Warn("UpdateCandidatesDojAsync: No candidate IDs provided");
                return false;
            }

            int totalUpdatedCount = 0;
            var failedUpdates = new List<int>();

            foreach (var candidateId in request.CandidateIds)
            {
                try
                {
                    // Find TempUsers for this candidate (consistent with GetCandidatesDojAsync)
                    var tempUsers = await _context.TempUsers
                        .Include(tu => tu.Candidate)
                        .Include(tu => tu.PreofferEmployeeDetails)
                        .Where(tu => tu.CandidateId == candidateId && tu.IsActive)
                        .ToListAsync();

                    if (!tempUsers.Any())
                    {
                        AppLogger.Warn($"No active temp users found for CandidateId: {candidateId}");
                        failedUpdates.Add(candidateId);
                        continue;
                    }

                    int candidateUpdatedCount = 0;
                    foreach (var tempUser in tempUsers)
                    {
                        // Check if offer is already released - prevent updates for released offers
                        if (tempUser.Candidate?.IsOfferReleased == true)
                        {
                            AppLogger.Warn($"Offer already released for CandidateId: {candidateId}. Skipping update.");
                            failedUpdates.Add(candidateId);
                            continue;
                        }

                        // Update TempUser.JoiningDate (DateOnly to DateOnly)
                        tempUser.JoiningDate = request.DateOfJoining;

                        // Update related PreofferEmployeeDetails
                        foreach (var ped in tempUser.PreofferEmployeeDetails)
                        {
                            ped.Doj = DateTime.SpecifyKind(request.DateOfJoining.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
                            candidateUpdatedCount++;
                        }
                    }

                    totalUpdatedCount += candidateUpdatedCount;
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"Error updating DOJ for CandidateId: {candidateId}. Error: {ex.Message}");
                    failedUpdates.Add(candidateId);
                }
            }

            if (totalUpdatedCount == 0)
            {
                AppLogger.Warn($"No records were updated. Failed candidates: [{string.Join(", ", failedUpdates)}]");
                return false;
            }

            try
            {
                await _context.SaveChangesAsync();

                if (failedUpdates.Any())
                {
                    AppLogger.Warn($"Updated DOJ for {totalUpdatedCount} records. Failed candidates: [{string.Join(", ", failedUpdates)}]");
                }
                else
                {
                    AppLogger.Info($"Successfully updated DOJ for all {request.CandidateIds.Count} candidates. Total records updated: {totalUpdatedCount}");
                }

                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error saving changes for DOJ update: {ex.Message}");
                return false;
            }
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateCandidateDojAsync(UpdateSingleCandidateDojRequest request)
        {
            if (request == null)
            {
                AppLogger.Warn("UpdateCandidateDojAsync: Request is null");
                return false;
            }

            // Convert single candidate request to multiple candidates request
            var multiRequest = new UpdateCandidateDojRequest
            {
                CandidateIds = new List<int> { request.CandidateId },
                DateOfJoining = request.DateOfJoining
            };

            return await UpdateCandidatesDojAsync(multiRequest);
        }

        /// <inheritdoc/>
        public async Task<UserInDto?> FetchCandidateDetailsForWorkforceAsync(int candidateId, Guid companyId)
        {
            try
            {
                // Get the TempUser with all related data needed for UserInDto
                var tempUser = await _context.TempUsers
                    .Include(tu => tu.Candidate)
                        .ThenInclude(cs => cs.Mrf)
                            .ThenInclude(mrf => mrf.Designation)
                    .Include(tu => tu.Candidate)
                        .ThenInclude(cs => cs.Mrf)
                            .ThenInclude(mrf => mrf.Team)
                    .Include(tu => tu.Candidate)
                        .ThenInclude(cs => cs.Mrf)
                            .ThenInclude(mrf => mrf.ReportingManager)
                    .Include(tu => tu.PreofferEmployeeDetails)
                        .ThenInclude(ped => ped.Grade)
                    .Include(tu => tu.Branch)
                    .Include(tu => tu.Department)
                    .Include(tu => tu.EmpType)
                    .Include(tu => tu.Role)
                    .Where(tu => tu.CandidateId == candidateId
                              && tu.CompanyId == companyId
                              && tu.IsActive)
                    .FirstOrDefaultAsync();

                if (tempUser == null)
                {
                    AppLogger.Warn($"TempUser not found for CandidateId: {candidateId}, CompanyId: {companyId}");
                    return null;
                }

                // Get the latest preoffer employee detail
                var preofferDetail = tempUser.PreofferEmployeeDetails
                    .Where(ped => ped.IsActive == true)
                    .OrderByDescending(ped => ped.CreatedAt)
                    .FirstOrDefault();

                if (preofferDetail == null)
                {
                    AppLogger.Warn($"No active PreofferEmployeeDetail found for TempUserId: {tempUser.TempUserId}");
                    return null;
                }

                // Get default shift (assuming first active shift as default)
                var defaultShift = await _context.Shifts
                    .Where(s => s.IsActive && s.CompanyId == companyId)
                    .Select(s => s.ShiftId)
                    .FirstOrDefaultAsync();


                // With MRF Id by Candidate ID get MRF Reporting to, Designation, Team etc.
                var candidateScreening = await _context.CandidateScreenings
                    .Include(cs => cs.Mrf)
                    .ThenInclude(mrf => mrf.Designation)
                    .Include(cs => cs.Mrf)
                    .ThenInclude(mrf => mrf.Team)
                    .Include(cs => cs.Mrf)
                    .ThenInclude(mrf => mrf.ReportingManager)
                    .Where(cs => cs.CandidateId == candidateId && cs.CompanyId == companyId)
                    .FirstOrDefaultAsync();


                // Get Basic User Role ID
                var defaultbasicUserRoleId = await _context.Roles.Where(r => r.RoleName == "Basic User" && Guid.Equals(r.CompanyId, companyId) && r.IsActive).Select(r => r.RoleId).FirstOrDefaultAsync();
                var defaultBranchId = candidateScreening.BranchId ?? 0;
                var defaultDepartmentId = candidateScreening.DepartmentId ?? 0;
                var defaultEmpTypeId = candidateScreening.Mrf.EmploymentTypeId ?? 0;
                var defaultDesignationId = candidateScreening.Mrf.DesignationId ?? 0;
                var defaultTeamId = candidateScreening.Mrf.TeamId ?? 0;
                var defaultReportingToId = candidateScreening.Mrf.ReportingManagerId ?? 0;
                var defaultShiftId = defaultShift > 0 ? defaultShift : (short)1;

                // Map to UserInDto
                var userInDto = new UserInDto
                {
                    UserId = 0, // New user, so ID is 0
                    UserName = tempUser.UserName,
                    Email = tempUser.Email,
                    PersonalEmail = tempUser.Candidate?.EmailId ?? string.Empty,
                    CompanyId = tempUser.CompanyId,
                    RoleId = defaultbasicUserRoleId, // Default to employee role if not specified
                    BranchId = defaultBranchId,
                    DepartmentId = defaultDepartmentId,
                    TeamId = defaultTeamId, // From MRF or default
                    DesignationId = defaultDesignationId, // From MRF
                    ReportingTo = defaultReportingToId, // From MRF
                    ShiftId = defaultShiftId, // First active shift or default
                    IsActive = true,
                    ReasonToEdit = null,
                    IsProbation = tempUser.IsProbation,
                    IsConfirmed = tempUser.IsConfirmed,
                    ConfirmedDate = null,
                    RelievedDate = null,
                    ProbationMonths = preofferDetail.ProbationPeriod,
                    JoiningDate = DateOnly.FromDateTime(preofferDetail.Doj),
                    EmpTypeId = tempUser.EmpTypeId ?? preofferDetail.EmpTypId,
                    Gender = tempUser.Gender ?? tempUser.Candidate?.Gender,
                    GradeId = preofferDetail.GradeId,
                    GradeCode = preofferDetail.Grade?.GradeCode,
                    GradeName = preofferDetail.Grade?.GradeName,
                    TempUserId = tempUser.TempUserId
                };

                AppLogger.Info($"Successfully fetched candidate details for CandidateId: {candidateId}");
                return userInDto;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error fetching candidate details for CandidateId: {candidateId}. Error: {ex.Message}");
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<bool> MarkCandidateAsOnboardedAsync(int candidateId, int newUserId, int createdBy)
        {
            try
            {
                // Update TempUser status to indicate successful onboarding
                var tempUser = await _context.TempUsers
                    .Include(tu => tu.Candidate)
                    .Where(tu => tu.CandidateId == candidateId && tu.IsActive)
                    .FirstOrDefaultAsync();

                if (tempUser == null)
                {
                    AppLogger.Warn($"TempUser not found for CandidateId: {candidateId}");
                    return false;
                }

                // Update TempUser to mark as onboarded
                tempUser.EditedBy = createdBy;
                tempUser.EditedAt = DateTime.UtcNow;
                // You might want to add an "IsOnboarded" field to TempUser entity in the future

                // Update CandidateScreening status if needed
                if (tempUser.Candidate != null)
                {
                    tempUser.Candidate.EditedBy = createdBy;
                    tempUser.Candidate.EditedAt = DateTime.UtcNow;
                    // You might want to update a status to indicate successful onboarding
                }

                await _context.SaveChangesAsync();
                AppLogger.Info($"Successfully marked candidate {candidateId} as onboarded with new UserId: {newUserId}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error marking candidate {candidateId} as onboarded: {ex.Message}");
                return false;
            }
        }

        /// <inheritdoc/>
        public async Task<List<CandidateExperience>> GetCandidateExperienceAsync(int candidateId)
        {
            try
            {
                var candidateExperiences = await _context.CandidateExperiences
                    .Where(ce => ce.CandidateId == candidateId && ce.IsActive)
                    .OrderBy(ce => ce.StartDate)
                    .ToListAsync();

                AppLogger.Info($"Retrieved {candidateExperiences.Count} experience records for CandidateId: {candidateId}");
                return candidateExperiences;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error retrieving candidate experience for CandidateId: {candidateId}. Error: {ex.Message}");
                return new List<CandidateExperience>();
            }
        }

        /// <inheritdoc/>
        public async Task<PersonalDatumInDto?> GetCandidatePersonalDataAsync(int candidateId)
        {
            try
            {
                var candidate = await _context.CandidateScreenings
                    .Include(cs => cs.TempUsers)
                    .Where(cs => cs.CandidateId == candidateId && cs.IsActive)
                    .FirstOrDefaultAsync();

                if (candidate == null)
                {
                    AppLogger.Warn($"Candidate not found for CandidateId: {candidateId}");
                    return null;
                }

                var tempUser = candidate.TempUsers
                    .Where(tu => tu.IsActive)
                    .OrderByDescending(tu => tu.CreatedAt)
                    .FirstOrDefault();

                var personalData = new PersonalDatumInDto
                {
                    PersonalId = 0, // New record
                    UserId = 0, // Will be set after user creation
                    Name = candidate.CandidateName,
                    ShortName = null, // Not available in candidate data
                    Dob = candidate.Dob.ToDateTime(TimeOnly.MinValue),
                    OfficialEmail = tempUser?.Email ?? string.Empty,
                    PersonalEmail = candidate.EmailId,
                    CountryOfBirth = candidate.Nationality,
                    DomicileState = candidate.Domicile,
                    PlaceOfBirth = candidate.PlaceOfBirth,
                    HighQualification = candidate.HighestQualification,
                    IsSpeciallyAbled = candidate.IsSpeciallyAbled,
                    Religion = candidate.Religion,
                    ContactNumber = candidate.ContactNumber,
                    AlternateContactNumber = candidate.AlternateContactNumber,
                    EmergencyContactName = candidate.EmergencyContactPersonName,
                    EmergencyContactNumber = candidate.EmergencyContactNumber,
                    ReasonToEdit = "Personal data migrated from candidate onboarding",
                    IsActive = true
                };

                AppLogger.Info($"Successfully fetched candidate personal data for CandidateId: {candidateId}");
                return personalData;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error fetching candidate personal data for CandidateId: {candidateId}. Error: {ex.Message}");
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<PagedResult<AppointmentStatusDto>> GetAppointmentStatusAsync(Guid companyId, PaginationQuery query, string? searchText = null)
        {
            try
            {
                var candidatesQuery = _context.CandidateScreenings
                    .Include(cs => cs.Mrf)
                    .Include(cs => cs.Interviews)
                        .ThenInclude(i => i.Status)
                    .Include(cs => cs.OverallStatus)
                    .Include(cs => cs.TempUsers)
                        .ThenInclude(tu => tu.PreofferEmployeeDetails)
                    .Where(cs => cs.CompanyId == companyId && cs.IsActive);

                // Apply search filter if provided
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    var lowerSearchText = searchText.ToLower();
                    candidatesQuery = candidatesQuery.Where(cs =>
                        (cs.CandidateName != null && cs.CandidateName.ToLower().Contains(lowerSearchText)) ||
                        (cs.Mrf != null && cs.Mrf.PositionName != null && cs.Mrf.PositionName.ToLower().Contains(lowerSearchText)) ||
                        (cs.EmailId != null && cs.EmailId.ToLower().Contains(lowerSearchText)) ||
                        (cs.ContactNumber != null && cs.ContactNumber.Contains(searchText)) ||
                        cs.Mrfid.ToString().Contains(searchText) ||
                        cs.CandidateId.ToString().Contains(searchText)
                    );
                }

                var totalCount = await candidatesQuery.CountAsync();

                var candidates = await candidatesQuery
                    .OrderByDescending(cs => cs.CreatedAt)
                    .Skip((query.PageNumber - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .Select(cs => new
                    {
                        cs.CandidateId,
                        cs.Mrfid,
                        Position = cs.Mrf != null ? cs.Mrf.PositionName : "N/A",
                        cs.CandidateName,
                        cs.Gender,
                        cs.EmailId,
                        cs.ContactNumber,
                        cs.ResumeUrl,
                        cs.CreatedAt,
                        cs.EditedAt,
                        OverallStatus = cs.OverallStatus != null ? cs.OverallStatus.StatusAction : "N/A",
                        TempUserId = cs.TempUsers
                            .Where(tu => tu.IsActive)
                            .Select(tu => (int?)tu.TempUserId)
                            .FirstOrDefault(),
                        PostOfferUrl = cs.TempUsers
                            .Where(tu => tu.IsActive)
                            .SelectMany(tu => tu.PreofferEmployeeDetails)
                            .Where(ped => ped.IsActive == true)
                            .OrderByDescending(ped => ped.CreatedAt)
                            .Select(ped => ped.PostOfferUrl)
                            .FirstOrDefault(),
                        Interviews = cs.Interviews.Where(i => i.IsActive).Select(i => new
                        {
                            i.Feedback,
                            i.IsInterviewComplete,
                            StatusAction = i.Status != null ? i.Status.StatusAction : StatusConstants.Pending
                        }).ToList()
                    })
                    .ToListAsync();

                var appointmentStatusList = candidates.Select(cs => new AppointmentStatusDto
                {
                    MrfId = cs.Mrfid,
                    Position = cs.Position,
                    CandidateId = cs.CandidateId,
                    TempUserId = cs.TempUserId,
                    Name = cs.CandidateName ?? "Unknown",
                    Gender = cs.Gender ?? "N/A",
                    ProfileView = cs.ResumeUrl != null ? "Available" : "Not Available",
                    HiringManagerStatus = cs.Interviews.Any(i => i.IsInterviewComplete == true)
                        ? "Completed"
                        : cs.Interviews.Any()
                            ? "In Progress"
                            : "Not Scheduled",
                    Feedback = cs.Interviews.Any()
                        ? string.Join("; ", cs.Interviews
                            .Where(i => !string.IsNullOrEmpty(i.Feedback))
                            .Select(i => i.Feedback))
                        : "No feedback available",
                    AppointmentStatus = cs.OverallStatus,
                    Email = cs.EmailId ?? "N/A",
                    ContactNumber = cs.ContactNumber ?? "N/A",
                    ResumeUrl = cs.ResumeUrl,
                    CreatedAt = cs.CreatedAt,
                    EditedAt = cs.EditedAt,
                    PostOfferUrl = cs.PostOfferUrl
                }).ToList();

                return new PagedResult<AppointmentStatusDto>
                {
                    Items = appointmentStatusList,
                    TotalCount = totalCount,
                    PageNo = query.PageNumber,
                    PageSize = query.PageSize
                };
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error retrieving appointment status for CompanyId: {companyId}. Error: {ex.Message}");
                return new PagedResult<AppointmentStatusDto>
                {
                    Items = new List<AppointmentStatusDto>(),
                    TotalCount = 0,
                    PageNo = query.PageNumber,
                    PageSize = query.PageSize
                };
            }
        }
    }
}