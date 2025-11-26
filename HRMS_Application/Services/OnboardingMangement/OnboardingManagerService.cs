using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.UserOnboarding;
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

        public async Task<List<CandidateMrfDto>> GetOnboardingUsers()
        {
            var candidatesToOnboard = await _onboardingManagerRepository.GetAllCandidatesForOnboardingAsync();

            return candidatesToOnboard;
        }
    }
}
