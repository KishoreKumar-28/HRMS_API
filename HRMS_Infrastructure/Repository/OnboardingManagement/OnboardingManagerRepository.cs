using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserOnboarding;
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
        public async Task<PagedResult<CandidateMrfDto>> GetAllCandidatesForOnboardingAsync(Guid companyId, PaginationQuery query)
        {
            var approvedPreofferApprovals = await _context.PreofferApprovals
                .Include(pa => pa.Status)
                .Include(pa => pa.PreofferEmpDoc)
                    .ThenInclude(doc => doc.User)
                .Where(pa => pa.Status.StatusAction == StatusConstants.Approved
                    && pa.PreofferEmpDoc.User.CompanyId == companyId)
                .ToListAsync();

            var candidateMrfList = new List<CandidateMrfDto>();

            foreach (var approval in approvedPreofferApprovals)
            {
                var tempUser = approval.PreofferEmpDoc.User;
                if (tempUser == null || tempUser.CompanyId != companyId) continue;

                var candidateId = tempUser.CandidateId;
                var candidateScreening = await _context.CandidateScreenings
                    .Include(cs => cs.Mrf)
                    .FirstOrDefaultAsync(cs => cs.CandidateId == candidateId && cs.CompanyId == companyId);

                if (candidateScreening == null) continue;

                var mrf = candidateScreening.Mrf;
                if (mrf == null || mrf.CompanyId != companyId) continue;

                candidateMrfList.Add(new CandidateMrfDto
                {
                    MrfId = mrf.Mrfid.ToString(),
                    Position = mrf.PositionName,
                    HubLocation = mrf.Location,
                    CandidateId = candidateScreening.CandidateId.ToString(),
                    CandidateName = candidateScreening.CandidateName
                });
            }

            var totalCount = candidateMrfList.Count;
            var pagedList = candidateMrfList
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            return new PagedResult<CandidateMrfDto>
            {
                Items = pagedList,
                TotalCount = totalCount,
                PageNo = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<PagedResult<CandidateDojDto>> GetCandidatesDojAsync(Guid companyId, PaginationQuery query)
        {
            var candidatesWithDoj = await _context.TempUsers
                .Include(tu => tu.Candidate)
                    .ThenInclude(cs => cs.Mrf)
                .Include(tu => tu.PreofferEmployeeDetails)
                .Where(tu => tu.CompanyId == companyId && tu.IsActive)
                .Select(tu => new CandidateDojDto
                {
                    CandidateId = tu.CandidateId.ToString(),
                    Name = tu.Candidate.CandidateName ?? "Unknown",
                    Designation = tu.Candidate.Mrf != null ? tu.Candidate.Mrf.PositionName : "N/A",
                    OfferStatus = tu.Candidate.IsOfferReleased == true ? "Accepted" : "Pending",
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
            var failedUpdates = new List<long>();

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
                            ped.Doj = request.DateOfJoining.ToDateTime(TimeOnly.MinValue);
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
                CandidateIds = new List<long> { request.CandidateId },
                DateOfJoining = request.DateOfJoining
            };

            return await UpdateCandidatesDojAsync(multiRequest);
        }
    }
}