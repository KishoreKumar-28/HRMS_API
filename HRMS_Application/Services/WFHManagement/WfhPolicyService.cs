using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Application.Services.WFHManagement
{
    public class WfhPolicyService : IWfhPolicyService
    {
        private readonly IWfhPolicyRepository _wfhPolicyRepository;
        private readonly IWfhBalanceService _wfhBalanceService;

        public WfhPolicyService(IWfhPolicyRepository wfhPolicyRepository, IWfhBalanceService wfhBalanceService)
        {
            _wfhPolicyRepository = wfhPolicyRepository;
            _wfhBalanceService = wfhBalanceService;
        }
    }
}
