using HRMS_Domain.Models.DTOs.UserOnboarding;

namespace HRMS_Application.Interfaces.OnboardingManagement
{
    public interface IOnboardingEmailService
    {
        Task SendPendingDocsReminder(PreofferApprovalAllUsersDto preofferApprovalAllUsersDto);
    }
}
