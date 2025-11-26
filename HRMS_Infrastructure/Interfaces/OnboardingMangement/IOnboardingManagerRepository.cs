using HRMS_Domain.Models.DTOs.UserOnboarding;

namespace HRMS_Infrastructure.Interfaces.OnboardingMangement
{
    public interface IOnboardingManagerRepository
    {
        Task<List<CandidateMrfDto>> GetAllCandidatesForOnboardingAsync(Guid companyId);
    }
}
