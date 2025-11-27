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

            var candidateId = request.CandidateId;
            var candidate = await _context.CandidateScreenings
                .Include(cs => cs.TempUsers)
                .FirstOrDefaultAsync(cs => cs.CandidateId == candidateId);

            if (candidate == null)
            {
                AppLogger.Warn($"Candidate not found for CandidateId: {candidateId}");
                return false;
            }

            int updatedCount = 0;
            if (candidate.IsOfferReleased ?? false)
            {
                throw new InvalidOperationException($"Offer already released for CandidateId: {candidateId}. Cannot update DOJ.");
            }

            foreach (var tempUser in candidate.TempUsers)
            {
                // Update TempUser.JoiningDate (DateOnly to DateOnly)
                tempUser.JoiningDate = request.DateOfJoining;

                var preofferDetails = await _context.PreofferEmployeeDetails
                    .Where(ped => ped.TempUserId == tempUser.TempUserId)
                    .ToListAsync();
                foreach (var ped in preofferDetails)
                {
                    ped.Doj = request.DateOfJoining.ToDateTime(TimeOnly.MinValue);
                    updatedCount++;
                }
            }

            if (updatedCount == 0)
            {
                AppLogger.Warn($"No records were updated for CandidateId: {candidateId}. Check if offer is released and preoffer details exist.");
                return false;
            }

            await _context.SaveChangesAsync();
            AppLogger.Info($"Successfully updated DOJ for CandidateId: {candidateId}.");
            return true;
        }
    }
}