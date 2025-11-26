using HRMS_Domain.Models.DTOs.UserOnboarding;

namespace HRMS_Application.Interfaces.OnboardingManagement
{
    public interface IOnboardingManagerService
    {
        Task<List<CandidateMrfDto>> GetOnboardingUsers(Guid companyId);
    }
}
