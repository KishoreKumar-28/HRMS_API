using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Infrastructure.Interfaces.OnboardingMangement
{
    public interface IOnboardingManagerRepository
    {
        Task<PagedResult<CandidateMrfDto>> GetAllCandidatesForOnboardingAsync(Guid companyId, PaginationQuery query);
    }
}
