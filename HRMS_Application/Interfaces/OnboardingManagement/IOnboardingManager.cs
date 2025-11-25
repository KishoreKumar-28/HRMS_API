using HRMS_Domain.Models.DTOs.UserOnboarding;

namespace HRMS_Application.Interfaces.OnboardingManagement
{
    public interface IOnboardingManager
    {
        Task<List<CandidateMrfDto>> GetOnboardingUsers();
    }
}
