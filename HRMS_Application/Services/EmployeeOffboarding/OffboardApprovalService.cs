using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class OffboardApprovalService : IOffboardApprovalService
    {
        private readonly IOffboardApprovalRepository _repository;
        private readonly IOffboardRepository _OffboardingRepository;
        private readonly INoticePeriodService _noticePeriodService;

        public OffboardApprovalService(IOffboardApprovalRepository repository, IOffboardRepository offboardingRepository, INoticePeriodService noticePeriodService)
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
