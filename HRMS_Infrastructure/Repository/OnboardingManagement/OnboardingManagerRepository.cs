using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserOnboarding;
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

        /// <inheritdoc/>
        public async Task<bool> UpdateCandidatesDojAsync(UpdateCandidateDojRequest request)
        {
            if (request == null || request.CandidateIds == null || request.CandidateIds.Count == 0)
                return false;

            var candidates = await _context.CandidateScreenings
                .Where(cs => request.CandidateIds.Contains(cs.CandidateId))
                .ToListAsync();

            if (candidates.Count == 0)
                return false;

            foreach (var candidate in candidates)
            {
                candidate.DateOfJoining = request.DateOfJoining;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
