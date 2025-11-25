using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.UserOnboarding;

namespace HRMS_Application.Services.OnboardingMangement
{
    public class OnboardingManagerService : IOnboardingManagerService
    {
        private readonly IPreofferApprovalService _preofferApprovalService;
        public OnboardingManagerService(IPreofferApprovalService preofferApprovalService)
        {
            _preofferApprovalService = preofferApprovalService;
        }
        public async Task<List<CandidateMrfDto>> GetOnboardingUsers()
        {
            var preOffer = await _preofferApprovalService.GetPreofferApprovalsListAsync();
            
            return preOffer.Select(x => new CandidateMrfDto
            {
                MrfId = x.CandidateMrf,
                Position = x.Position,
                HubLocation = x.HubLocation,
                CandidateId = x.CandidateId,
                CandidateName = x.CandidateName
            }).ToList();
        }
    }
}
