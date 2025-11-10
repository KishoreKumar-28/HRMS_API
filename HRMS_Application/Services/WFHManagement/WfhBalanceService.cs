using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Application.Services.WFHManagement
{
    public class WfhBalanceService : IWfhBalanceService
    {
        private readonly IWfhPolicyService _wfhPolicyService;
        private readonly IWfhBalanceRepository _wfhBalanceRepository;

        public WfhBalanceService(IWfhPolicyService wfhPolicyService, IWfhBalanceRepository wfhBalanceRepository)
        {
            _wfhPolicyService = wfhPolicyService;
            _wfhBalanceRepository = wfhBalanceRepository;
        }
    }
}
