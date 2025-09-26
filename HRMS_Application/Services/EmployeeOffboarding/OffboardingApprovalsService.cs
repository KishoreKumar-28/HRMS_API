using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class OffboardingApprovalsService : IOffboardingApprovalsService
    {
        private readonly IOffboardingApprovalsRepository _repository;
        private readonly IEmployeeOffboardingRepository _OffboardingRepository;
        private readonly IEmployeeNoticePeriodService _noticePeriodService;

        public OffboardingApprovalsService(IOffboardingApprovalsRepository repository, IEmployeeOffboardingRepository offboardingRepository, IEmployeeNoticePeriodService noticePeriodService)
        {
            _repository = repository;
            _OffboardingRepository = offboardingRepository;
            _noticePeriodService = noticePeriodService;
        }

        public Task<bool> ApproveOffboardingAsync(int offboardingId, int approvedBy, string remarks)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<OffboardApprovalDto>> GetApprovalsByOffboardingIdAsync(int offboardingId)
        {
            throw new NotImplementedException();
        }
    }
}
