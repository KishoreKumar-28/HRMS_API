using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.OnboardingManagement
{
    public interface IOnboardingManagerService
    {
        Task<PagedResult<CandidateMrfDto>> GetOnboardingUsers(Guid companyId, PaginationQuery query);
    }
}
