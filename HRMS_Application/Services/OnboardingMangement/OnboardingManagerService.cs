using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.OnboardingMangement;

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

        public OnboardingManagerService(IOnboardingManagerRepository onboardingManagerRepository)
        {
            _onboardingManagerRepository = onboardingManagerRepository;
        }

        /// <inheritdoc />
        public async Task<PagedResult<CandidateMrfDto>> GetOnboardingUsers(Guid companyId, PaginationQuery query)
        {
            var candidatesToOnboard = await _onboardingManagerRepository.GetAllCandidatesForOnboardingAsync(companyId, query);
            return candidatesToOnboard;
        }

        /// <inheritdoc />
        public async Task<PagedResult<CandidateDojDto>> GetCandidatesDoj(Guid companyId, PaginationQuery query)
        {
            return await _onboardingManagerRepository.GetCandidatesDojAsync(companyId, query);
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
    }
}
