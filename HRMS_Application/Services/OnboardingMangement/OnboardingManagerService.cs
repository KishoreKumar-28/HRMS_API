using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.OnboardingMangement;

namespace HRMS_Application.Services.OnboardingMangement
{
    public class OnboardingManagerService : IOnboardingManagerService
    {
        private readonly IOnboardingManagerRepository _onboardingManagerRepository;
        
        public OnboardingManagerService(IOnboardingManagerRepository onboardingManagerRepository)
        {
            _onboardingManagerRepository = onboardingManagerRepository;
        }

        public async Task<PagedResult<CandidateMrfDto>> GetOnboardingUsers(Guid companyId, PaginationQuery query)
        {
            var candidatesToOnboard = await _onboardingManagerRepository.GetAllCandidatesForOnboardingAsync(companyId, query);

            return candidatesToOnboard;
        }
    }
}
